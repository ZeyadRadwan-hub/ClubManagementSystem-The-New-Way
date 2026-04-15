using ClubManagementSystem.Models;
using ClubManagementSystem.Repo;
using Microsoft.AspNetCore.Mvc;

namespace ClubManagementSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IGenericRepo<Member> _member;
        public MemberController(IGenericRepo<Member> member)
        {
            _member = member;
        }
        // GET: MemberController
        public IActionResult Index()
        {
            var members = _member.GetAll();
            return View(members);
        }

        // GET: MemberController/Details/5
        public IActionResult Details(int id)
        {
            var member = _member.GetById(id);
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
        public IActionResult Create(Member mb)
        {
            if(!ModelState.IsValid)
            {
                return NotFound();
            }
            if(string.IsNullOrEmpty(mb.Name) || string.IsNullOrEmpty(mb.Phone))
            {
                return NotFound();
            }
            _member.AddObject(mb);
            return RedirectToAction(nameof(Index));
        }

        // GET: MemberController/Edit/5
        public IActionResult Edit(int id)
        {
            var a = _member.GetById(id);
            if (a == null)
            {
                return NotFound();
            }
            return View(a);
        }

        // POST: MemberController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Member mb)
        {
            var a = _member.GetById(id);
            if (a == null)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                return NotFound();
            }
            _member.UpdateObject(mb);
            return RedirectToAction(nameof(Index));
        }

        // GET: MemberController/Delete/5
        public IActionResult Delete(int id)
        {
            var a = _member.GetById(id);
            if (a == null)
            {
                return NotFound();
            }
            return View(a);
        }

        // POST: MemberController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, Member mb)
        {
            var a = _member.GetById(id);
            if (a == null)
            {
                return NotFound();
            }
            _member.DeleteObject(a);
            return RedirectToAction(nameof(Index));
        }
    }
}
