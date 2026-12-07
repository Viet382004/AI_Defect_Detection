using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace YOLO_OpenCV_Detection.Services
{
    /// <summary>
    /// Loads class labels from .names or .txt files.
    /// </summary>
    public static class LabelService
    {
        public static string[] LoadLabels(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return Array.Empty<string>();

            string resolvedPath = Path.IsPathRooted(path)
                ? path
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path);

            if (!File.Exists(resolvedPath))
                return Array.Empty<string>();

            return File.ReadAllLines(resolvedPath)
                .Select(line => line.Trim())
                .Where(line => !string.IsNullOrEmpty(line))
                .ToArray();
        }
    }
}
