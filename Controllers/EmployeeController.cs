using Microsoft.AspNetCore.Mvc;
using MVC_CRUD_Using_Collections.Models;

namespace MVC_CRUD_Using_Collections.Controllers
{
    public class EmployeeController : Controller
    {
         IEmployee _repo;
        public EmployeeController(IEmployee repo) { 
        _repo = repo;
        }

        public IActionResult Index()
        {
            List<Employee> emps = _repo.GetAll();
            return View(emps);
        }

        public IActionResult Details(int id)
        {
            Employee emp = _repo.GetById(id);
            return View(emp);
        }
        public IActionResult Delete(int id) {

            _repo.DeleteEmployee(id);
            return RedirectToAction("Index");
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Employee emp)
        {
            _repo.AddEmployee(emp);

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            Employee emp = _repo.GetById(id);

            return View(emp);
        }

        [HttpPost]
        public IActionResult Edit(Employee emp)
        {
            _repo.UpdateEmployee(emp);
            return RedirectToAction("Index");
        }
            
        
    }
}
