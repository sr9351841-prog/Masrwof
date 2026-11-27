using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Masrwof.Data
{
    public  class AppDbContextFactory:IDesignTimeDbContextFactory<AppDbContext>

    { public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder= new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseSqlite("Data Source=masrwof.db");
            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
