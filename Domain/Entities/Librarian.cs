using Domain.Contracts.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Librarian : BaseUser
    {
        public required Guid UserId { get; set; }
        public User? User { get; set; }
    }
}
