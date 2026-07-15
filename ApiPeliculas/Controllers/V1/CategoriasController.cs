using ApiPeliculas.Models;
using ApiPeliculas.Models.Dtos;
using ApiPeliculas.Repository;
using ApiPeliculas.Repository.IRepository;
using Asp.Versioning;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiPeliculas.Controllers.V1
{
    //[Authorize(Roles ="Admin")]
    //[ResponseCache(Duration =30)]
    [Route("api/v{version:apiVersion}/Categorias")]
    [ApiController]
    [ApiVersion("1.0")]
    //[ApiVersion("1.0", Deprecated =true)]// para indicar controladores antiguos obsoletos
   // [Obsolete("Esta version esta obsoleta")] marca como obselata las caracteristicas 


    // 
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaRepositorio _ctRepo;
        private readonly IMapper _mapper;


        //esto inicializa la conexiones entre los repositorios y el mapeo de los dto
        public CategoriasController(ICategoriaRepositorio crto, IMapper mapper)
        {
            _ctRepo = crto;
            _mapper = mapper;

        }

        [AllowAnonymous]
        [HttpGet]
        [ResponseCache(CacheProfileName = "PorDefecto20Segundos")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)] // aqui le digo que retornar 
        [ProducesResponseType(StatusCodes.Status200OK)]
        [MapToApiVersion("1.0")]
        //[EnableCors("PoliticaCors")]
        public IActionResult GetCategorias()
        {

            var listaCategorias = _ctRepo.GetCategorias();
            var listaCategoriaDto = new List<CategoriaDto>();
            foreach (var item in listaCategorias)
            {
                listaCategoriaDto.Add(_mapper.Map<CategoriaDto>(item));
            }

            return Ok(listaCategoriaDto);
        }

        [AllowAnonymous]
        [HttpGet("{categoriaId:int}", Name = "GetCategoria")]
        [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)] // La 
        [ProducesResponseType(StatusCodes.Status403Forbidden)] // aqui le digo que retornar 
        [ProducesResponseType(201, Type = typeof(CategoriaDto))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetCategoria(int categoriaId)
        {
            var itemCategoria = _ctRepo.GetCategoria(categoriaId);
            if (itemCategoria == null)
            {
                return NotFound();
            }
            var itemCategoriaDto = _mapper.Map<CategoriaDto>(itemCategoria);
            return Ok(itemCategoriaDto);
        }


        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status403Forbidden)] // aqui le digo que retornar 
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public IActionResult CrearCategoria([FromBody] CrearCategoriaDto CrearCategoriaDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(modelState: ModelState);

            }
            if (CrearCategoriaDto == null)
            {
                return BadRequest(modelState: ModelState);
            }
            if (_ctRepo.ExisteCategoria(CrearCategoriaDto.Nombre))
            {
                ModelState.AddModelError("", "La categoria ya existe");
                return StatusCode(404, ModelState);
            }

            var categoria = _mapper.Map<Categoria>(CrearCategoriaDto);
            if (!_ctRepo.CrearCategoria(categoria))
            {
                ModelState.AddModelError("", $"Algo Salio Mal no se guardo el registro {categoria.Nombre} ");
                return StatusCode(404, ModelState);

            }

            return CreatedAtRoute("GetCategoria", new { categoriaId = categoria.Id }, categoria);
        }



        [Authorize(Roles = "Admin")]
        [HttpPatch("{categoriaId:int}", Name = "ActualizaPatchCategoria")]
        [ProducesResponseType(StatusCodes.Status204NoContent)] // retorno luego de actualizacion
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public IActionResult ActualizaPatchCategoria(int categoriaId, [FromBody] CategoriaDto CategoriaDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(modelState: ModelState);

            }
            if (CategoriaDto == null && categoriaId == CategoriaDto.Id)
            {
                return BadRequest(modelState: ModelState);
            }
            if (!_ctRepo.ExisteCategoria(CategoriaDto.Id))
            {
                ModelState.AddModelError("", "La categoria no existe");
                return StatusCode(404, ModelState);
            }

            var categoria = _mapper.Map<Categoria>(CategoriaDto);
            if (!_ctRepo.ActualizarCategoria(categoria))
            {
                ModelState.AddModelError("", $"Algo Salio Mal no se guardo el registro {categoria.Nombre} ");
                return StatusCode(500, ModelState);

            }

            return NoContent();
        }



        [Authorize(Roles = "Admin")]
        [HttpPut("{categoriaId:int}", Name = "ActualizaPutCategoria")]
        [ProducesResponseType(StatusCodes.Status204NoContent)] // retorno luego de actualizacion
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]

        public IActionResult ActualizaPutCategoria(int categoriaId, [FromBody] CategoriaDto CategoriaDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(modelState: ModelState);

            }
            if (CategoriaDto == null && categoriaId == CategoriaDto.Id)
            {
                return BadRequest(modelState: ModelState);
            }
            if (!_ctRepo.ExisteCategoria(CategoriaDto.Id))
            {
                ModelState.AddModelError("", $"La categoria no existe id: {categoriaId}");
                return StatusCode(404, ModelState);
            }

            var categoria = _mapper.Map<Categoria>(CategoriaDto);
            if (!_ctRepo.ActualizarCategoria(categoria))
            {
                ModelState.AddModelError("", $"Algo Salio Mal no se guardo el registro {categoria.Nombre} ");
                return StatusCode(500, ModelState);

            }

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpDelete("{categoriaId:int}", Name = "BorrarCategoria")]
        [ProducesResponseType(StatusCodes.Status204NoContent)] // retorno luego de actualizacion
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]

        public IActionResult BorrarCategoria(int categoriaId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(modelState: ModelState);

            }

            if (!_ctRepo.ExisteCategoria(categoriaId))
            {

                return NotFound();
            }

            var categoria = _mapper.Map<Categoria>(_ctRepo.GetCategoria(categoriaId));


            if (!_ctRepo.BorrarCategoria(categoria))
            {
                ModelState.AddModelError("", $"Algo Salio Mal borrar registro {categoria.Nombre} ");
                return StatusCode(500, ModelState);

            }

            return NoContent();
        }


    }
}
