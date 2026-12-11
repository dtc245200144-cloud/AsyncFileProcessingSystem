
# Async File Processing System

## 1. Giới thiệu
Hệ thống xử lý tệp bất đồng bộ cho phép người dùng
gửi yêu cầu xử lý tệp và nhận kết quả sau khi Worker
hoàn thành công việc.

## 2. Kiến trúc hệ thống
Client -> File API -> RabbitMQ -> Processing Worker
                               |
                            Database
                               |
                          File Storage

## 3. Các project

| Project | Chức năng |
|---|---|
| Client | Giao diện/chương trình người dùng |
| FileAPI | Tiếp nhận yêu cầu |
| ProcessingWorker | Xử lý tệp trong nền |
| Shared | Chứa các lớp dữ liệu dùng chung |

## 4. Công nghệ
- C#
- .NET
- ASP.NET Core
- RabbitMQ
- SQL Server
- Docker
- GitHub

## 5. Tiến độ thực hiện

- [x] Tuần 1: Phân tích đề tài và tạo cấu trúc dự án.
- [x] Tuần 2: RESTful API.
- [x] Tuần 3: SignalR.
- [x] Tuần 4: GraphQL.
- [x] Tuần 5: gRPC.
- [x] Tuần 6: RabbitMQ.
- [x] Tuần 7: Pub-Sub và Event-Based.
- [x] Tuần 8: Triển khai hệ thống.
- [x] Tuần 9: Hoàn thiện và báo cáo.

## 6. Hướng dẫn chạy

Yêu cầu: Cài đặt .NET SDK.

Build dự án:

    dotnet build

Chạy File API:

    dotnet run --project src/FileAPI

Chạy Worker:

    dotnet run --project src/ProcessingWorker

Chạy Client:

    dotnet run --project src/Client

## 7. Tài liệu
- docs/MoTaDeTai.md
- docs/KienTrucHeThong.md
