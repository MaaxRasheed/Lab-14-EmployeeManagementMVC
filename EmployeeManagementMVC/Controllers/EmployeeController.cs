using EmployeeManagementMVC.Models;
using EmployeeManagementMVC.Models.context;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementMVC.Controllers
{
    public class EmployeeController : Controller
    {
     


        private readonly empcontext _context;

        public EmployeeController(empcontext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.employe.ToList());
        }

        public IActionResult create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.employe.Add(employee);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(employee);
        }

        public IActionResult Edit(int id)
        {
            return View(_context.employe.Find(id));
        }

        [HttpPost]
        public IActionResult Edit(Employee employee)
        {
            _context.employe.Update(employee);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var employee = _context.employe.Find(id);
            _context.employe.Remove(employee);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }



    }
}
