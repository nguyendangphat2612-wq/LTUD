using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/categories
    [ApiController]
    [Authorize] // Bắt buộc phải có Token hợp lệ mới gọi được các API trong Controller này
    public class CategoriesController : ControllerBase
    {
        // Dữ liệu mẫu lưu tạm trên bộ nhớ RAM (In-Memory) phục vụ kiểm thử khi chưa có Database
        private static readonly List<Category> _categories = new()
        {
            // Danh sách 15 danh mục sản phẩm cho Bách hóa Tổng hợp Hoàng Dung
new Category { CategoryId = 1, CategoryName = "Bánh kẹo & Đồ ăn vặt", Description = "Snack, bánh quy, kẹo dẻo, hạt sấy khô" },
new Category { CategoryId = 2, CategoryName = "Nước giải khát & Trà", Description = "Nước ngọt, nước khoáng, trà đóng chai, nước tăng lực" },
new Category { CategoryId = 3, CategoryName = "Sữa & Sản phẩm từ sữa", Description = "Sữa tươi, sữa đặc, sữa chua, phô mai" },
new Category { CategoryId = 4, CategoryName = "Mì gói & Thực phẩm ăn liền", Description = "Mì ăn liền, phở khô, bún khô, cháo gói" },
new Category { CategoryId = 5, CategoryName = "Gia vị & Dầu ăn", Description = "Nước mắm, nước tương, hạt nêm, đường, dầu thực vật" },
new Category { CategoryId = 6, CategoryName = "Gạo, Bột & Ngũ cốc", Description = "Gạo tẻ, gạo nếp, bột mì, bột năng, ngũ cốc dinh dưỡng" },
new Category { CategoryId = 7, CategoryName = "Đồ hộp & Thực phẩm khô", Description = "Cá hộp, thịt hộp, xúc xích tiệt trùng, nấm khô, mộc nhĩ" },
new Category { CategoryId = 8, CategoryName = "Cà phê & Đồ uống hòa tan", Description = "Cà phê hòa tan, cà phê phin, trà túi lọc, bột ca cao" },
new Category { CategoryId = 9, CategoryName = "Bia & Đồ uống có cồn", Description = "Bia lon, bia chai, rượu nấu ăn, nước trái cây lên men" },
new Category { CategoryId = 10, CategoryName = "Hóa mỹ phẩm & Chăm sóc cá nhân", Description = "Dầu gội, sữa tắm, kem đánh răng, bàn chải, lăn khử mùi" },
new Category { CategoryId = 11, CategoryName = "Giặt giũ & Vệ sinh nhà cửa", Description = "Bột giặt, nước giặt, nước xả vải, nước rửa chén, nước lau sàn" },
new Category { CategoryId = 12, CategoryName = "Khăn giấy & Đồ dùng một lần", Description = "Giấy vệ sinh, khăn giấy ăn, màng bọc thực phẩm, túi rác, ly nhựa" },
new Category { CategoryId = 13, CategoryName = "Chăm sóc mẹ & Bé", Description = "Tã bỉm, khăn ướt em bé, sữa bột, phấn rôm" },
new Category { CategoryId = 14, CategoryName = "Đồ gia dụng & Điện dân dụng", Description = "Pin tiểu, bóng đèn, bật lửa, ổ cắm điện, móc phơi đồ" },
new Category { CategoryId = 15, CategoryName = "Văn phòng phẩm & Tiện ích", Description = "Bút bi, vở học sinh, băng keo, kéo, bao lì xì" }
        };

        // 1. READ: Lấy toàn bộ danh sách nhóm hàng (GET /api/categories)
        [HttpGet]
        public IActionResult GetAll()
        {
            // Trả về mã 200 OK kèm theo danh sách JSON
            return Ok(_categories);
        }

        // 2. READ: Lấy chi tiết một nhóm hàng theo ID (GET /api/categories/{id})
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var cat = _categories.FirstOrDefault(c => c.CategoryId == id);
            if (cat == null)
            {
                // Trả về mã lỗi 404 nếu không tìm thấy ID tương ứng
                return NotFound(new { message = "Không tìm thấy nhóm hàng!" });
            }
            return Ok(cat);
        }

        // 3. SEARCH: Tìm kiếm nhóm hàng theo từ khóa qua Query String (GET /api/categories/search?keyword=...)
        [HttpGet("search")]
        public IActionResult Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập từ khóa!" });
            }

            // Lọc danh sách theo tên chứa từ khóa (không phân biệt chữ hoa/thường)
            var result = _categories
                .Where(c => c.CategoryName.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return Ok(result);
        }

        // 4. CREATE: Thêm mới nhóm hàng (POST /api/categories)
        [HttpPost]
        public IActionResult Create([FromBody] Category newCat)
        {
            if (string.IsNullOrWhiteSpace(newCat.CategoryName))
            {
                return BadRequest(new { message = "Tên không được trống!" });
            }

            // Tự động tăng ID tiếp theo
            newCat.CategoryId = _categories.Count > 0 ? _categories.Max(c => c.CategoryId) + 1 : 1;
            _categories.Add(newCat);

            // Trả về mã 201 Created kèm đường dẫn dẫn tới bản ghi mới tạo
            return CreatedAtAction(nameof(GetById), new { id = newCat.CategoryId }, newCat);
        }

        // 5. UPDATE: Cập nhật thông tin nhóm hàng (PUT /api/categories/{id})
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Category updateCat)
        {
            var cat = _categories.FirstOrDefault(c => c.CategoryId == id);
            if (cat == null)
            {
                return NotFound(new { message = "Không tìm thấy nhóm hàng cần sửa!" });
            }

            // Cập nhật giá trị mới
            cat.CategoryName = updateCat.CategoryName;
            cat.Description = updateCat.Description;

            // Trả về mã 204 NoContent biểu thị cập nhật thành công nhưng không cần trả về dữ liệu mới
            return NoContent();
        }

        // 6. DELETE: Chỉ tài khoản có Role = Admin mới được phép xóa nhóm hàng (DELETE /api/categories/{id})
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var cat = _categories.FirstOrDefault(c => c.CategoryId == id);
            if (cat == null)
            {
                return NotFound(new { message = "Không tìm thấy nhóm hàng cần xóa!" });
            }

            _categories.Remove(cat);
            return NoContent();
        }

        // 7. Kiểm tra quyền Admin (Chỉ tài khoản có Role = Admin mới được gọi)
        [HttpGet("admin-dashboard")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAdminDashboard()
        {
            return Ok(new { message = "Chào mừng Admin! Bạn có toàn quyền quản trị hệ thống siêu thị mini." });
        }

        // 8. Kiểm tra quyền chung cho nhân viên (Cả Admin và Cashier đều gọi được)
        [HttpGet("staff-pos")]
        [Authorize(Roles = "Admin,Cashier")]
        public IActionResult GetStaffPos()
        {
            return Ok(new { message = "Màn hình POS Thu ngân sẵn sàng phục vụ bán hàng." });
        }
    }
}
