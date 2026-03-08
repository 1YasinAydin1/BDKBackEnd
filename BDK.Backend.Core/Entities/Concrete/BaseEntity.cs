using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDK.Backend.Core.Entities
{
    public class BaseEntity : IEntity
    {
        public BaseEntity()
        {
            this.IsActive = true;
        }

        public Guid Id { get; set; }
        public DateTime AddDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public bool IsActive { get; set; }
        public Guid AddUserId { get; set; }
        public Guid? UpdateUserId { get; set; }
        public Guid? DeleteUserId { get; set; }
        public DateTime? DeleteDate { get; set; }
        public bool IsDeleted { get; set; }
    }
}
