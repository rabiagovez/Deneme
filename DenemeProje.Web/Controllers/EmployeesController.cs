using DenemeProje.Data.Repositories.Abstractions;
using DenemeProje.Data.UnitOfWorks;
using DenemeProje.Entity.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DenemeProje.Web.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly DenemeProje.Service.Services.EmployeeService _employeeService;
        private readonly IRepository<Division> _divisionRepository;

        public EmployeesController(DenemeProje.Service.Services.EmployeeService employeeService, IRepository<Division> divisionRepository)
        {
            _employeeService = employeeService;
            _divisionRepository = divisionRepository;
        }

        public async Task<IActionResult> Index()
        {
            var employees = await _employeeService.GetAll()
                .Include(x => x.Division)
                .Include(x => x.Department)
                .Select(x => new DenemeProje.Entity.DTOs.Employees.EmployeeDto
                {
                    Id = x.Id,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    Email = x.Email,
                    DivisionName = x.Division != null ? x.Division.Name : "Atanmadı",
                    DepartmentName = x.Department != null ? x.Department.Name : "Atanmadı"
                }).ToListAsync();
            return View(employees);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var divisions = await _divisionRepository.GetAll().ToListAsync();
            ViewBag.Divisions = new SelectList(divisions, "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(DenemeProje.Entity.DTOs.Employees.EmployeeCreateDto dto)
        {
            if (ModelState.IsValid)
            {
                await _employeeService.AddEmployeeAsync(dto);
                return RedirectToAction(nameof(Index));
            }
            
            var divisions = await _divisionRepository.GetAll().ToListAsync();
            ViewBag.Divisions = new SelectList(divisions, "Id", "Name");
            return View(dto);
        }
    }
}
