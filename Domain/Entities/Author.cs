using Domain.Contracts.Entities;
using Domain.Contracts.Enums;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Domain.Entities
{
    public class Author : BaseEntity
    {
#pragma warning disable CS8618 
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public Gender Gender { get; set; }
        public string Country { get; set; }
#pragma warning restore CS8618

        public ICollection<Book> Books = new List<Book>();
    }
}
