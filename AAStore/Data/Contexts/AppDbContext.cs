using AAStore.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AAStore.Data.Contexts;

public class AppDbContext:DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)  //Databes-le connect üçün istifadə olunur
    {
        optionsBuilder.UseSqlServer(@"Data Source=AYSEL_PC\SQLEXPRESS;
              Initial Catalog=AASecurityDb;
              Integrated Security=True;
              Persist Security Info=False;
              Pooling=False;
              MultipleActiveResultSets=False;
              Encrypt=True;
              TrustServerCertificate=True;
              Application Name=""SQL Server Management Studio"";
              Command Timeout=0");
    }

    public DbSet<Product> Products { get; set; } = null!;
}
