using Code_first_Ef_Core_employee.Models;
using Microsoft.AspNetCore.Mvc;

namespace Code_first_Ef_Core_employee.Controllers
{
    public class EmployeeController : Controller
    {
        readonly private EmpDbcontex _contex;
        public EmployeeController(EmpDbcontex contex)
        {
            _contex = contex;
        }
        public IActionResult Index()
        {
            var employees = _contex.Employees.ToList();

            return View(employees);
        }
        public IActionResult Create()
        {

            return View();

        }
        [HttpPost]
        public IActionResult create(Employee employee)
        { 
            if(ModelState.IsValid)
            {
                _contex.Employees.Add(employee);
                _contex.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(employee);
        }
        public IActionResult Details(int id)
        {
            var employee= _contex.Employees.FirstOrDefault(x => x.Id == id);
            if(employee == null)
            {
                return NotFound();
            }
            return View(employee);
        }
        public IActionResult Edit(int id)
        {
            var employee=_contex.Employees.FirstOrDefault(y => y.Id == id);
            if (employee == null)
            {
                return NotFound();
            }
            return View(employee);
        }
        public IActionResult Edit(Employee employee)
        {
           if (ModelState.IsValid)
            {
                _contex.Employees.Update(employee);
                _contex.SaveChanges();
                return RedirectToAction("Index");

            }
           return View(employee);
               
        }
        public IActionResult Delete(int id)
        {
            var employee=_contex.Employees.FirstOrDefault(z=>z.Id==id);
            if (employee == null)
            {
                return NotFound();
            }
            return View(employee);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult confirmdelete(int id)
        {
            var employee=_contex.Employees.FirstOrDefault(e=>e.Id==id);
            if (employee == null)
            {
                return NotFound();
            }
            _contex.Employees.Remove(employee);
            _contex.SaveChanges();
            return RedirectToAction("Index");
        }

    }
}

