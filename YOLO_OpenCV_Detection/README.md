# YOLO_OpenCV_Detection — Hướng dẫn cấu trúc & vận hành

Ứng dụng WinForms (`.NET 11` / `net11.0-windows`) kết hợp **OpenCvSharp4** (xử lý ảnh, đọc video/webcam) và **Microsoft.ML.OnnxRuntime** (chạy suy luận mô hình YOLO định dạng `.onnx`).

---

## 1. Cấu trúc thư mục dự án

```text
YOLO_OpenCV_Detection
├── Dependencies/          # Ghi chú các gói NuGet sử dụng trong .csproj
├── Forms/
│   ├── SettingsForm.cs    # Cửa sổ cài đặt model, file nhãn, camera index, GPU
│   └── SettingsForm.Designer.cs
├── Models/
│   ├── DetectionResult.cs # Kết quả 1 vật thể (ClassId, Label, Confidence, BoundingBox)
│   ├── YoloConfig.cs      # Cấu hình model ONNX (đường dẫn, kích thước input, ngưỡng)
│   └── AppSettings.cs     # Cấu hình ứng dụng (CameraIndex, ShowFps, ShowConfidence)
├── Services/
│   ├── IObjectDetector.cs    # Interface chuẩn hóa bộ nhận diện
│   ├── YoloOnnxDetector.cs   # Bộ suy luận YOLO ONNX (YOLOv5, YOLOv8, YOLOv11)
│   ├── OpenCvVideoService.cs # Dịch vụ đọc Webcam & Video chạy trên luồng nền
│   └── LabelService.cs       # Đọc danh sách tên lớp từ file .names / .txt
├── Helpers/
│   ├── ImageHelper.cs     # Letterbox resize, vẽ Bounding Box, FPS, chuyển Mat -> Bitmap
│   ├── NmsHelper.cs       # Tính IoU và lọc Non-Maximum Suppression (NMS)
│   └── FileHelper.cs      # Các hộp thoại mở/lưu file (.onnx, .names, ảnh, video)
├── Resources/
│   └── coco.names         # Danh sách 80 lớp COCO mặc định
├── Form1.cs               # Form chính điều khiển UI và luồng xử lý
├── Form1.Designer.cs      # Thiết kế giao diện Form1
├── Form1.resx
├── Program.cs             # Điểm vào (Entry point) khởi chạy Form1
└── YOLO_OpenCV_Detection.csproj
```

---

## 2. Giải thích chi tiết từng thành phần code

### 2.1. `Models/` — Các lớp dữ liệu

- **`DetectionResult.cs`**:
  Đại diện cho một vật thể được YOLO phát hiện gồm:
  - `ClassId`: chỉ số lớp (ví dụ `0`, `1`, ...).
  - `Label`: tên lớp lấy từ file nhãn (ví dụ `person`, `bottle`, hoặc tên sản phẩm nhà máy).
  - `Confidence`: độ tin cậy từ `0.0` đến `1.0`.
  - `BoundingBox` (`RectangleF`): tọa độ `(X, Y, Width, Height)` đã quy đổi về kích thước ảnh gốc.
- **`YoloConfig.cs`**:
  Lưu cấu hình suy luận: `ModelPath`, `LabelsPath` (mặc định `Resources\coco.names`), `InputWidth` / `InputHeight` (mặc định `640x640`), `ConfidenceThreshold` (`0.45f`), `NmsThreshold` (`0.50f`), `UseGpu` (`false`).
- **`AppSettings.cs`**:
  Lưu cấu hình phần mềm: `CameraIndex` (mặc định `0`), `ShowFps`, `ShowConfidence`, `OutputDirectory`.

---

### 2.2. `Helpers/` — Tiền xử lý ảnh, NMS và hộp thoại

- **`ImageHelper.cs`**:
  - `Letterbox(source, targetWidth, targetHeight, out scale, out padX, out padY)`:
    Resize ảnh giữ nguyên tỷ lệ khung hình để vừa với kích thước đầu vào của YOLO (ví dụ `640x640`), phần dư được chèn viền xám `Scalar(114, 114, 114)`. Các giá trị `scale`, `padX`, `padY` được trả ra để bước hậu xử lý quy đổi ngược tọa độ bounding box về đúng vị trí trên ảnh gốc.
  - `DrawDetections(source, detections, showConfidence)`:
    Clone ảnh gốc và vẽ khung chữ nhật (`Cv2.Rectangle`), nền nhãn và chữ (`Cv2.PutText`) theo bảng màu `Palette`.
  - `DrawFps(frame, fps)`:
    Ghi chỉ số FPS góc trên bên trái khung hình.
  - `MatToBitmap(mat)`:
    Chuyển `OpenCvSharp.Mat` sang `System.Drawing.Bitmap` để hiển thị lên `PictureBox` của WinForms.

- **`NmsHelper.cs`**:
  - `CalculateIoU(a, b)`: Tính tỷ lệ giao trên hợp (Intersection over Union) giữa hai khung hình chữ nhật.
  - `ApplyNms(detections, nmsThreshold)`: Nhóm các detection theo `ClassId`, sắp xếp giảm dần theo `Confidence` và loại bỏ các khung trùng lặp có `IoU > nmsThreshold`.

- **`FileHelper.cs`**:
  Cung cấp `BrowseOnnxModel()`, `BrowseLabelsFile()`, `BrowseImageFile()`, `BrowseVideoFile()`, `SaveImageFile()` dùng `OpenFileDialog` / `SaveFileDialog`.

---

### 2.3. `Services/` — Suy luận YOLO & đọc Camera/Video

- **`LabelService.cs`**:
  `LoadLabels(path)` đọc từng dòng trong file `.names` hoặc `.txt`, bỏ dòng trống và trả về mảng `string[]`. Nếu truyền đường dẫn tương đối (như `Resources\coco.names`), hàm tự nối với `AppDomain.CurrentDomain.BaseDirectory`.

- **`YoloOnnxDetector.cs`** (triển khai `IObjectDetector`):
  1. `LoadModel(config)`:
     - Tạo `InferenceSession` của ONNX Runtime từ `config.ModelPath`.
     - Nếu `config.UseGpu == true`, thử bật `AppendExecutionProvider_CUDA(0)` (nếu máy không có CUDA sẽ tự động fallback về CPU).
     - Tự động đọc kích thước đầu vào từ metadata của model (`dims[2]`, `dims[3]`) và nạp danh sách nhãn qua `LabelService.LoadLabels`.
  2. `Detect(Mat image)`:
     - Tiền xử lý ảnh bằng `ImageHelper.Letterbox(...)`.
     - `MatToTensor(...)`: Chuyển hệ màu từ `BGR` (mặc định của OpenCV) sang `RGB`, chuẩn hóa giá trị pixel về `[0, 1]` và đưa vào `DenseTensor<float>` kích thước `[1, 3, height, width]` (NCHW).
     - Gọi `_session.Run(inputs)` để suy luận.
     - `ParseOutput(...)`: Tự động nhận diện 2 định dạng output phổ biến của YOLO:
       - **YOLOv8 / YOLOv11**: shape `[1, 4 + numClasses, numBoxes]` (`dims[1] < dims[2]`).
       - **YOLOv5**: shape `[1, numBoxes, 5 + numClasses]`.
     - `AddDetection(...)`: Quy đổi tọa độ tâm `(cx, cy, w, h)` từ không gian letterbox về tọa độ `(x, y, boxW, boxH)` trên ảnh gốc và giới hạn trong khung ảnh (`Math.Clamp`).
     - Trả về danh sách đã lọc qua `NmsHelper.ApplyNms(...)`.

- **`OpenCvVideoService.cs`**:
  - `StartCamera(cameraIndex)`: Mở webcam bằng `VideoCapture(cameraIndex, VideoCaptureAPIs.DSHOW)` (fallback sang `VideoCapture(cameraIndex)` nếu cần) rồi gọi `StartLoop(isVideoFile: false)`.
  - `StartVideo(videoPath)`: Mở file video và giữ nhịp FPS gốc của video bằng `Task.Delay`.
  - `StartLoop(...)`: Chạy vòng lặp đọc từng frame trong `Task.Run` với `CancellationToken`, tính FPS tức thời bằng `Stopwatch` và phát sự kiện `FrameCaptured(clonedMat, fps)`.
  - `Stop()`: Hủy token, giải phóng `VideoCapture` an toàn.

---

### 2.4. `Form1.cs` & `Forms/SettingsForm.cs` — Luồng vận hành giao diện

- **`Form1.cs`**:
  - Khởi tạo `_detector` (`YoloOnnxDetector`) và `_videoService` (`OpenCvVideoService`), đăng ký sự kiện `FrameCaptured` và `PlaybackCompleted`.
  - Khi người dùng bấm **Load Model (.onnx)** -> gọi `_detector.LoadModel(_yoloConfig)`.
  - Khi bấm **Start Webcam** hoặc **Open Video** -> `_videoService` chạy nền và bắn từng frame vào `VideoService_FrameCaptured`.
  - `VideoService_FrameCaptured`: Dùng `Interlocked.CompareExchange(ref _isProcessingFrame, 1, 0)` để **bỏ qua frame mới nếu frame trước chưa suy luận xong**, tránh nghẽn bộ nhớ/độ trễ khi chạy camera realtime.
  - `ProcessAndDisplayFrame(frame, fps)`:
    - Nếu `_detector.IsLoaded == true` -> gọi `_detector.Detect(frame)` và vẽ khung bằng `ImageHelper.DrawDetections`.
    - Nếu chưa nạp model -> chỉ hiển thị khung hình thô từ camera/ảnh.
    - Chuyển sang `Bitmap` và dùng `BeginInvoke` để cập nhật `pictureBoxDisplay` (đồng thời `Dispose()` ảnh cũ để không rò rỉ RAM) và cập nhật danh sách `lstDetections`, số lượng vật thể, FPS.
  - Thanh trượt `trackConfidence` và `trackNms` cho phép thay đổi ngưỡng ngay lập tức trong lúc chạy.
  - `OnFormClosing`: Dừng camera, giải phóng `_videoService`, `_detector`, `_currentSourceMat` và ảnh trên `PictureBox`.

---

## 3. Câu hỏi thường gặp: Có cần file `best.onnx` để chạy & tự mở cam phát hiện vật phẩm nhà máy không?

1. **Có bắt buộc phải có file `best.onnx` (hoặc file `.onnx` khác) không?**
   - **Có.** Để YOLO nhận diện được vật phẩm cụ thể trong nhà máy (lỗi sản phẩm, linh kiện, thùng hàng, v.v.), bạn **bắt buộc phải có**:
     1. File model đã train và export sang ONNX (ví dụ `best.onnx`).
     2. File nhãn lớp tương ứng (ví dụ `classes.txt` hoặc `custom.names`) có thứ tự các dòng khớp với các class bạn đã train trong `best.onnx`.
   - Nếu **chưa nạp file `.onnx`**, khi bấm Run và mở camera, chương trình vẫn mở được webcam và hiển thị hình ảnh bình thường, nhưng sẽ không chạy bước detect (`_detector.IsLoaded == false`).

2. **Hiện tại khi nhấn Run, chương trình hoạt động thế nào?**
   - Theo thiết kế hiện tại trong `Form1.cs`: khi nhấn Run, cửa sổ chính mở lên ở trạng thái chờ. Bạn cần nhấn **Load Model (.onnx)** (chọn `best.onnx`), sau đó nhấn **Start Webcam** (hoặc chỉnh file nhãn + Camera Index trong **Settings**).
   - **Nếu bạn muốn nhấn Run là tự nạp `best.onnx` và tự mở cam nhà máy để detect ngay lập tức** (không cần bấm nút thủ công): chỉ cần đặt `best.onnx` và file nhãn vào thư mục `Resources/` (set `Copy to Output Directory = PreserveNewest`), sau đó thêm logic tự nạp model + gọi `_videoService.StartCamera(...)` trong sự kiện `Form1_Load`.
