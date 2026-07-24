using BloodBankMng.EF;
using BloodBankMng.EF.Tables;
using Microsoft.AspNetCore.Mvc;

namespace BloodBankMng.Controllers
{
    public class DonorController : Controller
    {

        private readonly BloodBankDbContext _context;

        public DonorController(BloodBankDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var donors = _context.Donors.ToList();
            return View(donors);
        }

        public IActionResult Details(int id)
        {
            var donors = _context.Donors.Find(id);
            return View(donors);

        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Donor());
        }


        [HttpPost]
        public IActionResult Create(Donor formObj)
        {
            if (!ModelState.IsValid)
            {
                return View(formObj);
            }

            _context.Donors.Add(formObj);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }


        [HttpGet]
        public IActionResult Edit(int id)
        {
            var donor = _context.Donors.Find(id);
            return View(donor);
        }


        [HttpPost]
        public IActionResult Edit(Donor formObj)
        {
            if (!ModelState.IsValid)
            {
                return View(formObj);
            }

            var exObj = _context.Donors.Find(formObj.DonorId);

            exObj.FullName = formObj.FullName;
            exObj.BloodGroup = formObj.BloodGroup;
            exObj.ContactNo = formObj.ContactNo;
            exObj.City = formObj.City;
            exObj.LastDonationDate = formObj.LastDonationDate;

            _context.SaveChanges();

            return RedirectToAction("Index");
        }


        [HttpGet]
        public IActionResult Delete(int id)
        {
            var donor = _context.Donors.Find(id);
            return View(donor);
        }


        [HttpPost]
        public IActionResult Delete(int DonorId, string Decision)
        {
            if (Decision == "Yes")
            {
                var donor = _context.Donors.Find(DonorId);

                _context.Donors.Remove(donor);

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        public IActionResult Filter(string bloodGroup)
        {
            var donors = (from d in _context.Donors
                        where d.BloodGroup == bloodGroup
                        select d).ToList();

            return View(donors);
        }

        public IActionResult SortByDonation()
        {
            var donors = (from d in _context.Donors
                        orderby d.LastDonationDate descending
                        select d).ToList();

            return View(donors);
        }

        public IActionResult DonationCount()
        {
            var data = (from d in _context.Donors
                        select new
                        {
                            DonorId = d.DonorId,
                            FullName = d.FullName,
                            BloodGroup = d.BloodGroup,
                            TotalDonations = _context.Donations.Count(c => c.DonorId == d.DonorId)
                        }).ToList();

            ViewBag.Data = data;

            return View();
        }


    }
}
