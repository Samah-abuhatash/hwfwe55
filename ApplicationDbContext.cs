using ConsoleApp2.models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.Data
{
    internal class ApplicationDbContext : DbContext
    {
        public DbSet<Product> proudcts { get; set; }
        public DbSet<Catgorey> Catgorescs { get; set; }
       
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server=.; Database=projectfDBs;TrustServerCertificate=True;Trusted_connection=True;");

        }
    }
}
