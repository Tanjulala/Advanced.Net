using BloodBankMng.EF;
using BloodBankMng.EF.Tables;
using Microsoft.AspNetCore.Mvc;

namespace BloodBankMng.Controllers
{
    public class DonationController : Controller
    {
        private readonly BloodBankDbContext _context;

        public DonationController(BloodBankDbContext context)
        {
            _context = context;
        }

        public IActionResult TotalVolume()
        {
            var data = (from d in _context.Donations
                        select d.VolumeMi).Sum();

            ViewBag.TotalVolume = data;

            return View();
        }
    }
}
