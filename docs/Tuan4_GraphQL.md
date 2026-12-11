
# BÁO CÁO TUẦN 4
# XÂY DỰNG GRAPHQL

## 1. Mục tiêu
Tìm hiểu khái niệm và cơ chế hoạt động của GraphQL.
Vận dụng GraphQL để xây dựng Client đơn giản.

## 2. Công nghệ sử dụng
- C#
- ASP.NET Core
- Hot Chocolate
- GraphQL
- HttpClient
- JSON

## 3. Các thành phần đã xây dựng

### GraphQL Server
- Đăng ký Hot Chocolate.
- Xây dựng Query Schema.
- Xây dựng Resolver.
- Tạo endpoint /graphql.

### GraphQL Client
- Kết nối GraphQL Server.
- Gửi GraphQL Query.
- Nhận dữ liệu JSON.
- Hiển thị thông tin Job và File.

## 4. Các truy vấn đã thực hiện

1. jobs: Lấy danh sách công việc.
2. jobById: Tra cứu công việc theo ID.
3. fileById: Tra cứu tệp theo ID.

## 5. Kết quả
Client truy vấn dữ liệu thông qua GraphQL.
Hệ thống trả về đúng các trường dữ liệu
mà Client yêu cầu.

## 6. So sánh REST API và GraphQL

REST API sử dụng các endpoint riêng biệt
cho từng chức năng.

GraphQL cho phép Client truy vấn nhiều loại dữ liệu
thông qua một endpoint và lựa chọn trường cần lấy.

## 7. Kết luận
Đã tích hợp GraphQL vào hệ thống xử lý tệp
và xây dựng được Client truy vấn dữ liệu đơn giản.
