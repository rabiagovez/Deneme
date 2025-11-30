using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DenemeProje.Core.Entities
{
    public abstract class EntityBase:IEntityBase
    {
        public virtual int Id { get; set; }
        public virtual bool IsDeleted { get; set; } = false;
    }
}
