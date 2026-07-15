using Microsoft.Extensions.Primitives;

namespace ApiPeliculas.Models.Dtos
{
    public class UsuarioDatosDto
    {
        public string ID { get; set; }
        public string UserName { get; set;  }
        public string Nombre { get; set;     }
        public string Role { get; set; }
    }
}
