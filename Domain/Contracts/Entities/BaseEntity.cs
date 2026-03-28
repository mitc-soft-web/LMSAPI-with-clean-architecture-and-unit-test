using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Contracts.Entities
{
    public class BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime DateCreated { get; set; }
        public DateTime DateModified { get; set; }
    }
}
