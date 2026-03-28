using Domain.Contracts.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Domain.Entities
{
    public class User : BaseEntity
    {
#pragma warning disable CS8618
        public string Email { get; set; }
        public string HashPassword { get; set; }
        public Librarian? Librarian { get; set; }
        public Member? Member { get; set; }
        public Guid RoleId { get; set; }
#pragma warning restore CS8618
        public Role? Role { get; set; }
    }
}
