# YOLO_OpenCV_Detection — Giải thích bản chất & Hướng dẫn cho người mới bắt đầu

Tài liệu này giúp bạn hiểu **bản chất chương trình hoạt động như thế nào**, **vai trò của từng phần code**, và **từng bước chạy thử từ con số 0** (kể cả khi bạn chưa từng làm việc với YOLO, OpenCV hay C# WinForms).

---

## 1. Bản chất của chương trình là gì?

Hãy tưởng tượng chương trình này giống như **một nhân viên QC (kiểm tra chất lượng) tự động** gồm 3 bộ phận phối hợp với nhau:

1. **Đôi mắt — OpenCV (`OpenCvSharp4`)**:
   - Nhiệm vụ: Lấy hình ảnh từ **file ảnh**, **file video**, hoặc **camera/webcam** đang quay trực tiếp.
   - Sau khi AI nhận diện xong, OpenCV cũng là công cụ **vẽ khung chữ nhật, viết tên vật thể và độ chính xác** lên bức ảnh để mắt người nhìn thấy.
2. **Bộ não AI — YOLO (`Microsoft.ML.OnnxRuntime`)**:
   - Nhiệm vụ: Nhìn vào bức ảnh OpenCV đưa cho và trả lời 2 câu hỏi: *"Trong ảnh có vật gì?"* và *"Nó nằm ở tọa độ nào?"*.
   - Chương trình không tự train AI, mà **chạy lại file mô hình đã train sẵn có đuôi `.onnx`** (ví dụ `yolov8n.onnx` hoặc `best.onnx` của riêng bạn). Nhờ dùng **ONNX Runtime**, ứng dụng chạy trực tiếp bằng C# trên Windows mà **không cần cài Python hay PyTorch**.
3. **Bảng điều khiển — WinForms (`Form1`)**:
   - Nhiệm vụ: Tạo cửa sổ phần mềm có nút bấm, thanh trượt và khung hình để bạn thao tác, xem kết quả trực tiếp và lưu ảnh lại.

---

## 2. Luồng hoạt động từ lúc lấy ảnh đến khi hiện kết quả

Mỗi khi có 1 bức ảnh mới (hoặc 1 khung hình từ camera), chương trình đi qua đúng **6 bước** sau:

```text
[1. Ảnh / Video / Camera]
         │  (OpenCvVideoService / Cv2.ImRead)
         ▼
[2. Chuẩn hóa kích thước ảnh - Letterbox]
         │  (ImageHelper.Letterbox -> đưa về 640x640, thêm viền xám để không méo hình)
         ▼
[3. Đưa ảnh vào bộ não YOLO ONNX]
         │  (YoloOnnxDetector -> đổi màu BGR->RGB, chuẩn hóa pixel 0..1, chạy InferenceSession)
         ▼
[4. Lọc kết quả]
         │  - Bỏ các dự đoán có độ tự tin < Confidence Threshold
         │  - NmsHelper.ApplyNms: Gộp/xóa các khung vẽ trùng nhau trên cùng 1 vật thể
         ▼
[5. Vẽ khung & tên lên ảnh]
         │  (ImageHelper.DrawDetections + DrawFps)
         ▼
[6. Hiển thị lên màn hình]
            (Form1 cập nhật PictureBox, danh sách vật thể bên phải và FPS ở thanh dưới)
```

---

## 3. Giải thích các khái niệm quan trọng (dành cho người mới)

- **File `.onnx` (ví dụ `best.onnx`) là gì?**
  Là "bộ não" đã được huấn luyện xong (train trên máy chủ/Colab bằng Python) rồi xuất ra định dạng chuẩn ONNX. Muốn nhận diện đồ vật gì (linh kiện, vết trầy, chai nước, người...), bạn phải nạp đúng file `.onnx` đã học loại đồ vật đó.
- **File nhãn (`.names` hoặc `.txt`) là gì?**
  AI không trả về chữ `"chai_nuoc"` hay `"loi_xuoc"` mà chỉ trả về **con số thứ tự** (`0`, `1`, `2`...). File nhãn là bảng dịch từ số sang chữ (dòng 1 là class `0`, dòng 2 là class `1`...). Mặc định chương trình kèm sẵn `Resources/coco.names` cho 80 đồ vật phổ biến.
- **Confidence Threshold (Ngưỡng tin cậy — mặc định `0.45`) là gì?**
  Là mức độ "chắc chắn" tối thiểu để AI dám kết luận.
  - Kéo **tăng lên** (ví dụ `0.70`): AI chỉ hiện những vật nó rất chắc chắn -> **ít báo nhầm**, nhưng dễ **bỏ sót** vật mờ.
  - Kéo **giảm xuống** (ví dụ `0.25`): AI bắt nhạy hơn -> **ít bỏ sót**, nhưng dễ **báo nhầm**.
- **NMS Threshold (Ngưỡng lọc trùng — mặc định `0.50`) là gì?**
  Khi AI tìm thấy 1 cái cốc, nó thường vẽ ra 3-4 khung hơi lệch nhau quanh cái cốc đó. Thuật toán NMS sẽ giữ lại khung có điểm cao nhất và xóa các khung chồng chéo vượt quá ngưỡng này.
- **Letterbox là gì?**
  Mô hình YOLO yêu cầu ảnh đầu vào phải là hình vuông đúng kích thước (thường là `640x640`). Nếu kéo giãn ảnh chữ nhật `1920x1080` thành hình vuông sẽ làm vật thể bị bẹp. `Letterbox` thu nhỏ ảnh giữ đúng tỷ lệ rồi chèn thêm viền xám ở phần trống, sau đó tính ngược lại tọa độ để vẽ khung khớp 100% lên ảnh gốc.

---

## 4. Cấu trúc thư mục & Vai trò từng file trong code

```text
YOLO_OpenCV_Detection
├── Dependencies/              # Ghi chú các thư viện NuGet đã cài trong .csproj
├── Forms/
│   ├── SettingsForm.cs        # Cửa sổ Cài đặt (chọn model, file nhãn, camera index, GPU)
│   └── SettingsForm.Designer.cs
├── Models/                    # Các khuôn mẫu dữ liệu (chỉ chứa thuộc tính, không xử lý nặng)
│   ├── DetectionResult.cs     # Chứa thông tin 1 vật phát hiện: ClassId, Label, Confidence, BoundingBox
│   ├── YoloConfig.cs          # Chứa cấu hình model: đường dẫn .onnx, file nhãn, ngưỡng Conf/NMS, GPU
│   └── AppSettings.cs         # Chứa cài đặt app: CameraIndex, bật/tắt FPS, bật/tắt % tin cậy
├── Services/                  # Phần xử lý nghiệp vụ chính (AI & Camera)
│   ├── IObjectDetector.cs     # Bản thiết kế chung cho bộ nhận diện
│   ├── YoloOnnxDetector.cs    # Chạy mô hình YOLO ONNX (hỗ trợ YOLOv5, YOLOv8, YOLOv11)
│   ├── OpenCvVideoService.cs  # Đọc camera/video liên tục ở luồng nền để không đơ giao diện
│   └── LabelService.cs        # Đọc file .names / .txt thành danh sách tên lớp
├── Helpers/                   # Các hàm tiện ích dùng chung
│   ├── ImageHelper.cs         # Letterbox, vẽ khung + chữ + FPS, đổi Mat (OpenCV) -> Bitmap (WinForms)
│   ├── NmsHelper.cs           # Tính độ chồng lấn IoU và lọc trùng NMS
│   └── FileHelper.cs          # Mở hộp thoại Windows chọn file ảnh, video, model, lưu ảnh
├── Resources/
│   └── coco.names             # Danh sách 80 nhãn chuẩn COCO đi kèm sẵn
├── Form1.cs                   # Code điều khiển giao diện chính & nối Camera với YOLO
├── Form1.Designer.cs          # Code bố cục nút bấm, khung ảnh, thanh trượt của Form1
├── Form1.resx
├── Program.cs                 # Điểm khởi đầu chạy ứng dụng (mở Form1)
└── YOLO_OpenCV_Detection.csproj
```

### Cơ chế chống đơ & chống trễ hình trong `Form1.cs`:
- Camera gửi hình liên tục (30 khung hình/giây), nhưng AI có thể chỉ xử lý kịp 10–15 khung hình/giây trên CPU.
- Trong `Form1.cs`, biến `_isProcessingFrame` kết hợp `Interlocked.CompareExchange` hoạt động như một **cổng gác**: nếu AI đang bận xử lý khung hình cũ thì khung hình mới vừa tới sẽ được bỏ qua ngay, giúp camera không bị dồn ứ và không bị trễ hình (lag).
- Các ảnh `Bitmap` cũ sau khi hiển thị đều được gọi `.Dispose()` để giải phóng RAM liên tục, chạy lâu không bị tràn bộ nhớ.

---

## 5. Hướng dẫn chạy chương trình từng bước (từ con số 0)

### Bước 1: Chuẩn bị môi trường
- Máy tính Windows đã cài **.NET SDK** (hiện tại project cấu hình `net11.0-windows`) hoặc **Visual Studio** có workload *.NET desktop development*.
- Có sẵn **1 file mô hình YOLO `.onnx`** (ví dụ `yolov8n.onnx` để test với đồ vật thông thường, hoặc `best.onnx` tự train cho sản phẩm nhà máy).

### Bước 2: Mở & chạy chương trình
- **Cách 1 (Dùng Visual Studio):**
  1. Mở file `AI.slnx` ở thư mục gốc.
  2. Ở cột **Solution Explorer** bên phải, bấm chuột phải vào `YOLO_OpenCV_Detection` -> chọn **Set as Startup Project**.
  3. Bấm **F5** (hoặc nút **Start** màu xanh) để chạy.
- **Cách 2 (Dùng Terminal / PowerShell):**
  Mở Terminal tại thư mục gốc chứa solution và gõ:
  ```powershell
  dotnet run --project YOLO_OpenCV_Detection\YOLO_OpenCV_Detection.csproj
  ```

### Bước 3: Thao tác trên giao diện khi phần mềm hiện lên
1. Bấm **`Load Model (.onnx)`** -> chọn tới file `.onnx` của bạn (ví dụ `best.onnx`). Thanh trạng thái dưới cùng sẽ báo `Model loaded: ...`.
   - *(Nếu `best.onnx` dùng bộ nhãn riêng khác 80 lớp COCO, bấm **`Settings`** -> mục **Labels File** chọn tới file `.txt`/`.names` của bạn -> **Save**).*
2. Chọn nguồn đầu vào:
   - **`Open Image`**: Chọn 1 tấm ảnh để test nhận diện tĩnh.
   - **`Open Video`**: Chọn 1 đoạn video có sẵn để xem AI chạy qua từng khung hình.
   - **`Start Webcam`**: Bật camera đang cắm vào máy để nhận diện trực tiếp (nếu có nhiều camera, vào **`Settings`** chỉnh **Camera Index** thành `0`, `1`, `2`...).
3. Kéo 2 thanh trượt **`Confidence Threshold`** và **`NMS Threshold`** bên phải để tinh chỉnh độ nhạy ngay lập tức.
4. Bấm **`Save Result`** nếu muốn lưu ảnh đã khoanh khung ra máy, hoặc **`Stop`** để dừng camera/video.
