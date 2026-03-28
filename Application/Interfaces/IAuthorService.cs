using Application.DTOs;
using Domain.Contracts.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IAuthorService
    {
        public Task<bool> CreateAuthorAsync(CreateAuthorRequestModel request);
    }
}
