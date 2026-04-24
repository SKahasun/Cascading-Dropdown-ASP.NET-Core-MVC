using Microsoft.AspNetCore.Mvc;
using work_01_CascadingDropdown.Models;

namespace work_01_CascadingDropdown.Controllers
{
    public class DataController : Controller
    {
        private readonly AjxDbContext _context;
        public DataController(AjxDbContext _context)
        {
            this._context = _context;
        }
        public IActionResult Index()
        {
            var dvList = _context.DivLists.OrderBy(d => d.Name);
            ViewBag.dv = dvList;
            return View();
        }
        public JsonResult getDistrict(int id)
        {
            var list = _context.Districts.Where(d => d.DivListId == id).OrderBy(d => d.Name);
            return Json(list.ToList());
        }
        public JsonResult getUpazila(int id)
        {
            var list = _context.Upazilas.Where(u=>u.DistrictId==id).OrderBy(u=>u.Name);
            return Json(list.ToList());
        }
    }
}
