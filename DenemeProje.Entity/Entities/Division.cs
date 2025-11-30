using DenemeProje.Core.Entities;

namespace DenemeProje.Entity.Entities
{
    public class Division : EntityBase
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int DepartmentId { get; set; }
        public Department Department { get; set; }
        public ICollection<Employee> Employees { get; set; }
        public Division() { }
    }
}
