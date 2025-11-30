using DenemeProje.Core.Entities;
using DenemeProje.Entity.Entities;

namespace DenemeProje.Entity.Entities
{
    public class Employee : EntityBase
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public int DivisionId { get; set; }
        public Division Division { get; set; }
        public int DepartmentId { get; set; }
        public Department Department { get; set; }
        public Employee() { }
    }
}