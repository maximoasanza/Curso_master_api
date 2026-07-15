using ApiPeliculas.Models;

namespace ApiPeliculas.Repository.IRepository
{
    public interface IPeliculaRepositorio
    {
        // ICollection<Pelicula> GetPeliculas(); 

        ICollection<Pelicula> GetPeliculas(int pageNumber, int pageSize);
        int GetTotalPeliculas();
        ICollection<Pelicula> GetPeliculasEnCategoria(int categoriaId);
        IEnumerable<Pelicula> BuscarPelicula(string nombrePelicula);
        Pelicula GetPelicula(int peliculaId);
         bool ExistePelicula(string nombre);
         bool ExistePelicula(int id);
         bool CrearPelicula(Pelicula pelicula);
         bool ActualizarPelicula(Pelicula pelicula);
         bool BorrarPelicula(Pelicula pelicula);


         bool Guardar();

    }
}
