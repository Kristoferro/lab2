using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace lab2;

internal class AppDbContext : DbContext
{
    // Tabela z danymi VAT
    public DbSet<VatEntity> VatEntities { get; set; }

    public AppDbContext()
    {
      // Upewnienie ze baza istnieje
        Database.EnsureCreated();
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
       // Wskazanie pliku bazy danych SQLite 
        options.UseSqlite(@"Data Source=vatdata.db");
    }
}
