var builder = WebApplication.CreateBuilder(args);
// Giu hai danh sach: Cac dich vu (service) can thiet cho ung dung va (Configuration) cau hinh chung
// Service: Lop ho tro cung cap cac chuc nang nhu, ket noi SQLsever, logging, dependency injection, routing, authentication, v.v.
// Configuration: Lop ho tro doc cac cau hinh tu file appsettings.json, bien moi truong, v.v.


// Add services to the container.

// ===== ĐĂNG KÝ CONTROLLERS (Web API) =====
builder.Services.AddControllers();
// Cho phép:
// - Tạo Controllers xử lý HTTP requests
// - Model Binding: JSON request → C# object tự động
// - JSON Serialization: C# object → JSON response tự động
// - Validation: Kiểm tra [Required], [Range]...
// 
// Ví dụ:
// [HttpGet] public IActionResult GetAll() => Ok(products);
// [HttpPost] public IActionResult Create([FromBody] Product p) { ... }


// ===== ĐĂNG KÝ OPENAPI (Tài liệu API tự động) =====
builder.Services.AddOpenApi();
// Tác dụng:
// - Tự động quét Controllers và tạo file JSON mô tả APIs
// - File chứa: endpoints, methods, request/response schemas, validation rules
// - Frontend/Mobile dùng file này để biết cách gọi API






var app = builder.Build();
// Build: Tao ung dung web tu cac dich vu va cau hinh da dang ky truoc do.

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())  // IseDevelopment: Kiem tra xem ung dung chay trong moi truong LOCAL hay khong
{
    app.MapOpenApi(); // Tạo một endpoint (URL) để tải tài liệu API 
}

app.UseHttpsRedirection(); // Bắt buộc dùng HTTPS

app.UseAuthorization(); // Kiểm tra quyền truy cập (nếu có)

app.MapControllers(); // Kết nối các HTTP request đến đúng Controller xử lý

app.Run();




//Scaffold - DbContext "Server=.\SQLEXPRESS;Database=Emedicine;Trusted_Connection=True;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models