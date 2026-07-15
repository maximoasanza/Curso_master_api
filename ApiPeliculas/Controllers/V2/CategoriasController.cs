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

namespace ApiPeliculas.Controllers.V2
{
    //[Authorize(Roles ="Admin")]
    //[ResponseCache(Duration =30)]
    [Route("api/v{version:apiVersion}/Categorias")]
    [ApiController]

    [ApiVersion("2.0")]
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



    }
}
