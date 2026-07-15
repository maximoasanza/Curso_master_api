using ApiPeliculas.Data;
using ApiPeliculas.Models;
using ApiPeliculas.Repository.IRepository;
using Microsoft.EntityFrameworkCore;

namespace ApiPeliculas.Repository
{
    public class PeliculaRepositorio : IPeliculaRepositorio
    {
        private readonly AplicationDbContext _db;

        public PeliculaRepositorio(AplicationDbContext db)
        {
            _db = db;
        }

        public bool ActualizarPelicula(Pelicula Pelicula)
        {
            Pelicula.FechaCreacion = DateTime.Now; 
            _db.Pelicula.Update(Pelicula);
            return Guardar();
        }


        IEnumerable<Pelicula> IPeliculaRepositorio.BuscarPelicula(string nombrePelicula)
        {
            // var peliculas =_db.Pelicula.Where(c=> c.Nombre.ToLower().Contains(nombrePelicula.Trim().ToLower()));
            IQueryable<Pelicula> query = _db.Pelicula;
            nombrePelicula = nombrePelicula.Trim();

            if (!string.IsNullOrEmpty(nombrePelicula))
            {
                query = query.Where(e => e.Nombre.Contains(nombrePelicula) || e.Descripcion.Contains(nombrePelicula));
                    }

            return query.ToList(); 
        }

        ICollection<Pelicula> IPeliculaRepositorio.GetPeliculasEnCategoria(int categoriaId)
        {
            var peliculas = _db.Pelicula.Include(c=>c.Categoria) .Where(c => c.categoriaId== categoriaId).ToList();
            return peliculas;

        }


        public bool BorrarPelicula(Pelicula pelicula)
        {
            _db.Pelicula.Remove(pelicula); 
            return Guardar();
        
        }

        public bool CrearPelicula(Pelicula pelicula)
        {
           pelicula.FechaCreacion= DateTime.Now;
           _db.Pelicula.Add(pelicula);
            return Guardar();
        }

        public bool ExistePelicula(string nombre)
        {
            return _db.Pelicula.Any(Pelicula => Pelicula.Nombre.ToLower().Trim() == nombre.ToLower().Trim());
        }

        public bool ExistePelicula(int id)
        {
            return _db.Pelicula.Any(Pelicula => Pelicula.Id == id); 
        }

        public Pelicula GetPelicula(int peliculaId)
        {
          return _db.Pelicula.FirstOrDefault(Pelicula => Pelicula.Id == peliculaId);
        }

        public ICollection<Pelicula> GetPeliculas()
        {
            List<int> ss = new List<int>();
            ss.Count
            return _db.Pelicula.Include(C=>C.Categoria).OrderByDescending(Pelicula => Pelicula.Nombre).FirstOrDefault()??0.
            .ToList();
        }


        public ICollection<Pelicula> GetPeliculas(int pageNumber, int pageSize)
        {
            return _db.Pelicula.Include(C => C.Categoria).OrderBy(Pelicula => Pelicula.Nombre).Skip((pageNumber-1)*pageSize).Take(pageSize).ToList();
        }

        public bool Guardar()
        {
           return _db.SaveChanges() >= 0 ? true : false;
        }

        public int GetTotalPeliculas()
        {
            return _db.Pelicula.Include(C => C.Categoria).Count();
        }
    }
}
