
# KIẾN TRÚC HỆ THỐNG

## 1. Sơ đồ tổng quan

```mermaid
flowchart TD
    C[Client] -->|Gửi tệp và yêu cầu| API[File API]

    API -->|Lưu thông tin Job| DB[(Database)]

    API -->|Gửi thông điệp| MQ[(RabbitMQ)]

    MQ -->|Chuyển Job| W[Processing Worker]

    W -->|Cập nhật trạng thái| DB

    W -->|Lưu tệp kết quả| FS[(File Storage)]

    C -->|Tra cứu Job| API

    API -->|Trả thông tin| C
```

## 2. Mô tả các thành phần

### Client
Là chương trình phía người dùng, gửi yêu cầu
và theo dõi kết quả xử lý tệp.

### File API
Tiếp nhận yêu cầu từ Client, tạo Job,
quản lý thông tin và gửi thông điệp vào RabbitMQ.

### RabbitMQ
Tiếp nhận và lưu trữ thông điệp trong hàng đợi
để Worker xử lý.

### Processing Worker
Nhận Job từ RabbitMQ và thực hiện
các thao tác xử lý tệp.

### Database
Lưu thông tin tệp, Job và trạng thái xử lý.

### File Storage
Lưu tệp ban đầu và tệp sau khi xử lý.

## 3. Luồng hoạt động

1. Người dùng gửi tệp qua Client.
2. File API tiếp nhận yêu cầu.
3. File API tạo Job và lưu thông tin.
4. File API gửi thông điệp đến RabbitMQ.
5. Worker nhận Job.
6. Worker tiến hành xử lý tệp.
7. Worker lưu kết quả vào File Storage.
8. Worker cập nhật trạng thái vào Database.
9. Người dùng tra cứu và nhận kết quả.
