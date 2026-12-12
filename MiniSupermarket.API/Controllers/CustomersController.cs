using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/customers
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")] // Yêu cầu đăng nhập bằng quyền Admin hoặc Cashier
    public class CustomersController : ControllerBase
    {
        // Dữ liệu mẫu lưu tạm trên RAM (In-Memory) phục vụ kiểm thử
        private static readonly List<Customer> _customers = new()
        {
            // Danh sách 15 khách hàng mẫu cho Bách hóa Tổng hợp Hoàng Dung
new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "Quận 1, TP. HCM", RewardPoints = 150, MembershipRank = "Vàng" },
new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "Quận 3, TP. HCM", RewardPoints = 50, MembershipRank = "Bạc" },
new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "Quận Gò Vấp, TP. HCM", RewardPoints = 10, MembershipRank = "Chuẩn" },
new Customer { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "Quận Bình Thạnh, TP. HCM", RewardPoints = 520, MembershipRank = "Bạch Kim" },
new Customer { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "Quận Phú Nhuận, TP. HCM", RewardPoints = 80, MembershipRank = "Bạc" },
new Customer { CustomerId = 6, CustomerName = "Đặng Thu Thảo", PhoneNumber = "0932112244", Address = "Quận 7, TP. HCM", RewardPoints = 310, MembershipRank = "Vàng" },
new Customer { CustomerId = 7, CustomerName = "Hoàng Minh Tuấn", PhoneNumber = "0977654321", Address = "TP. Thủ Đức, TP. HCM", RewardPoints = 25, MembershipRank = "Chuẩn" },
new Customer { CustomerId = 8, CustomerName = "Bùi Thị Lan Anh", PhoneNumber = "0903987654", Address = "Quận Tân Bình, TP. HCM", RewardPoints = 640, MembershipRank = "Bạch Kim" },
new Customer { CustomerId = 9, CustomerName = "Ngô Quốc Bảo", PhoneNumber = "0912345987", Address = "Quận 10, TP. HCM", RewardPoints = 95, MembershipRank = "Bạc" },
new Customer { CustomerId = 10, CustomerName = "Đỗ Ngọc Hân", PhoneNumber = "0945678123", Address = "Quận Tân Phú, TP. HCM", RewardPoints = 220, MembershipRank = "Vàng" },
new Customer { CustomerId = 11, CustomerName = "Lý Hoàng Phúc", PhoneNumber = "0968123456", Address = "Quận 5, TP. HCM", RewardPoints = 5, MembershipRank = "Chuẩn" },
new Customer { CustomerId = 12, CustomerName = "Vũ Thị Kim Oanh", PhoneNumber = "0908765123", Address = "Quận 12, TP. HCM", RewardPoints = 410, MembershipRank = "Vàng" },
new Customer { CustomerId = 13, CustomerName = "Trịnh Công Sơn", PhoneNumber = "0938456123", Address = "Quận Bình Tân, TP. HCM", RewardPoints = 70, MembershipRank = "Bạc" },
new Customer { CustomerId = 14, CustomerName = "Phan Thị Mỹ Duyên", PhoneNumber = "0981239876", Address = "Quận 4, TP. HCM", RewardPoints = 850, MembershipRank = "Bạch Kim" },
new Customer { CustomerId = 15, CustomerName = "Dương Văn Hùng", PhoneNumber = "0919283746", Address = "Quận 8, TP. HCM", RewardPoints = 35, MembershipRank = "Chuẩn" }
        };

        // 1. READ: Lấy toàn bộ danh sách khách hàng (GET /api/customers)
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_customers);
        }

        // 2. READ: Lấy chi tiết một khách hàng theo ID (GET /api/customers/{id})
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var customer = _customers.FirstOrDefault(c => c.CustomerId == id);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng!" });
            }
            return Ok(customer);
        }

        // 3. SEARCH: Tìm kiếm khách hàng theo Tên hoặc Số điện thoại (GET /api/customers/search?keyword=...)
        [HttpGet("search")]
        public IActionResult Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập tên hoặc số điện thoại cần tìm!" });
            }

            var result = _customers
                .Where(c => c.CustomerName.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                         || c.PhoneNumber.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return Ok(result);
        }

        // 4. CREATE: Thêm mới khách hàng (POST /api/customers)
        [HttpPost]
        public IActionResult Create([FromBody] Customer newCustomer)
        {
            if (string.IsNullOrWhiteSpace(newCustomer.CustomerName) || string.IsNullOrWhiteSpace(newCustomer.PhoneNumber))
            {
                return BadRequest(new { message = "Tên khách hàng và số điện thoại không được để trống!" });
            }

            // Kiểm tra trùng số điện thoại
            if (_customers.Any(c => c.PhoneNumber == newCustomer.PhoneNumber))
            {
                return Conflict(new { message = "Số điện thoại này đã tồn tại trong hệ thống!" });
            }

            // Tự động tăng ID
            newCustomer.CustomerId = _customers.Count > 0 ? _customers.Max(c => c.CustomerId) + 1 : 1;
            _customers.Add(newCustomer);

            return CreatedAtAction(nameof(GetById), new { id = newCustomer.CustomerId }, newCustomer);
        }

        // 5. UPDATE: Cập nhật thông tin khách hàng (PUT /api/customers/{id})
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Customer updateCustomer)
        {
            var customer = _customers.FirstOrDefault(c => c.CustomerId == id);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần sửa!" });
            }

            customer.CustomerName = updateCustomer.CustomerName;
            customer.PhoneNumber = updateCustomer.PhoneNumber;
            customer.Address = updateCustomer.Address;
            customer.RewardPoints = updateCustomer.RewardPoints;
            customer.MembershipRank = updateCustomer.MembershipRank;

            return NoContent();
        }

        // 6. DELETE: Chỉ tài khoản có Role = Admin mới được phép xóa khách hàng (DELETE /api/customers/{id})
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var customer = _customers.FirstOrDefault(c => c.CustomerId == id);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });
            }

            _customers.Remove(customer);
            return NoContent();
        }
    }
}
