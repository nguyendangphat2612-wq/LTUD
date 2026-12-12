using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    // Lớp tĩnh lưu trữ phiên làm việc (Token & Vai trò) dùng chung cho toàn bộ các Form
    public static class SessionManager
    {
        // Lưu trữ JWT Token nhận từ Server sau khi đăng nhập thành công
        public static string JwtToken { get; set; } = string.Empty;

        // Lưu trữ vai trò người dùng (Admin / Cashier) để phân quyền giao diện
        public static string CurrentRole { get; set; } = string.Empty;

        // Xóa phiên làm việc khi đăng xuất
        public static void Clear()
        {
            JwtToken = string.Empty;
            CurrentRole = string.Empty;
        }
    }

    // Lớp dịch vụ hỗ trợ gọi API đăng nhập và gọi dữ liệu có gắn kèm Bearer Token
    public static class ApiClientService
    {
        // Địa chỉ gốc của Web API (Nhớ chỉnh số Port khớp với API của bạn)
        public const string BaseUrl = "https://localhost:7123/api/";

        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri(BaseUrl)
        };

        // Hàm gọi API đăng nhập lấy Token
        public static async Task<bool> LoginAsync(string username, string password)
        {
            var loginObj = new { Username = username, Password = password };
            var response = await _client.PostAsJsonAsync("auth/login", loginObj);

            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(jsonString);
                SessionManager.JwtToken = doc.RootElement.GetProperty("token").GetString() ?? string.Empty;
                SessionManager.CurrentRole = doc.RootElement.GetProperty("role").GetString() ?? string.Empty;
                return true;
            }
            return false;
        }

        // Hàm gọi API lấy dữ liệu có gắn kèm Bearer Token bảo mật
        public static async Task<string> GetDataWithTokenAsync(string endpoint)
        {
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            var response = await _client.GetAsync(endpoint);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                throw new Exception("Phiên làm việc hết hạn hoặc chưa đăng nhập!");
            }
            throw new Exception("Lỗi khi gọi dữ liệu từ Server.");
        }

        // Tạo HttpClient đã gắn sẵn Bearer Token (dùng chung cho các Form quản lý)
        public static HttpClient CreateAuthenticatedClient()
        {
            var client = new HttpClient { BaseAddress = new Uri(BaseUrl) };
            if (!string.IsNullOrEmpty(SessionManager.JwtToken))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }
            return client;
        }

        // Đọc thông báo lỗi từ phản hồi của Server (401, 403, 400 Validation...) để hiển thị cho người dùng
        public static async Task<string> GetErrorMessageAsync(HttpResponseMessage response, string defaultMessage)
        {
            switch (response.StatusCode)
            {
                case System.Net.HttpStatusCode.Unauthorized:
                    return "Phiên làm việc hết hạn hoặc chưa đăng nhập!";
                case System.Net.HttpStatusCode.Forbidden:
                    return "Bạn không có quyền thực hiện chức năng này!";
            }

            try
            {
                var body = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(body);
                var root = doc.RootElement;

                // 400 do Data Annotations: { "errors": { "PhoneNumber": ["..."], ... } }
                if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
                {
                    var messages = new List<string>();
                    foreach (var field in errors.EnumerateObject())
                        foreach (var msg in field.Value.EnumerateArray())
                            messages.Add("- " + msg.GetString());
                    if (messages.Count > 0) return string.Join(Environment.NewLine, messages);
                }

                // Lỗi nghiệp vụ dạng { "message": "..." }
                if (root.TryGetProperty("message", out var message) && message.ValueKind == JsonValueKind.String)
                    return message.GetString() ?? defaultMessage;
            }
            catch
            {
                // Bỏ qua nếu phản hồi không phải JSON
            }
            return defaultMessage;
        }
    }
}
