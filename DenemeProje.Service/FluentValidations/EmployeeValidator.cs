using DenemeProje.Entity.DTOs.Employees;
using DenemeProje.Entity.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DenemeProje.Service.FluentValidations
{
    public class EmployeeValidator : AbstractValidator<Employee>
    {
        public EmployeeValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().WithMessage("İsim boş geçilemez.");
            RuleFor(x => x.LastName).NotEmpty().WithMessage("Soyisim boş geçilemez.");
            RuleFor(x => x.Email).EmailAddress().WithMessage("Geçerli bir e-posta giriniz.");
            RuleFor(x => x.DivisionId).GreaterThan(0).WithMessage("Bir bölüm seçmelisiniz.");
        }
    }
}
