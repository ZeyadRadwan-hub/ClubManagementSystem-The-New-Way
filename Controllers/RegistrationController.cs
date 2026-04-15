using ClubManagementSystem.Models;
using ClubManagementSystem.Repo;
using ClubManagementSystem.View_Model;
using Microsoft.AspNetCore.Mvc;

namespace ClubManagementSystem.Controllers
{
    public class RegistrationController : Controller
    {
        private readonly IGenericRepo<Registration> _registrationRepo;
        private readonly IGenericRepo<Member> _memberRepo;
        private readonly IGenericRepo<Activityy> _activityRepo;

        public RegistrationController(
            IGenericRepo<Registration> registrationRepo,
            IGenericRepo<Member> memberRepo,
            IGenericRepo<Activityy> activityRepo)
        {
            _registrationRepo = registrationRepo;
            _memberRepo = memberRepo;
            _activityRepo = activityRepo;
        }

        public IActionResult Index(RegistrationViewModel vm)
        {
            List<Registration> registrations;
            if (string.IsNullOrEmpty(vm.SearchName))
            {
                registrations = _registrationRepo.GetAll();
            }
            else
            {
                registrations = _registrationRepo.GetAll()
                                .Where(r => r.Member.Name.Contains(vm.SearchName))
                                .ToList();
            }
            foreach (var item in registrations)
            {
                item.Member = _memberRepo.GetById(item.MemberId);
                item.Activity = _activityRepo.GetById(item.ActivityId);
            }
            return View(registrations);
        }

        public IActionResult Details(int id)
        {
            var reg = _registrationRepo.GetById(id);

            if (reg == null)
            {
                return NotFound();
            }
            return View(reg);
        }

        public IActionResult Create()
        {
            var vm = new RegistrationViewModel();
            vm.Members = _memberRepo.GetAll();
            vm.Activities = _activityRepo.GetAll();
            vm.RegistrationDate = DateTime.Now; 

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(RegistrationViewModel vm)
        {
            Registration reg = new Registration();

            reg.MemberId = vm.MemberId;
            reg.ActivityId = vm.ActivityId;
            reg.RegistrationDate = vm.RegistrationDate;

            _registrationRepo.AddObject(reg);

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var reg = _registrationRepo.GetById(id);
            if (reg == null)
            {
                return NotFound();
            }

            var vm = new RegistrationViewModel();
            vm.RegistrationId = reg.RegistrationId;
            vm.MemberId = reg.MemberId;
            vm.ActivityId = reg.ActivityId;
            vm.RegistrationDate = reg.RegistrationDate;

            vm.Members = _memberRepo.GetAll();
            vm.Activities = _activityRepo.GetAll();

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, RegistrationViewModel vm)
        {
            var reg = _registrationRepo.GetById(id);
            if (reg == null)
            {
                return NotFound();
            }

            reg.MemberId = vm.MemberId;
            reg.ActivityId = vm.ActivityId;
            reg.RegistrationDate = vm.RegistrationDate;

            _registrationRepo.UpdateObject(reg);

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var reg = _registrationRepo.GetById(id);
            if (reg == null)
            {
                return NotFound();
            }
            return View(reg);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, Registration regObj)
        {
            var reg = _registrationRepo.GetById(id);
            if (reg == null)
            {
                return NotFound();
            }

            _registrationRepo.DeleteObject(reg);
            return RedirectToAction(nameof(Index));
        }
    }
}