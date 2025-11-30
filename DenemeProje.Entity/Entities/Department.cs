using DenemeProje.Core.Entities;

namespace DenemeProje.Entity.Entities
{
    public class Department : EntityBase
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public ICollection<Employee> Employees { get; set; }
        public ICollection<Division> Divisions { get; set; }

}
}
