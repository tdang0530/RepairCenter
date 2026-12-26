# RepairCenter

Ứng dụng Windows dành cho nhân viên trung tâm sửa chữa. Bản đầu dự kiến có 17 màn hình, từ tiếp nhận thiết bị đến thanh toán và bàn giao.

Kho hiện có khung solution .NET 10 với ba project GUI, BUS và DAL. Khi chạy, ứng dụng mở cửa sổ mẫu `Form1`. Các màn hình nghiệp vụ và kết nối cơ sở dữ liệu sẽ được triển khai sau.

## Chạy trên Windows

Cài .NET 10 SDK theo [global.json](global.json). Nếu dùng Visual Studio, chọn workload **.NET desktop development**, mở [RepairCenter.slnx](RepairCenter.slnx) và chọn `RepairCenter.GUI` làm project khởi động.

Từ thư mục gốc của kho, có thể chạy bằng dòng lệnh.

```sh
dotnet build RepairCenter.slnx
dotnet run --project src/RepairCenter.GUI
```

## Kiến trúc 3 tầng

Solution gồm ba project. GUI gọi BUS, BUS gọi DAL. Kết quả đi theo chiều ngược lại. SQL Server là nơi lưu dữ liệu.

| Project | Mã nguồn và trách nhiệm | Tham chiếu trực tiếp |
| --- | --- | --- |
| [RepairCenter.GUI](src/RepairCenter.GUI) | `Forms`, `Controls`, `Dialogs`. Nhận thao tác, chuyển yêu cầu cho BUS, hiển thị kết quả và điều hướng. | RepairCenter.BUS |
| [RepairCenter.BUS](src/RepairCenter.BUS) | `Entities` và `Enums` chứa đối tượng và trạng thái. Các thư mục như `Customers` và `ServiceOrders` chứa dịch vụ, dữ liệu trao đổi với GUI và quy tắc nghiệp vụ của từng nhóm chức năng. | RepairCenter.DAL |
| [RepairCenter.DAL](src/RepairCenter.DAL) | `Repositories` đọc và ghi dữ liệu. `Persistence` dành cho DbContext, cấu hình ánh xạ và migration khi triển khai EF Core. | Không tham chiếu project khác |

### Khi triển khai một chức năng

Ví dụ, với thao tác bàn giao ở màn hình 17, `DlgHandover` gửi mã phiếu, người nhận và phụ kiện cho `HandoverService`. Dịch vụ đọc tình trạng phiếu qua DAL, kiểm tra kết quả sau sửa và điều kiện thanh toán. Nếu chưa đủ điều kiện, BUS trả lý do để GUI hiển thị. Nếu hợp lệ, `HandoverRepository` ghi biên bản, đóng phiếu và cập nhật thiết bị trong cùng một giao dịch. GUI chỉ báo thành công khi giao dịch hoàn tất và tải lại màn hình 09.

Dùng các kiểu lưu trữ riêng của DAL cho các bản ghi SQL. BUS chuyển đổi chúng sang đối tượng nghiệp vụ khi cần. Như vậy DAL không cần tham chiếu ngược đến BUS. Form không gọi trực tiếp repository hay DbContext.

## Tài liệu, dữ liệu và kiểm thử

- [docs/ERD](docs/ERD) lưu sơ đồ quan hệ dữ liệu.
- [docs/Workflow](docs/Workflow) lưu sơ đồ luồng nghiệp vụ.
- [database/seed](database/seed) lưu script tạo dữ liệu mẫu.
- [tests/RepairCenter.Tests](tests/RepairCenter.Tests) dành cho project kiểm thử sau này.

## Làm việc nhóm

Tạo nhánh `feature/*` từ `main` đã cập nhật. Trước khi mở Pull Request, build solution và ghi rõ cách kiểm thử. Thành viên khác review trước khi merge.

Khi triển khai SQL Server, mỗi thành viên dùng database local. Tham khảo [cấu hình mẫu](src/RepairCenter.GUI/appsettings.example.json) cho môi trường phát triển. Chia sẻ thay đổi cấu trúc database qua [EF Core Migrations](src/RepairCenter.DAL/Persistence/Migrations). Giữ thông tin đăng nhập, cấu hình riêng và tệp database trên máy cá nhân.
