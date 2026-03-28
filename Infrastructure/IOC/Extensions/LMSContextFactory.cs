using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.IOC.Extensions
{
    internal class LMSContextFactory : IDesignTimeDbContextFactory<LMSContext>
    {
        public LMSContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<LMSContext>();

            optionsBuilder.UseSqlServer("data source=(localdb)\\mssqllocaldb;initial catalog=LMS_Db;integrated security=true;encrypt=false;trustservercertificate=true");
           

            return new LMSContext(optionsBuilder.Options);
        }
    }
}
