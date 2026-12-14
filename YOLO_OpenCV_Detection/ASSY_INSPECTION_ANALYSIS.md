# Phân tích & Giải pháp Step-by-Step: Kiểm tra Uken Thanh Chiếu Sáng Máy In (Công đoạn Assy)

Tài liệu này phân tích bài toán thực tế tại dây chuyền lắp ráp (**Assy**): dùng camera chiếu vào cụm **thanh chiếu sáng máy in (Canon)** trên jig để kiểm tra **Model** và **đã dán đủ 2 label (tem) hay chưa**, từ đó đưa ra lộ trình triển khai từ phần cứng, dữ liệu, AI đến logic phán quyết **OK / NG** trong sản xuất.

---

## 1. Phân tích bản chất bài toán

### 1.1. Mục tiêu kiểm tra (Check Uken / Poka-Yoke)
Tại trạm kiểm tra trước khi chuyển công đoạn (hoặc sau khi công nhân dán tem):
- **Đầu vào**: Hình ảnh từ camera cố định chiếu vào vị trí đặt thanh chiếu sáng trên Jig.
- **Đối tượng cần nhận diện**:
  1. **Model** (bản thân cụm thanh chiếu sáng — dùng để xác nhận đúng loại linh kiện đang nằm trên Jig và làm hệ quy chiếu tọa độ).
  2. **2 Label** (2 tem dán trên thanh chiếu sáng — có thể là 2 tem giống nhau ở 2 đầu, hoặc 2 loại tem khác nhau như tem thông số / tem cảnh báo / tem barcode).
- **Đầu ra**: Phán quyết **OK** (đúng model + đủ 2 tem đúng vị trí) hoặc **NG** (thiếu 1 tem, thiếu 2 tem, dán sai vị trí, rách/lệch nặng) và lưu log truy xuất.

### 1.2. Các khó khăn thực tế trên line Assy
1. **Tỷ lệ kích thước chênh lệch lớn**: Thanh chiếu sáng thường **dài và hẹp**, trong khi 2 label lại **khá nhỏ**. Nếu đưa cả khung hình camera lớn (`1920x1080`) ép xuống `640x640` cho YOLO, mỗi label chỉ còn rất ít pixel -> độ tin cậy thấp hoặc bị bỏ sót.
2. **Chói sáng & phản xạ**: Thanh chiếu sáng thường có bề mặt nhựa bóng/kim loại hoặc phần đèn phản chiếu ánh sáng trần nhà xưởng, dễ làm lóa mất chữ/viền của label.
3. **Nhiễu thao tác công nhân**: Công nhân đặt hàng, nhấc hàng hoặc đưa tay vào vùng Jig khiến AI bắt nhầm hoặc báo NG giả trong lúc đang thao tác.
4. **Rủi ro của logic đếm đơn thuần**: Nếu chỉ đếm `số label == 2` thì có thể gặp lỗi:
   - 1 tem bị nhận nhầm thành 2 box chồng nhẹ -> đếm thành 2 (lọt lỗi **False OK**).
   - 2 tem dán dồn về 1 phía hoặc tem rơi trên mặt bàn ngoài thanh chiếu sáng -> vẫn đếm thành 2.

---

## 2. Giải pháp Step-by-Step để áp dụng thực tế

### Bước 1: Chuẩn hóa Cơ khí (Jig) & Ánh sáng (Quyết định 70% độ ổn định)
Trước khi nghĩ đến AI phức tạp, cần khóa chặt môi trường vật lý để ảnh đầu vào luôn đồng nhất giữa các ca/ngày:
- **Cố định Jig & Camera**:
  - Jig có chốt định vị (Poka-Yoke cơ khí) để thanh chiếu sáng luôn nằm ở cùng một vùng góc/vị trí.
  - Camera gắn cố định trên khung nhôm định hình; **tắt Auto Focus, tắt Auto Exposure, tắt Auto White Balance** (chỉnh tay và khóa cố định trên phần mềm/driver camera).
- **Bố trí ánh sáng (Lighting)**:
  - Dùng đèn công nghiệp riêng (Bar light hoặc Ring light LED trắng trung tính) đặt góc nghiêng ~30°–45° để tránh ánh sáng phản thẳng vào ống kính.
  - Nếu bề mặt tem hoặc thanh nhựa bóng gây lóa, gắn thêm **kính lọc phân cực (Polarizer filter)** cho camera/đèn.
- **Chọn vùng quan sát (Camera FOV)**:
  - Chỉ zoom vừa đủ bao trọn cụm thanh chiếu sáng trên Jig, không lấy quá nhiều cảnh thừa xung quanh bàn thao tác.

---

### Bước 2: Chọn chiến lược Crop ROI & Kiến trúc nhận diện
Tùy vào tỷ lệ kích thước giữa thanh chiếu sáng và 2 label, chọn 1 trong 2 phương án:

#### Phương án A — 1 Tầng (Single-Stage + Jig ROI) *(Khuyên dùng để bắt đầu nhanh)*
1. Thiết lập **Jig ROI** (vùng chữ nhật cố định bao quanh thanh chiếu sáng trên màn hình).
2. Cắt (crop) đúng vùng Jig ROI đưa vào YOLO để giữ nguyên độ nét chi tiết cho 2 tem nhỏ.
3. YOLO detect đồng thời các class: `model`, `label_1`, `label_2` (hoặc `model` + `label` nếu 2 tem giống nhau hoàn toàn).
- **Ưu điểm**: Đơn giản, 1 model duy nhất, tốc độ nhanh, dễ bảo trì.
- **Phù hợp khi**: Trên ảnh crop Jig ROI, kích thước mỗi tem đạt tối thiểu khoảng `30x30 px` trở lên.

#### Phương án B — 2 Tầng (Two-Stage: Model -> 2 Sub-ROI) *(Dùng khi thanh quá dài và tem quá nhỏ)*
1. **Tầng 1**: Detect bounding box của `model` (hoặc lấy tọa độ cố định theo Jig).
2. **Tầng 2**: Từ khung `model` tìm được, tính toán cắt ra **2 vùng ảnh nhỏ** (vùng đầu trái và vùng đầu phải nơi bắt buộc phải có tem) -> đưa riêng 2 vùng này qua model detect tem (hoặc phân loại `Co_Tem` / `Khong_Tem`).
- **Ưu điểm**: Độ chính xác cực cao kể cả với tem siêu nhỏ hoặc tem có ký tự đặc thù; loại bỏ hoàn toàn việc nhận nhầm tem ở ngoài.

---

### Bước 3: Chiến lược Thu thập & Gán nhãn dữ liệu (Data Strategy)
- **Nguyên tắc vàng**: **Chỉ chụp dữ liệu trực tiếp từ chính camera và ánh sáng trên Jig thật** (không dùng điện thoại chụp, không tải ảnh mạng).
- **Bộ dữ liệu cần thu thập**:
  - **Mẫu chuẩn (OK)**: Khoảng 150–300 ảnh đặt ở các góc lệch nhẹ trong dung sai jig, đổi ánh sáng nhẹ giữa sáng/trưa/tối nếu có ánh sáng môi trường lọt vào.
  - **Mẫu lỗi (NG)** *(rất quan trọng)*:
    - Thiếu tem 1 (chỉ có tem 2).
    - Thiếu tem 2 (chỉ có tem 1).
    - Thiếu cả 2 tem.
    - Tem dán lệch hẳn ra ngoài vùng quy định, tem rách/nhăn, hoặc đặt nhầm model khác lên jig.
  - **Mẫu nhiễu (Background / Negative)**: Jig trống (chưa đặt hàng), tay công nhân đang đặt/lấy hàng (để model không nhận nhầm tay hoặc bàn jig thành tem).
- **Quy ước đặt nhãn (Labeling)**:
  - Nếu 2 tem **khác nhau** (hoặc vị trí trái/phải có ý nghĩa khác nhau): đặt 3 class rõ ràng: `model`, `label_1`, `label_2`.
  - Nếu 2 tem **giống hệt nhau**: đặt 2 class `model` và `label`, sau đó dùng logic tọa độ trái/phải để kiểm tra đủ 2 đầu.
- **Lưu ý Augmentation khi train**:
  - Cho phép chỉnh sáng/tối nhẹ (`brightness`), xoay nhẹ (`±3°–5°`).
  - **Không dùng Flip ngang/dọc** nếu cần phân biệt `label_1` (trái) và `label_2` (phải).

---

### Bước 4: Huấn luyện & Đóng gói Model (`best.onnx`)
- **Chọn model**:
  - Với bài toán công đoạn Assy trên máy tính công nghiệp (IPC) chỉ có CPU hoặc GPU tầm trung, dòng nhẹ như **YOLOv8n / YOLO11n** (hoặc bản `s` nếu tem khó nhìn) là đủ nhanh và chính xác.
  - Kích thước input (`imgsz`): `640` cho bài toán chuẩn; tăng lên `960` hoặc `1280` nếu tem quá nhỏ.
- **Export sang ONNX**:
  - Xuất `best.onnx` ở định dạng **FP32** (tương thích tốt nhất với CPU ONNX Runtime) và lưu kèm file danh sách class (`classes.txt`) đúng thứ tự khi train.

---

### Bước 5: Thiết kế Logic Phán quyết OK / NG (Trái tim của hệ thống thực tế)
AI chỉ trả ra các bounding box và độ tin cậy; **logic nghiệp vụ** mới là thứ quyết định hệ thống có chạy ổn định ngoài nhà máy hay không:

1. **Cơ chế Trigger / Chống nhiễu khi công nhân thao tác**:
   - *Có cảm biến/nút nhấn*: Công nhân đặt hàng xong -> bấm nút / đạp bàn đạp / PLC gửi tín hiệu -> phần mềm chụp 3–5 frame và phán quyết 1 lần.
   - *Không có cảm biến (Auto-detect liên tục)*:
     - Chỉ bắt đầu kiểm tra khi thấy `model` xuất hiện **ổn định liên tiếp `N` frame** (ví dụ 5 frame ~ 0.3–0.5 giây) và kích thước `model` nằm gọn trong khung Jig.
     - Tránh phán quyết NG ngay tại khoảnh khắc hàng vừa được đưa vào khung hình.

2. **Kiểm tra ràng buộc hình học (Geometric Validation)** *(Chống False OK)*:
   - **Điều kiện 1 (Đúng Model)**: Bounding box `model` phải có diện tích và tỷ lệ khung hình hợp lệ nằm trong Jig ROI.
   - **Điều kiện 2 (Tem phải nằm trên Model)**: Mọi `label` được tính là hợp lệ chỉ khi tâm (hoặc > 80% diện tích) của `label` **nằm bên trong** bounding box của `model`.
   - **Điều kiện 3 (Đủ 2 vị trí — không trùng 1 chỗ)**:
     - Nếu phân biệt `label_1` & `label_2`: phải có ít nhất 1 `label_1` (ở vùng 1) và 1 `label_2` (ở vùng 2).
     - Nếu dùng chung class `label`: chia bounding box `model` làm 2 nửa (Trái / Phải theo trục dài) hoặc 2 vùng dung sai -> bắt buộc **mỗi vùng có đúng 1 `label`**.

3. **Chống nhấp nháy kết quả (Temporal Smoothing)**:
   - Không chốt NG chỉ vì 1 frame bị rung/mờ.
   - Áp dụng **bộ đếm ổn định**: ví dụ trong 5 frame liên tiếp có >= 4 frame đạt đủ điều kiện -> chốt **OK**; nếu `model` đứng yên trên Jig quá `T` giây (ví dụ 1.0s) mà vẫn thiếu tem -> chốt **NG**.

4. **4 trạng thái hiển thị rõ ràng trên phần mềm**:
   - `IDLE / WAITING`: Chưa có thanh chiếu sáng trên Jig.
   - `CHECKING`: Đang giữ ổn định để xác nhận (khoảng 0.3–0.5s).
   - `OK` (Nền xanh lớn): Đủ `model` + `label_1` + `label_2` hợp lệ.
   - `NG` (Nền đỏ lớn + âm thanh/đèn cảnh báo): Chỉ rõ thiếu tem nào (ví dụ: *"NG — Thiếu Label Trái"* hoặc *"NG — Thiếu Label Phải"*).

---

### Bước 6: Giao tiếp phần cứng, Giao diện & Truy xuất dữ liệu (Traceability)
- **Giao diện cho công nhân (Operator UI)**:
  - Nút to, chữ rõ (**OK** / **NG**), vẽ **khung Jig ROI** và **2 vùng kiểm tra tem** màu xanh/đỏ trực tiếp lên màn hình để công nhân nhìn phát biết ngay thiếu tem ở đâu.
  - Khóa các nút chỉnh thông số (Confidence/NMS/Settings) bằng chế độ Admin/Engineer để công nhân không vô tình bấm sai.
- **Lưu ảnh & Log tự động**:
  - Tự động lưu ảnh chụp màn hình kiểm tra (đặc biệt là **100% ảnh NG** và tùy chọn ảnh OK) theo cấu trúc thư mục: `Logs/YYYY-MM-DD/OK/` và `Logs/YYYY-MM-DD/NG/`.
  - Ghi file CSV log: `Timestamp, Model, Label1_Conf, Label2_Conf, Result (OK/NG), Reason`.
  - Nguồn ảnh NG này cực kỳ quý để định kỳ train lại giúp model ngày càng thông minh hơn.
- **Tích hợp dây chuyền (nếu cần Poka-Yoke cứng)**:
  - Xuất tín hiệu ra USB-Relay / PLC / COM Port để bật đèn tháp (Xanh/Đỏ), còi báo, hoặc khóa băng tải/khóa hộp đựng hàng cho tới khi công nhân xử lý xong sản phẩm NG.

---

## 3. Lộ trình triển khai đề xuất (3 giai đoạn)

1. **Giai đoạn 1 — Thử nghiệm Offline (PoC)**:
   - Gắn tạm camera lên Jig thật, quay vài video các thao tác đặt hàng OK và cố tình làm thiếu 1 tem / 2 tem (NG).
   - Train thử bộ `best.onnx` đầu tiên, chạy test trực tiếp qua tính năng **Open Video** trên phần mềm để đo độ chính xác và tinh chỉnh ngưỡng Confidence/NMS.
2. **Giai đoạn 2 — Chạy song song tại Line (Shadow Mode)**:
   - Đặt máy tính + camera chạy thực tế tại công đoạn Assy trong 3–7 ngày song song với công nhân check uken bình thường.
   - Thu thập toàn bộ các ca **báo nhầm (False NG)** hoặc **lọt lỗi (False OK)** để bổ sung ảnh và train lại vòng 2.
3. **Giai đoạn 3 — Vận hành chính thức (Go-Live)**:
   - Bật cảnh báo OK/NG chính thức (đèn/còi/log), khóa giao diện Operator và định kỳ 1–2 tuần kiểm tra lại thư mục ảnh NG để bảo trì model.
