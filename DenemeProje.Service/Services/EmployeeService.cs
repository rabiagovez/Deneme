using DenemeProje.Data.Repositories.Abstractions;
using DenemeProje.Data.UnitOfWorks;
using DenemeProje.Entity.DTOs.Employees;
using DenemeProje.Entity.Entities;

namespace DenemeProje.Service.Services
{
    public class EmployeeService
    {
        private readonly IRepository<Employee> _repository;
        private readonly IRepository<Division> _divisionRepository;
        private readonly IUnitOfWork _unitOfWork;

        public EmployeeService(IRepository<Employee> repository, IRepository<Division> divisionRepository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _divisionRepository = divisionRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task AddEmployeeAsync(EmployeeCreateDto dto)
        {
            var division = await _divisionRepository.GetByIdAsync(dto.DivisionId);

            // Basit bir mapleme (AutoMapper yerine)
            var newEmployee = new Employee
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                DivisionId = dto.DivisionId,
                DepartmentId = division.DepartmentId
            };

            await _repository.AddAsync(newEmployee);
            await _unitOfWork.CommitAsync();
        }

        public IQueryable<Employee> GetAll()
        {
            return _repository.GetAll();
        }
    }
}
