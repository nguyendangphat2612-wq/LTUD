# Mini-SuperMarket-NGUYENDANGPHAT

Bài thực hành Buổi 1 + Buổi 2 – Lập trình Ứng dụng .NET Core: **Hệ thống Quản lý Siêu thị Mini** (Backend Web API + WinForms Client), Buổi 2 bổ sung **bảo mật JWT & phân quyền**.

## Cấu trúc Solution

| Project | Mô tả |
|---|---|
| `MiniSupermarket.API` | ASP.NET Core Web API (.NET 8, Controllers + Swagger, JWT Bearer), dữ liệu In-Memory |
| `MiniSupermarket.WinForms` | Windows Forms App (.NET 8) gọi API bằng `HttpClient` + `System.Net.Http.Json` |

## Chức năng

- **Nhóm hàng (Categories):** `GET /api/categories`, `GET /api/categories/{id}`, `GET /api/categories/search?keyword=`, `POST`, `PUT /{id}`, `DELETE /{id}`
- **Khách hàng (Customers – bài tập mở rộng):** tương tự, tìm kiếm theo **Tên hoặc Số điện thoại**; thêm trùng SĐT trả về `409 Conflict`
- WinForms: `FormMain` (menu), `FormCategoryManagement`, `FormCustomerManagement` – đầy đủ Thêm / Sửa / Xóa / Tìm kiếm / Tải lại

## Bảo mật JWT & Phân quyền (Buổi 2)

- **`AuthController`**: `POST /api/auth/login` kiểm tra tài khoản và cấp JWT Token (HS256, hạn 2 giờ, chứa claim Name + Role).
- **Cấu hình JWT** trong `Program.cs` (`AddAuthentication` + `AddJwtBearer`, `UseAuthentication()` trước `UseAuthorization()`); khóa bí mật đọc từ `JwtSettings:Secret` trong `appsettings.json`. Swagger UI có nút **Authorize** để dán `Bearer {token}`.
- **`CategoriesController`**: gắn `[Authorize]`, riêng `DELETE` chỉ **Admin**; thêm `GET /api/categories/admin-dashboard` (chỉ Admin) và `GET /api/categories/staff-pos` (Admin, Cashier).
- **`CustomersController`**: `[Authorize(Roles = "Admin,Cashier")]` cho toàn bộ lớp, riêng `DELETE` chỉ **Admin**.
- **Data Annotations** trên `Customer`: `[Required]`, `[StringLength]`, `[RegularExpression]` (SĐT 10 số, bắt đầu bằng 0), `[Range]` (điểm tích lũy ≥ 0) → dữ liệu sai trả về `400 BadRequest`.
- **WinForms**: `SessionManager` (lưu Token + Role), `ApiClientService`, `FormLogin` (màn hình khởi chạy đầu tiên), mọi lời gọi API trong `FormCategoryManagement` / `FormCustomerManagement` đều gắn `Authorization: Bearer ...` qua `GetAuthenticatedClient()`; `FormCategoryManagement` và `FormCustomerManagement` khóa nút **Xóa** khi đăng nhập bằng Cashier; `FormMain` có nút **Đăng xuất** (xóa Token trong `SessionManager`, đóng các form quản lý và quay về `FormLogin`).

| Tài khoản | Mật khẩu | Vai trò |
|---|---|---|
| `admin` | `123456` | Admin (toàn quyền) |
| `cashier` | `123456` | Cashier (không được xóa nhóm hàng và khách hàng, không vào `admin-dashboard`) |

### Kịch bản kiểm thử trên Swagger

| Kịch bản | Kết quả mong đợi |
|---|---|
| `GET /api/categories` khi chưa có Token | `401 Unauthorized` |
| Đăng nhập `cashier`, `GET /api/categories/staff-pos` | `200 OK` |
| Đăng nhập `cashier`, `GET /api/categories/admin-dashboard` | `403 Forbidden` |
| Đăng nhập `admin`, `GET /api/categories/admin-dashboard` | `200 OK` |
| `GET /api/customers` khi chưa có Token | `401 Unauthorized` |
| `POST /api/customers` với SĐT `12345` hoặc `RewardPoints = -10` | `400 BadRequest` kèm thông báo lỗi |
| `cashier` gọi `DELETE /api/customers/1` hoặc `DELETE /api/categories/1` | `403 Forbidden` |
| `admin` gọi `DELETE /api/customers/1` hoặc `DELETE /api/categories/1` | `204 No Content` |

## Yêu cầu

- Visual Studio 2022 (workload *ASP.NET and web development* và *.NET desktop development*)
- .NET 8 SDK, hệ điều hành Windows (WinForms)

## Cách chạy

1. Mở file `Mini-SuperMarket-nguyenvietloc.sln` bằng Visual Studio 2022.
2. Chuột phải Solution → **Configure Startup Projects…** → chọn **Multiple startup projects**, đặt `MiniSupermarket.API` (Start) và `MiniSupermarket.WinForms` (Start), API ở trên WinForms.
   - Hoặc chạy lần lượt: đặt `MiniSupermarket.API` làm Startup → **F5** (mở Swagger UI), sau đó chạy `MiniSupermarket.WinForms`.
3. Kiểm thử trên Swagger UI: `https://localhost:7123/swagger`.
4. API chạy ở `https://localhost:7123`. Nếu Visual Studio cấp port khác, sửa hằng `BaseUrl` trong `SessionManager.cs` (lớp `ApiClientService`).

## Upload lên GitHub

●	Họ tên sinh viên: [nguyen dang phat]
●	Mã sinh viên: [2124110199]
●	Lớp học phần: [CCQ2411F]

