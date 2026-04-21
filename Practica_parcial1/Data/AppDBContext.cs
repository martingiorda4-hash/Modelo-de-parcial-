using Microsoft.EntityFrameworkCore;
using Practica_parcial1.Models;
namespace Practica_parcial1.Data
{
    public class AppDBContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=EjercicioPracticaParcial;Trusted_Connection=True;MultipleActiveResultSets=True");
        }
        public DbSet<Mascota> Mascotas { get; set; }
       public DbSet<Especie> Especies { get; set; }   
    }
}
