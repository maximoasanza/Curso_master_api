using Microsoft.EntityFrameworkCore;
using ApiPeliculas.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace ApiPeliculas.Data
{
    public class AplicationDbContext : IdentityDbContext // el contexto cambia cuando utilizamos identity 
    {


        //asi creo el contexto para conectarse, heredando de base(opcion) nunca olvidar extender
        public AplicationDbContext(DbContextOptions<AplicationDbContext> options):base(options)
        {
            
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }
        //en estya seccion ponemos los modelos. 
        public  DbSet<Categoria> Categoria { get; set; }
        public DbSet<Pelicula> Pelicula { get; set; }
        public DbSet<Usuario> Usuario{ get; set; }
        public DbSet<AppUsuario> AppUsuario { get; set; }


    }
}
