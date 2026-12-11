
# ĐỀ TÀI: HỆ THỐNG XỬ LÝ TỆP BẤT ĐỒNG BỘ

## 1. Giới thiệu đề tài

Xây dựng một hệ thống cho phép người dùng gửi yêu cầu
xử lý tệp như chuyển đổi định dạng, tạo thumbnail
hoặc nén tệp.

API tiếp nhận yêu cầu và Worker thực hiện công việc
trong nền thông qua hàng đợi RabbitMQ.

## 2. Mục tiêu

- Hiểu mô hình hệ thống ứng dụng phân tán.
- Xây dựng mô hình Client - Server.
- Phân chia chức năng giữa các thành phần.
- Chuẩn bị cấu trúc cho hệ thống xử lý tệp bất đồng bộ.

## 3. Chức năng chính

1. Người dùng gửi tệp lên hệ thống.
2. Tạo Job xử lý tệp.
3. Đưa Job vào hàng đợi.
4. Worker nhận Job và xử lý.
5. Cập nhật trạng thái Job.
6. Lưu thông tin kết quả.
7. Tra cứu trạng thái Job.
8. Tải hoặc truy cập kết quả đã xử lý.

## 4. Công nghệ dự kiến

- C#: Ngôn ngữ lập trình.
- ASP.NET Core: Xây dựng API.
- RabbitMQ: Hàng đợi thông điệp.
- SQL Server: Lưu dữ liệu.
- Docker: Triển khai hệ thống.
- GitHub: Quản lý mã nguồn.

## 5. Kết luận

Hệ thống hướng đến việc phân chia công việc thành
các dịch vụ độc lập, hỗ trợ xử lý tệp trong nền
và cho phép người dùng theo dõi kết quả.
