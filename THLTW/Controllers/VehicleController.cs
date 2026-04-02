using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using THLTW.Data;
using THLTW.Models;
using Microsoft.AspNetCore.Authorization;

namespace THLTW.Controllers
{
    public class VehiclesController : Controller
    {
        private readonly ApplicationDbContext _context;
        public VehiclesController(ApplicationDbContext context) => _context = context;

        // Hiển thị danh sách hồ sơ vi phạm
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var list = _context.Vehicles
                .Include(v => v.VehicleType)
                .OrderByDescending(v => v.Id);
            return View(await list.ToListAsync());
        }

        // Xem chi tiết một hồ sơ
        [Authorize]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var vehicle = await _context.Vehicles
                .Include(v => v.VehicleType)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (vehicle == null) return NotFound();
            return View(vehicle);
        }

        // Giao diện thêm mới hồ sơ
        [Authorize]
        public IActionResult Create()
        {
            ViewBag.VehicleTypeId = new SelectList(_context.VehicleTypes, "Id", "Name");
            return View();
        }

        // Xử lý thêm mới hồ sơ với NHIỀU HÌNH ẢNH
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Create(Vehicle vehicle, List<IFormFile> HinhAnhFiles)
        {
            if (ModelState.IsValid)
            {
                // Xử lý tải lên nhiều ảnh cùng lúc
                if (HinhAnhFiles != null && HinhAnhFiles.Count > 0)
                {
                    List<string> savedFileNames = new List<string>();
                    string uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");

                    if (!Directory.Exists(uploadDir))
                    {
                        Directory.CreateDirectory(uploadDir);
                    }

                    foreach (var file in HinhAnhFiles)
                    {
                        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                        string path = Path.Combine(uploadDir, fileName);

                        using (var stream = new FileStream(path, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }
                        savedFileNames.Add(fileName);
                    }
                    // Lưu danh sách tên ảnh cách nhau bằng dấu phẩy vào DB
                    vehicle.DanhSachHinhAnh = string.Join(",", savedFileNames);
                }

                vehicle.ThoiGianViPham = DateTime.Now;
                vehicle.TrangThai = false;
                _context.Add(vehicle);
                await _context.SaveChangesAsync();

                // Điều hướng về trang tìm kiếm hoặc danh sách tùy nghiệp vụ
                return RedirectToAction("Index", "Search");
            }
            ViewBag.VehicleTypeId = new SelectList(_context.VehicleTypes, "Id", "Name", vehicle.VehicleTypeId);
            return View(vehicle);
        }

        // Duyệt hồ sơ vi phạm (Chuyển trạng thái)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> XuLy(int id)
        {
            var vehicle = await _context.Vehicles.FindAsync(id);
            if (vehicle != null)
            {
                vehicle.TrangThai = true;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Vehicles/Delete/1 - Xác nhận xóa (Fix lỗi 404 trong image_f30161.png)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var vehicle = await _context.Vehicles
                .Include(v => v.VehicleType)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (vehicle == null) return NotFound();
            return View(vehicle);
        }

        // POST: Vehicles/Delete/1 - Thực hiện xóa và dọn dẹp tệp tin
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var vehicle = await _context.Vehicles.FindAsync(id);
            if (vehicle != null)
            {
                // Dọn dẹp toàn bộ ảnh trong thư mục wwwroot/images
                if (!string.IsNullOrEmpty(vehicle.DanhSachHinhAnh))
                {
                    var images = vehicle.DanhSachHinhAnh.Split(',');
                    foreach (var imgName in images)
                    {
                        string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", imgName);
                        if (System.IO.File.Exists(path))
                        {
                            System.IO.File.Delete(path);
                        }
                    }
                }
                _context.Vehicles.Remove(vehicle);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}