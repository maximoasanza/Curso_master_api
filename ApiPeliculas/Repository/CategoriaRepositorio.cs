using ApiPeliculas.Data;
using ApiPeliculas.Models;
using ApiPeliculas.Repository.IRepository;

namespace ApiPeliculas.Repository
{
    public class CategoriaRepositorio : ICategoriaRepositorio
    {
        private readonly AplicationDbContext _db;

        public CategoriaRepositorio(AplicationDbContext db)
        {
            _db = db;
        }

        public bool ActualizarCategoria(Categoria categoria)
        {
            categoria.FechaCreacion = DateTime.Now; 
            _db.Categoria.Update(categoria);
            return Guardar();
        }

        public bool BorrarCategoria(Categoria categoria)
        {
            _db.Categoria.Remove(categoria); 
            return Guardar();
        
        }

        public bool CrearCategoria(Categoria categoria)
        {
           categoria.FechaCreacion= DateTime.Now;
           _db.Categoria.Add(categoria);
            return Guardar();
        }

        public bool ExisteCategoria(string nombre)
        {
            return _db.Categoria.Any(Categoria => Categoria.Nombre.ToLower().Trim() == nombre.ToLower().Trim());
        }

        public bool ExisteCategoria(int id)
        {
            return _db.Categoria.Any(Categoria => Categoria.Id == id); 
        }

        public Categoria GetCategoria(int CategoriaId)
        {
          return _db.Categoria.FirstOrDefault(Categoria => Categoria.Id == CategoriaId);
        }

        public ICollection<Categoria> GetCategorias()
        {
            return _db.Categoria.OrderBy(Categoria => Categoria.Nombre).ToList();
        }

        public bool Guardar()
        {
           return _db.SaveChanges() >= 0 ? true : false;
        }
    }
}
