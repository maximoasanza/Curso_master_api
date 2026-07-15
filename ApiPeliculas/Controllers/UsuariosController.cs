using ApiPeliculas.Models;
using ApiPeliculas.Models.Dtos;
using ApiPeliculas.Repository.IRepository;
using Asp.Versioning;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiPeliculas.Controllers
{
    [Route("api/v{version:apiVersion}/usuarios")]
    [ApiController]
    [ApiVersionNeutral]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioRepositorio _usrRepo;
        protected RespuestasApi _RespuestasApi;
        private readonly IMapper _mapper;


        //esto inicializa la conexiones entre los repositorios y el mapeo de los dto
        public UsuariosController(IUsuarioRepositorio usrRepo, IMapper mapper)
        {
            _usrRepo = usrRepo;
            _mapper = mapper;
            _RespuestasApi = new RespuestasApi();

        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status403Forbidden)] // aqui le digo que retornar 
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetUsuarios()
        {
            var listaUsuarios = _usrRepo.GetUsuarios();
            var listaUsuarioDto = new List<UsuarioDto>();
            foreach (var item in listaUsuarios)
            {
                listaUsuarioDto.Add(_mapper.Map<UsuarioDto>(item));
            }

            return Ok(listaUsuarioDto);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("{usuarioId}", Name = "GetUsuario")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)] // aqui le digo que retornar 
        [ProducesResponseType(201, Type = typeof(UsuarioDto))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetUsuario(string usuarioId)
        {
            var itemUsuario = _usrRepo.GetUsuario(usuarioId);
            if (itemUsuario == null)
            {
                return NotFound();
            }
            var itemUsuarioDto = _mapper.Map<UsuarioDto>(itemUsuario);
            return Ok(itemUsuarioDto);
        }


        [AllowAnonymous]
        [HttpPost("registro")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)] // aqui le digo que retornar 
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Registro([FromBody] UsuarioRegistroDto CrearUsuarioDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(modelState: ModelState);

            }
            if (CrearUsuarioDto == null)
            {
                _RespuestasApi.StatusCode = System.Net.HttpStatusCode.BadRequest;
                _RespuestasApi.IsSuccess = false;
                _RespuestasApi.ErrorMessages.Add("Contenido no valido");
                return BadRequest(_RespuestasApi);
            }
            if (_usrRepo.isUniqueUser(CrearUsuarioDto.NombreUsuario))
            {
                _RespuestasApi.StatusCode = System.Net.HttpStatusCode.BadRequest;
                _RespuestasApi.IsSuccess = false;
                _RespuestasApi.ErrorMessages.Add("El nombre de usuario ya existe");
                return BadRequest(_RespuestasApi);
            }



            //  var Usuario = _mapper.Map<Usuario>(CrearUsuarioDto);
            UsuarioDatosDto usuario = await _usrRepo.Registro(CrearUsuarioDto);

            if (usuario == null)
            {
                _RespuestasApi.StatusCode = System.Net.HttpStatusCode.BadRequest;
                _RespuestasApi.IsSuccess = false;
                _RespuestasApi.ErrorMessages.Add("Error en el registro");
                return BadRequest(_RespuestasApi);

            }
            _RespuestasApi.StatusCode = System.Net.HttpStatusCode.OK;
            _RespuestasApi.IsSuccess = true;
            return Ok(_RespuestasApi);
        }



        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status403Forbidden)] // aqui le digo que retornar 
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Registro([FromBody] UsuarioLoginDto usuarioLoginDto)
        {

            UsuarioLoginRespuestaDto respuestaLogin = await _usrRepo.Login(usuarioLoginDto);

            if (respuestaLogin.Usuario == null || string.IsNullOrEmpty(respuestaLogin.Token))
            {
                _RespuestasApi.StatusCode = System.Net.HttpStatusCode.BadRequest;
                _RespuestasApi.IsSuccess = false;
                _RespuestasApi.ErrorMessages.Add("El nombre de usuario o password son incorrectos");
                return BadRequest(_RespuestasApi);
            }


            _RespuestasApi.StatusCode = System.Net.HttpStatusCode.OK;
            _RespuestasApi.IsSuccess = true;
            _RespuestasApi.Result = respuestaLogin;
            return Ok(_RespuestasApi);
        }


    }
}
