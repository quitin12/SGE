using SGE.Aplicacion;
using SGE.Infraestructura;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using SGE.WebApi;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfraestructura(builder.Configuration);
builder.Services.AddOpenApi();

builder.Services.AddProblemDetails();

builder.Services.AddExceptionHandler<ManejadorDeExcepcionesGlobales>();
builder.Services.AddScoped<ITokenProvider, JwtTokenProvider>();

builder.Services.AddAplicacion();


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(opciones =>
{
    opciones.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };
});

builder.Services.AddAuthorization();

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<SgeContext>();
    RepositorySqlite.Inicializar(context);
}

app.UseExceptionHandler().UseAuthentication().UseAuthorization();
app.MapGet("/", () => "¡La API SGE está funcionando correctamente!");
app.MapExpedientesEndpoints();
app.MapTramitesEndpoints();
app.MapUsuarioEndpoints();
app.MapAdminEndpoints();
app.Run();