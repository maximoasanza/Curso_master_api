using ApiPeliculas.Data;
using ApiPeliculas.PeliculasMapper;
using ApiPeliculas.Repository;
using ApiPeliculas.Repository.IRepository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using XAct;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Mvc;
using Asp.Versioning;
using Microsoft.AspNetCore.Identity;
using ApiPeliculas.Models;


var builder = WebApplication.CreateBuilder(args);
var key = builder.Configuration.GetValue<string>("ApiSettings:Secreta");
var apiVersioningBuilder = builder.Services.AddApiVersioning(options => 
                            {

                            options.AssumeDefaultVersionWhenUnspecified = true;
                            options.DefaultApiVersion = new Asp.Versioning.ApiVersion(1, 0);
                            options.ReportApiVersions = true;
                          //  options.ApiVersionReader = ApiVersionReader.Combine( new QueryStringApiVersionReader ("api-version"));
                            }
                        );

apiVersioningBuilder.AddApiExplorer(options => {
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;

});

// Add services to the container.
builder.Services.AddDbContext<AplicationDbContext>(opcines => opcines.UseSqlServer(builder.Configuration.GetConnectionString("ConexionSql")));

//agregamos los repositorios
builder.Services.AddScoped<ICategoriaRepositorio, CategoriaRepositorio>();

builder.Services.AddScoped<IPeliculaRepositorio, PeliculaRepositorio>();
builder.Services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
 

builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<PeliculasMapper>();
});

//soporte para cache.
builder.Services.AddResponseCaching();

// soporte de autorizaciones en la documentacion 


//agregamos soporte para identity .net 
 // builder.Services.AddIdentity<AppUsuario, IdentityRole>().AddEntityFrameworkStores<AplicationDbContext>();

builder.Services.AddIdentity<AppUsuario, IdentityRole>()
    .AddEntityFrameworkStores<AplicationDbContext>()
    .AddDefaultTokenProviders();

//aqui configuramos autenticacion 

builder.Services.AddAuthentication(
    x =>
    {
        x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    }
    ).AddJwtBearer(x => {

        // esto se configura si no requerimos que los metadatos sean pasados po https esto es comun para desarrollo
        //para produccion se debe poner true,
        x.RequireHttpsMetadata = false;
        x.SaveToken = true;
        x.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(key)),
            ValidateIssuer = false,
            ValidateAudience = false,
        };
    });


builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1",
        new OpenApiInfo
        {
            Title = "Peliculas Api V1",
            Version = "v1", 
            Description = "Api de peliculas",
            Contact = new OpenApiContact {
                Name = "Maximo Asanza",
             Url = new Uri("http://Maximo.Asanza.Q.ec")
            },
            License = new OpenApiLicense
            {
                Name ="Licencia Personal",
            //    Url= new Uri("http://Maximo.Asanza.Q.ec"),
            }
        });

    options.SwaggerDoc("v2",
      new OpenApiInfo
      {
          Title = "Peliculas Api V2",
          Version = "v2",
          Description = "Api de peliculas",
          Contact = new OpenApiContact
          {
              Name = "Maximo Asanza",
              Url = new Uri("http://Maximo.Asanza.Q.ec")
          },
          License = new OpenApiLicense
          {
              Name = "Licencia Personal",
              //    Url= new Uri("http://Maximo.Asanza.Q.ec"),
          }
      });


    options.AddSecurityDefinition("Bearer",
        new OpenApiSecurityScheme
        {
            Description =
                "JWT Authorization Header usando Bearer.\r\n\r\n" +
                "Ejemplo: \"eyJhbGciOiJIUzI1NiIs...\"",

            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT"
        });




    options.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
  
});
// AGREGAMOS SOPORTE PARA CORS
//SE PUEDE HABILITAR VARIOS DOMINIOS 
// CUALQUIER DOMINIO (TENER EN CUENTA PROBLEMAS DE SEGURIDAD)
// USAMOS DE EJEMPLO "HTTP://localhost:3223", se debe cambiar por el correcto
// se usa (*) para todos los dominios 





builder.Services.AddCors(p => p.AddPolicy("PoliticaCors", build =>
{
    build.WithOrigins("http://localhost:3223").AllowAnyMethod().AllowAnyHeader();


}));

//builder.Services.AddControllers() normalmente.
builder.Services.AddControllers(option =>
                        option.CacheProfiles.Add("PorDefecto20Segundos", new CacheProfile() { Duration = 20}
                        ));
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(opciones =>
    {

        opciones.SwaggerEndpoint("/swagger/v1/swagger.json", "ApiPeliculasV1");
        opciones.SwaggerEndpoint("/swagger/v2/swagger.json", "ApiPeliculasV2");
    });



}


//soporte para archivos estaticos como imagenes
app.UseStaticFiles();

app.UseHttpsRedirection();
app.UseCors("PoliticaCors");
//soporte para autenticacion
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
