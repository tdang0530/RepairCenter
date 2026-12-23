# RepairCenter

Ứng dụng Windows dành cho nhân viên trung tâm sửa chữa. Bản đầu dự kiến có 17 màn hình, từ tiếp nhận thiết bị đến thanh toán và bàn giao.

Kho hiện có khung solution .NET 10 với bốn project. Khi chạy, ứng dụng mở cửa sổ mẫu `Form1`. Các màn hình nghiệp vụ và kết nối cơ sở dữ liệu sẽ được triển khai sau.

## Chạy trên Windows

Cài .NET 10 SDK theo [global.json](global.json). Nếu dùng Visual Studio, chọn workload **.NET desktop development**, mở [RepairCenter.slnx](RepairCenter.slnx) và chọn `RepairCenter.WinForms` làm project khởi động.

Từ thư mục gốc của kho, có thể chạy bằng dòng lệnh.

```sh
dotnet build RepairCenter.slnx
dotnet run --project src/RepairCenter.WinForms
```

## Cấu trúc mã nguồn

| Project | Trách nhiệm | Tham chiếu |
| --- | --- | --- |
| [WinForms](src/RepairCenter.WinForms) | Cửa sổ trong `Forms`, trang nhúng trong `Controls`, hộp thoại trong `Dialogs` | Application, Infrastructure |
| [Application](src/RepairCenter.Application) | Điều phối nghiệp vụ, kiểm tra dữ liệu, khai báo DTO và interface repository theo từng phân hệ | Domain |
| [Domain](src/RepairCenter.Domain) | Thực thể, trạng thái và quy tắc nghiệp vụ | Không phụ thuộc project khác |
| [Infrastructure](src/RepairCenter.Infrastructure) | Truy cập SQL Server qua EF Core, quản lý ánh xạ dữ liệu, migration và repository | Application, Domain |

Giao diện gọi các dịch vụ của Application. WinForms dùng Infrastructure tại `Program.cs` để đăng ký các thành phần truy cập dữ liệu.

## Tài liệu, dữ liệu và kiểm thử

- [docs/ERD](docs/ERD) lưu sơ đồ quan hệ dữ liệu.
- [docs/Workflow](docs/Workflow) lưu sơ đồ luồng nghiệp vụ.
- [database/seed](database/seed) lưu script tạo dữ liệu mẫu.
- [tests/RepairCenter.Tests](tests/RepairCenter.Tests) dành cho project kiểm thử sau này.

## Làm việc nhóm

Tạo nhánh `feature/*` từ `main` đã cập nhật. Trước khi mở Pull Request, build solution và ghi rõ cách kiểm thử. Thành viên khác review trước khi merge.

Khi triển khai SQL Server, mỗi thành viên dùng database local. Tham khảo [cấu hình mẫu](src/RepairCenter.WinForms/appsettings.example.json) cho môi trường phát triển. Chia sẻ thay đổi cấu trúc database qua [EF Core Migrations](src/RepairCenter.Infrastructure/Persistence/Migrations). Giữ thông tin đăng nhập, cấu hình riêng và tệp database trên máy cá nhân.
