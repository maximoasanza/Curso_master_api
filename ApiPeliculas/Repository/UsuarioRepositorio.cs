using ApiPeliculas.Data;
using ApiPeliculas.Models;
using ApiPeliculas.Models.Dtos;
using ApiPeliculas.Repository.IRepository;
using AutoMapper;
using Azure.Core;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using XSystem.Security.Cryptography;

namespace ApiPeliculas.Repository
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly AplicationDbContext _db;
        private string claveSecreta;
        private readonly UserManager<AppUsuario> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IMapper _mapper;
     

        public UsuarioRepositorio(AplicationDbContext db, IConfiguration config, UserManager<AppUsuario> userManager, RoleManager<IdentityRole> roleManager, IMapper mapper)
        {
            _db = db;
            claveSecreta = config.GetValue<string>("ApiSettings:Secreta");
            _userManager = userManager;
            _roleManager = roleManager;
            _mapper = mapper;
        }
                
        public AppUsuario GetUsuario(string UsuarioId)
        {
            return _db.AppUsuario.FirstOrDefault(c => c.Id == UsuarioId);
        }

        public ICollection<AppUsuario> GetUsuarios()
        {
           return _db.AppUsuario.OrderBy(c=>c.UserName).ToList();
        }

        public bool isUniqueUser(string nombre)
        {
           var registros = _db.AppUsuario.Where(c=>c.UserName== nombre).ToList();
            return registros.Any();
        }

        public async Task<UsuarioLoginRespuestaDto> Login(UsuarioLoginDto usuarioLoginDto)
        {
            //var passwordEncriptado = obtenerMd5(usuarioLoginDto.Password);

            var nombreUsuario = usuarioLoginDto.NombreUsuario.ToLower();

            var usuario = await _db.AppUsuario
                .FirstOrDefaultAsync(u =>
                    u.UserName.ToLower() == nombreUsuario );

            bool isValid = await _userManager.CheckPasswordAsync(usuario, usuarioLoginDto.Password );

            if (usuario == null  || isValid== false)
            {
                return new UsuarioLoginRespuestaDto
                {
                    Token = "",
                    Usuario = null,

                };
            }

            var manejadorToken = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(claveSecreta);
            var roles = await _userManager.GetRolesAsync(usuario);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                new Claim(ClaimTypes.Name, usuario.UserName),
                new Claim(ClaimTypes.Role, roles.FirstOrDefault())
        }),
                Expires = DateTime.UtcNow.AddDays(2),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = manejadorToken.CreateToken(tokenDescriptor);

            return new UsuarioLoginRespuestaDto
            {
                Token = manejadorToken.WriteToken(token),
                Usuario = _mapper.Map<UsuarioDatosDto>(usuario),
                Role = roles.FirstOrDefault()
            };
        }

        public async Task<UsuarioDatosDto> Registro(UsuarioRegistroDto usuarioRegistroDto)
        {
           // var passwordEncritado = obtenerMd5(usuarioRegistroDto.Password);
            
            

            
            AppUsuario usuario = new AppUsuario()
            {

                UserName = usuarioRegistroDto.NombreUsuario,
                Email = usuarioRegistroDto.NombreUsuario,
                NormalizedEmail= usuarioRegistroDto.NombreUsuario.ToUpper(), 
                Nombre = usuarioRegistroDto.Nombre,
                
            };
            var result = await _userManager.CreateAsync(usuario, usuarioRegistroDto.Password);
          //  _db.Usuario.Add(usuario);
            if(result.Succeeded)
            {
                if(!_roleManager.RoleExistsAsync("Admin").GetAwaiter().GetResult())
                {
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));
                    await _roleManager.CreateAsync(new IdentityRole("Registrado"));
                }
                await _userManager.AddToRoleAsync(usuario, "Admin");
              
                var usuarioRetornado = _db.AppUsuario.FirstOrDefault(u => u.UserName == usuarioRegistroDto.NombreUsuario);
                


                return _mapper.Map<UsuarioDatosDto>(usuarioRetornado);

            }
            //await _db.SaveChangesAsync();
            //usuario.Password = passwordEncritado;
            //return usuario;

            return new UsuarioDatosDto();

            }

        //private string obtenerMd5(string password)
        //{
        //    MD5CryptoServiceProvider x = new MD5CryptoServiceProvider();
        //    byte[] data = System.Text.Encoding.UTF8.GetBytes(password);
        //    data = x.ComputeHash(data);
        //    string resp = ""; 
        //    for(int i =0; i< data.Length; i++)
        //    {
        //        resp += data[i].ToString("x2").ToLower();
        //    }
        //    return resp; 
        //}
    
    }
}
