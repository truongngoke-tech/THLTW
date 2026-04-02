using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using THLTW.Data;   
using THLTW.Models; 

namespace THLTW.Controllers
{
    public class SearchController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SearchController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchString)
        {
            if (string.IsNullOrEmpty(searchString))
            {
                return View();
            }

            var result = await _context.Vehicles
                .Include(v => v.VehicleType)
                .FirstOrDefaultAsync(m => m.BienSoXe == searchString);

            if (result == null)
            {
                ViewBag.Message = "Không tìm thấy kết quả cho biển số: " + searchString;
            }

            return View(result);
        }
    }
}