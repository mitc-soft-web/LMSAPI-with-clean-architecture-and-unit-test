using Domain.Contracts.Enums;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Application.DTOs
{
    public record CreateAuthorRequestModel(
        string FullName,
        string PhoneNumber,
        string Email,
        Gender Gender,
        string Country
        );


}
