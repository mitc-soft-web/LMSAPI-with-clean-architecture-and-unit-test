using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Contracts.Entities
{
    public class BaseUser : BaseEntity
    {
        public required string FullName { get; set; }
    }
}
