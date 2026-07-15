using ApiPeliculas.Models;

namespace ApiPeliculas.Repository.IRepository
{
    public interface ICategoriaRepositorio
    {
        ICollection<Categoria> GetCategorias();
        Categoria GetCategoria(int CategoriaId);
         bool ExisteCategoria(string nombre);
         bool ExisteCategoria(int id);
         bool CrearCategoria(Categoria categoria);
         bool ActualizarCategoria(Categoria categoria);
         bool BorrarCategoria(Categoria categoria);
         bool Guardar();

    }
}
