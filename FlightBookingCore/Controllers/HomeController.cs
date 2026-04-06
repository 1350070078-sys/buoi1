using Microsoft.AspNetCore.Mvc;
using FlightBookingCore.Data;

namespace FlightBookingCore.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Search(string diemDi, string diemDen, DateTime ngayDi)
        {
            var results = _context.ChuyenBays
                .Where(c => c.MaSanBayDi.Contains(diemDi) &&
                            c.MaSanBayDen.Contains(diemDen) &&
                            c.NgayGioKhoiHanh.Date == ngayDi.Date)
                .ToList();

            return View("SearchResults", results);
        }
    }
}