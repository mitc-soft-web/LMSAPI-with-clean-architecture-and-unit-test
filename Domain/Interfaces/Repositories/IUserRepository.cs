using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces.Repositories
{
    public interface IUserRepository : IBaseRepository
    {
        public Task<User> GetUserByEmail(string email);
        public Task<User> GetUserRole(Guid userId);
    }
}
