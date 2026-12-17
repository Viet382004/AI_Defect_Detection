using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using YOLO_OpenCV_Detection.Helpers;
using YOLO_OpenCV_Detection.Models;

namespace YOLO_OpenCV_Detection.Services
{
    /// <summary>
    /// Lightweight multi-object tracker that assigns persistent TrackIds and follows objects as they move.
    /// </summary>
    public class SimpleObjectTracker
    {
        private class TrackedItem
        {
            public int TrackId { get; init; }
            public int ClassId { get; init; }
            public string Label { get; set; } = string.Empty;
            public float Confidence { get; set; }
            public RectangleF BoundingBox { get; set; }
            public int MissedFrames { get; set; }
        }

        private readonly List<TrackedItem> _tracks = new List<TrackedItem>();
        private readonly int _maxMissedFrames;
        private readonly float _minIouThreshold;
        private int _nextTrackId = 1;

        public SimpleObjectTracker(int maxMissedFrames = 10, float minIouThreshold = 0.20f)
        {
            _maxMissedFrames = maxMissedFrames;
            _minIouThreshold = minIouThreshold;
        }

        public void Reset()
        {
            _tracks.Clear();
            _nextTrackId = 1;
        }

        /// <summary>
        /// Updates active tracks with current frame detections and assigns TrackId to each detection.
        /// </summary>
        public List<DetectionResult> Update(List<DetectionResult> detections)
        {
            var matchedTrackIndices = new HashSet<int>();
            var matchedDetectionIndices = new HashSet<int>();

            // Pass 1: Match by highest IoU within the same class
            var candidatePairs = new List<(int detIdx, int trackIdx, float score)>();
            for (int d = 0; d < detections.Count; d++)
            {
                for (int t = 0; t < _tracks.Count; t++)
                {
                    if (detections[d].ClassId != _tracks[t].ClassId)
                        continue;

                    float iou = NmsHelper.CalculateIoU(detections[d].BoundingBox, _tracks[t].BoundingBox);
                    if (iou >= _minIouThreshold)
                    {
                        candidatePairs.Add((d, t, iou));
                    }
                }
            }

            foreach (var pair in candidatePairs.OrderByDescending(p => p.score))
            {
                if (matchedDetectionIndices.Contains(pair.detIdx) || matchedTrackIndices.Contains(pair.trackIdx))
                    continue;

                AssignMatch(detections[pair.detIdx], _tracks[pair.trackIdx]);
                matchedDetectionIndices.Add(pair.detIdx);
                matchedTrackIndices.Add(pair.trackIdx);
            }

            // Pass 2: Fallback match by nearest centroid for fast-moving objects
            var distancePairs = new List<(int detIdx, int trackIdx, float dist)>();
            for (int d = 0; d < detections.Count; d++)
            {
                if (matchedDetectionIndices.Contains(d))
                    continue;

                for (int t = 0; t < _tracks.Count; t++)
                {
                    if (matchedTrackIndices.Contains(t) || detections[d].ClassId != _tracks[t].ClassId)
                        continue;

                    float dist = CenterDistance(detections[d].BoundingBox, _tracks[t].BoundingBox);
                    float maxAllowedDist = Math.Max(
                        Math.Max(detections[d].BoundingBox.Width, detections[d].BoundingBox.Height),
                        Math.Max(_tracks[t].BoundingBox.Width, _tracks[t].BoundingBox.Height)) * 1.5f;

                    if (dist <= maxAllowedDist)
                    {
                        distancePairs.Add((d, t, dist));
                    }
                }
            }

            foreach (var pair in distancePairs.OrderBy(p => p.dist))
            {
                if (matchedDetectionIndices.Contains(pair.detIdx) || matchedTrackIndices.Contains(pair.trackIdx))
                    continue;

                AssignMatch(detections[pair.detIdx], _tracks[pair.trackIdx]);
                matchedDetectionIndices.Add(pair.detIdx);
                matchedTrackIndices.Add(pair.trackIdx);
            }

            // Increment missed count for unmatched tracks and remove stale ones
            for (int t = _tracks.Count - 1; t >= 0; t--)
            {
                if (!matchedTrackIndices.Contains(t))
                {
                    _tracks[t].MissedFrames++;
                    if (_tracks[t].MissedFrames > _maxMissedFrames)
                    {
                        _tracks.RemoveAt(t);
                    }
                }
            }

            // Create new tracks for unmatched detections
            for (int d = 0; d < detections.Count; d++)
            {
                if (matchedDetectionIndices.Contains(d))
                    continue;

                var det = detections[d];
                int newId = _nextTrackId++;
                det.TrackId = newId;

                _tracks.Add(new TrackedItem
                {
                    TrackId = newId,
                    ClassId = det.ClassId,
                    Label = det.Label,
                    Confidence = det.Confidence,
                    BoundingBox = det.BoundingBox,
                    MissedFrames = 0
                });
            }

            return detections;
        }

        private static void AssignMatch(DetectionResult det, TrackedItem track)
        {
            det.TrackId = track.TrackId;
            track.Label = det.Label;
            track.Confidence = det.Confidence;
            track.BoundingBox = det.BoundingBox;
            track.MissedFrames = 0;
        }

        private static float CenterDistance(RectangleF a, RectangleF b)
        {
            float ax = a.X + a.Width * 0.5f;
            float ay = a.Y + a.Height * 0.5f;
            float bx = b.X + b.Width * 0.5f;
            float by = b.Y + b.Height * 0.5f;
            return MathF.Sqrt((ax - bx) * (ax - bx) + (ay - by) * (ay - by));
        }
    }
}
