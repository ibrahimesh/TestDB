using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace TestDB
{
    public  class DBcontexDemo : DbContext
    {
        
        
            public DbSet<Product> Products { get; set; }
            public DbSet<Category> Categories { get; set; }
            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=TestDB;Trusted_Connection=True;");
            }
        


    }
}
