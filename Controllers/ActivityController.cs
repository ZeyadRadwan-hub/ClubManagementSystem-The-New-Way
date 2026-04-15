using ClubManagementSystem.Models;
using ClubManagementSystem.Repo;
using ClubManagementSystem.Repo.Implement;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClubManagementSystem.Controllers
{
    public class ActivityController : Controller
    {
        private readonly IGenericRepo<Activityy> _activity;
        public ActivityController(IGenericRepo<Activityy> activity)
        {
            _activity = activity;
        }
        // GET: MemberController
        public IActionResult Index()
        {
            var members = _activity.GetAll();
            return View(members);
        }

        // GET: MemberController/Details/5
        public IActionResult Details(int id)
        {
            var member = _activity.GetById(id);
            if (member == null)
            {
                return NotFound();
            }
            return View(member);
        }

        // GET: MemberController/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: MemberController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Activityy mb)
        {
            if (!ModelState.IsValid)
            {
                return NotFound();
            }
            if (string.IsNullOrEmpty(mb.Name) || string.IsNullOrEmpty(mb.Type))
            {
                return NotFound();
            }
            _activity.AddObject(mb);
            return RedirectToAction(nameof(Index));
        }

        // GET: MemberController/Edit/5
        public IActionResult Edit(int id)
        {
            var a = _activity.GetById(id);
            if (a == null)
            {
                return NotFound();
            }
            return View(a);
        }

        // POST: MemberController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Activityy mb)
        {
            var a = _activity.GetById(id);
            if (a == null)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                return NotFound();
            }
            _activity.UpdateObject(mb);
            return RedirectToAction(nameof(Index));
        }

        // GET: MemberController/Delete/5
        public IActionResult Delete(int id)
        {
            var a = _activity.GetById(id);
            if (a == null)
            {
                return NotFound();
            }
            return View(a);
        }

        // POST: MemberController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, Activityy mb)
        {
            var a = _activity.GetById(id);
            if (a == null)
            {
                return NotFound();
            }
            _activity.DeleteObject(a);
            return RedirectToAction(nameof(Index));
        }
    }
}
