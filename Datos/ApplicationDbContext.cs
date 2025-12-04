using CRUDNet8MVC.Models;
using Microsoft.EntityFrameworkCore;

namespace CRUDNet8MVC.Datos
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) :base(options)
        {
            
        }

        //Agregar los modelos aqui abajo (Cada modelo corresponde a una tabla en la Base de Datos)

        public DbSet<Contacto> Contacto { get; set; }

    }
}
