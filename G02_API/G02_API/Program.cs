using Scalar.AspNetCore;
using G02_API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// Servicios existentes
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddScoped<CorreoService>();
builder.Services.AddScoped<TokenRecuperacionService>();
builder.Services.AddScoped<JwtService>();

// Configuración JWT 
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException(
        "No se configuró la clave JWT.");

var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException(
        "No se configuró el emisor JWT.");

var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException(
        "No se configuró la audiencia JWT.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)),

            ClockSkew = TimeSpan.Zero
        };

        // Verificar que el usuario continúe activo
        // después de validar correctamente el JWT.
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var identificador = context.Principal?
                    .FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (!int.TryParse(identificador, out int idUsuario)
                    || idUsuario <= 0)
                {
                    context.Fail("Usuario no válido.");
                    return;
                }

                var configuration = context.HttpContext
                    .RequestServices
                    .GetRequiredService<IConfiguration>();

                var connectionString = configuration
                    .GetValue<string>("Variables:ConnectionString");

                using var conexion = new SqlConnection(connectionString);

                var parametros = new DynamicParameters();
                parametros.Add("@IdUsuario", idUsuario);

                bool activo = await conexion.QuerySingleAsync<bool>(
                    "dbo.sp_VerificarUsuarioActivo",
                    parametros,
                    commandType: CommandType.StoredProcedure
                );

                if (!activo)
                {
                    context.Fail("La cuenta se encuentra inactiva.");
                }
            }
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Configuración del entorno
if (app.Environment.IsDevelopment())
{
    InicializadorAdministrador.Inicializar(app.Configuration);

    app.MapOpenApi();
    app.MapScalarApiReference();
}
app.UseExceptionHandler("/api/Error/CapturarError");
app.UseHttpsRedirection();

// Autenticación y autorización
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
