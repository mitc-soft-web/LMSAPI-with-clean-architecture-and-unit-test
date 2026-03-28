using Domain.Entities;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Domain.Contracts.Services
{
    public interface IIdentityService
    {
        public string GetPasswordHash(string password, string salt = null!);
        public bool VerifyPassword(string password, string storedHash);
        string GenerateToken(User user, Guid selectedOrgId);
        public IEnumerable<Claim> ValidateToken(string jwtToken);
        JwtSecurityToken GetClaims(string token);
        string GetClaimValue(string type);
        string GenerateSalt();
        Task<string> GetRoleAsync(User user);
        public Task<User> GetLoggedInUser();
    }
}
