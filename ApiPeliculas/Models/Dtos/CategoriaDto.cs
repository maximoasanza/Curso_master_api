using System.ComponentModel.DataAnnotations;

namespace ApiPeliculas.Models.Dtos
{

    
    public class CategoriaDto
    {

        
        public int Id { get; set; }
        [Required (ErrorMessage = "El Nombre es Obligatorio")]
        [MaxLength(100, ErrorMessage ="El número máximo de caracteres es de 100!")]
        public string Nombre { get; set; }
        [Required]
        [Display(Name = "Fecha de creación")]
        public DateTime FechaCreacion { get; set; }



    }
}
