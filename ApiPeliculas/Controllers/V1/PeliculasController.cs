using ApiPeliculas.Models.Dtos;
using ApiPeliculas.Models;
using ApiPeliculas.Repository.IRepository;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Asp.Versioning;

namespace ApiPeliculas.Controllers.V1
{
    [Route("api/v{version:apiVersion}/Peliculas")]
    [ApiController]
    [ApiVersion("1.0")]
    public class PeliculasController : ControllerBase
    {
        private readonly IPeliculaRepositorio _plRepo;
        private readonly IMapper _mapper;


        //esto inicializa la conexiones entre los repositorios y el mapeo de los dto
        public PeliculasController(IPeliculaRepositorio crto, IMapper mapper)
        {
            _plRepo = crto;
            _mapper = mapper;

        }
        [AllowAnonymous]
        [HttpGet]
        [ResponseCache(CacheProfileName = "PorDefecto20Segundos")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)] // aqui le digo que retornar 
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetPeliculas([FromQuery] int pageNumber, [FromQuery]  int pageSize)
        {
            try
            {
                var listaPeliculas = _plRepo.GetPeliculas(pageNumber, pageSize);
                var totalPeliculas = _plRepo.GetTotalPeliculas();

                if((listaPeliculas==null)&& (totalPeliculas==0))
                        {
                    return NotFound("No se encontraron peliculas");
                }


                var listaPeliculaDto = new List<PeliculaDto>();
                foreach (var item in listaPeliculas)
                {
                    listaPeliculaDto.Add(_mapper.Map<PeliculaDto>(item));
                }

                var response = new
                {
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalPages = Math.Ceiling(totalPeliculas / (double)pageSize),
                    TotalItems = totalPeliculas,
                    items = listaPeliculaDto
                };

                return Ok(response);
            }
            catch (Exception ee)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error al recupoerar datos de la aplición {ee.Message}");
            }
        }


        [AllowAnonymous]
        [ResponseCache(CacheProfileName = "PorDefecto20Segundos")]
        [HttpGet("{PeliculaId:int}", Name = "GetPelicula")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)] // aqui le digo que retornar 
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetPelicula(int PeliculaId)
        {
            var itemPelicula = _plRepo.GetPelicula(PeliculaId);
            if (itemPelicula == null)
            {
                return NotFound();
            }
            var itemPeliculaDto = _mapper.Map<PeliculaDto>(itemPelicula);
            return Ok(itemPeliculaDto);
        }



        //busqueda de pelicuolas 
        [AllowAnonymous]
        [HttpGet("GetPeliculasEnCategoria/{categoriaId:int}")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)] // aqui le digo que retornar 
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetPeliculasEnCategoria(int categoriaId)
        {
            try
            {
                var listaPeliculas = _plRepo.GetPeliculasEnCategoria(categoriaId);
                var listaPeliculaDto = new List<PeliculaDto>();
                if (listaPeliculas == null || listaPeliculas.Count == 0)
                {
                    return NotFound($"No se encontraron peliculas ID {categoriaId}");
                }

                var itemPelicula = listaPeliculas.Select(pelicula => _mapper.Map<PeliculaDto>(pelicula)).ToString();

                /*foreach (var pelicula in listaPeliculas)
                {
                    listaPeliculaDto.Add(_mapper.Map<PeliculaDto>(pelicula));
                }*/

                return Ok(itemPelicula);
            }
            catch (Exception E1)
            {

                return StatusCode(StatusCodes.Status500InternalServerError, $"Error al recupoerar datos de la aplición {E1.Message}");
            }
        }
        [AllowAnonymous]
        [HttpGet("Buscar")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)] // aqui le digo que retornar 
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult GetBuscarPeliculas(string consulta)
        {
            try
            {

                if (consulta == null)
                {
                    ModelState.AddModelError("", $"Se necesita un termino de busqueda");
                    return StatusCode(404, ModelState);
                }
                if (consulta.Trim().Length == 0)
                {
                    ModelState.AddModelError("", $"Se necesita un termino de busqueda");
                    return StatusCode(404, ModelState);
                }

                IEnumerable<Pelicula> listaPeliculas = _plRepo.BuscarPelicula(consulta);
                var listaPeliculaDto = new List<PeliculaDto>();
                if (listaPeliculas == null || listaPeliculas.ToList().Count == 0)
                {
                    return NotFound("No se encontraron resultados para el termino de busqueda");
                }
                foreach (var item in listaPeliculas)
                {
                    listaPeliculaDto.Add(_mapper.Map<PeliculaDto>(item));
                }

                return Ok(listaPeliculaDto);



            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Exisitio un problema en la busqueda");
            }







        }




        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status403Forbidden)] // aqui le digo que retornar 
        [ProducesResponseType(201, Type = typeof(PeliculaDto))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public IActionResult CrearPelicula([FromForm] CrearPeliculaDto CrearPeliculaDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(modelState: ModelState);

            }
            if (CrearPeliculaDto == null)
            {
                return BadRequest(modelState: ModelState);
            }
            if (_plRepo.ExistePelicula(CrearPeliculaDto.Nombre))
            {
                ModelState.AddModelError("", "La Pelicula ya existe");
                return StatusCode(404, ModelState);
            }

            var Pelicula = _mapper.Map<Pelicula>(CrearPeliculaDto);
            //if (!_plRepo.CrearPelicula(Pelicula))
            //{
            //    ModelState.AddModelError("", $"Algo Salio Mal no se guardo el registro {Pelicula.Nombre} ");
            //    return StatusCode(404, ModelState);

            //}

            if (CrearPeliculaDto.Imagen != null)
            {
                string nombreArchivo = Pelicula.Id
                    + Guid.NewGuid().ToString()
                    + Path.GetExtension(CrearPeliculaDto.Imagen.FileName);

                string rutaArchivo = Path.Combine("wwwroot", "ImagenesPeliculas", nombreArchivo);
                var ubicacionDirectorio = Path.Combine(Directory.GetCurrentDirectory(), rutaArchivo);

                FileInfo file = new FileInfo(ubicacionDirectorio);

                if (file.Exists)
                {
                    file.Delete();
                }

                using (var fileStream = new FileStream(ubicacionDirectorio, FileMode.Create))
                {
                    CrearPeliculaDto.Imagen.CopyTo(fileStream);
                }

                var baseUrl = $"{Request.Scheme}://{Request.Host}";
                Pelicula.RutaImagen = baseUrl + "/ImagenesPeliculas/" + nombreArchivo;
                Pelicula.RutaLocalImagen = rutaArchivo;

            }
            else
            {
                Pelicula.RutaImagen = "https:/´placehold.co/600x400";


            }

            _plRepo.CrearPelicula(Pelicula);
            return CreatedAtRoute("GetPelicula", new { PeliculaId = Pelicula.Id }, Pelicula);
        }



   
        [Authorize(Roles = "Admin")]
        [HttpPatch("{PeliculaId:int}", Name = "ActualizaPatchPelicula")]
        [ProducesResponseType(StatusCodes.Status204NoContent)] // retorno luego de actualizacion
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult ActualizaPatchPelicula(int PeliculaId, [FromForm] ActualizarPeliculaDto PeliculaDto)
        {


            
            if (!ModelState.IsValid)
            {
                return BadRequest(modelState: ModelState);

            }
            if (PeliculaDto == null || PeliculaId != PeliculaDto.Id)
            {
                return BadRequest(modelState: ModelState);
            }
            if (!_plRepo.ExistePelicula(PeliculaDto.Id))
            {
                ModelState.AddModelError("", "La Pelicula no existe");
                return StatusCode(404, ModelState);
            }

            var Pelicula = _mapper.Map<Pelicula>(PeliculaDto);

            if (PeliculaDto.Imagen != null)
            {
                string nombreArchivo = Pelicula.Id
                    + Guid.NewGuid().ToString()
                    + Path.GetExtension(PeliculaDto.Imagen.FileName);

                string rutaArchivo = Path.Combine("wwwroot", "ImagenesPeliculas", nombreArchivo);
                var ubicacionDirectorio = Path.Combine(Directory.GetCurrentDirectory(), rutaArchivo);

                FileInfo file = new FileInfo(ubicacionDirectorio);

                if (file.Exists)
                {
                    file.Delete();
                }

                using (var fileStream = new FileStream(ubicacionDirectorio, FileMode.Create))
                {
                    PeliculaDto.Imagen.CopyTo(fileStream);
                }

                var baseUrl = $"{Request.Scheme}://{Request.Host}";
                Pelicula.RutaImagen = baseUrl + "/ImagenesPeliculas/" + nombreArchivo;
                Pelicula.RutaLocalImagen = rutaArchivo;

            }
            else
            {
                Pelicula.RutaImagen = "https:/´placehold.co/600x400";


            }


            if (!_plRepo.ActualizarPelicula(Pelicula))
            {
                ModelState.AddModelError("", $"Algo Salio Mal no se guardo el registro {Pelicula.Nombre} ");
                return StatusCode(500, ModelState);

            }

            return NoContent();
        }
        


        [Authorize(Roles = "Admin")]
        [HttpPut("{PeliculaId:int}", Name = "ActualizaPutPelicula")]
        [ProducesResponseType(StatusCodes.Status204NoContent)] // retorno luego de actualizacion
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]

        public IActionResult ActualizaPutPelicula(int PeliculaId, [FromBody] PeliculaDto PeliculaDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(modelState: ModelState);

            }
            if (PeliculaDto == null && PeliculaId == PeliculaDto.Id)
            {
                return BadRequest(modelState: ModelState);
            }
            if (!_plRepo.ExistePelicula(PeliculaDto.Id))
            {
                ModelState.AddModelError("", $"La Pelicula no existe id: {PeliculaId}");
                return StatusCode(404, ModelState);
            }

            var Pelicula = _mapper.Map<Pelicula>(PeliculaDto);
            if (!_plRepo.ActualizarPelicula(Pelicula))
            {
                ModelState.AddModelError("", $"Algo Salio Mal no se guardo el registro {Pelicula.Nombre} ");
                return StatusCode(500, ModelState);

            }

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{PeliculaId:int}", Name = "BorrarPelicula")]
        [ProducesResponseType(StatusCodes.Status204NoContent)] // retorno luego de actualizacion
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]

        public IActionResult BorrarPelicula(int PeliculaId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(modelState: ModelState);

            }

            if (!_plRepo.ExistePelicula(PeliculaId))
            {

                return NotFound();
            }

            var Pelicula = _mapper.Map<Pelicula>(_plRepo.GetPelicula(PeliculaId));


            if (!_plRepo.BorrarPelicula(Pelicula))
            {
                ModelState.AddModelError("", $"Algo Salio Mal borrar registro {Pelicula.Nombre} ");
                return StatusCode(500, ModelState);

            }

            return NoContent();
        }



    }
}
