using Domain.Interfaces.Repositories;
using Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class AuthorRepository(LMSContext context) : BaseRepository(context), IAuthorRepository
    {
    }
}
