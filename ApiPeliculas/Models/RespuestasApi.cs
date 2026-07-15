using System.Net;

namespace ApiPeliculas.Models
{
    public class RespuestasApi
    {
        public HttpStatusCode StatusCode { get; set; }
        public bool IsSuccess { get; set; } = true;
        public bool IsError { get; set; } = false;
        public List<string> ErrorMessages { get; set; }
        public object Result { get; set;  }
   


        public RespuestasApi() { 
        
         ErrorMessages = new List<string>();

        }


       

    }
}
