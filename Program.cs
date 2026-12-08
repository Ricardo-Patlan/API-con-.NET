using System.Text;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ProyectoFinal.DTOs;
using ProyectoFinal.Models;
using ProyectoFinal.Repository;
using ProyectoFinal.Services;
using ProyectoFinal.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<BibliotecaContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("BibliotecaConnection")));

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

builder.Services.AddKeyedScoped<ICommonService<CategoriaDto, CategoriaInsertDto, CategoriaUpdateDto>, CategoriaService>("categoria");
builder.Services.AddKeyedScoped<ICommonService<AutorDto, AutorInsertDto, AutorUpdateDto>, AutorService>("autor");
builder.Services.AddKeyedScoped<ICommonService<LibroDto, LibroInsertDto, LibroUpdateDto>, LibroService>("libro");
builder.Services.AddKeyedScoped<ICommonService<SocioDto, SocioInsertDto, SocioUpdateDto>, SocioService>("socio");
builder.Services.AddKeyedScoped<ICommonService<PrestamoDto, PrestamoInsertDto, PrestamoUpdateDto>, PrestamoService>("prestamo");

builder.Services.AddScoped<IValidator<CategoriaInsertDto>, CategoriaInsertValidator>();
builder.Services.AddScoped<IValidator<CategoriaUpdateDto>, CategoriaUpdateValidator>();
builder.Services.AddScoped<IValidator<AutorInsertDto>, AutorInsertValidator>();
builder.Services.AddScoped<IValidator<AutorUpdateDto>, AutorUpdateValidator>();
builder.Services.AddScoped<IValidator<LibroInsertDto>, LibroInsertValidator>();
builder.Services.AddScoped<IValidator<LibroUpdateDto>, LibroUpdateValidator>();
builder.Services.AddScoped<IValidator<SocioInsertDto>, SocioInsertValidator>();
builder.Services.AddScoped<IValidator<SocioUpdateDto>, SocioUpdateValidator>();
builder.Services.AddScoped<IValidator<PrestamoInsertDto>, PrestamoInsertValidator>();
builder.Services.AddScoped<IValidator<PrestamoUpdateDto>, PrestamoUpdateValidator>();
builder.Services.AddTransient<IValidator<LoginDto>, LoginValidator>();

builder.Services.AddSingleton<ITokenService, TokenService>();

builder.Services.AddHttpClient<IOpenLibraryService, OpenLibraryService>(client =>
    client.BaseAddress = new Uri(builder.Configuration["OpenLibrary:BaseUrl"]!));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });
builder.Services.AddAuthorization();

var origenes = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
    options.AddPolicy("FrontendPermitido", policy =>
        policy.WithOrigins(origenes)
              .AllowAnyHeader()
              .AllowAnyMethod()));

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("FrontendPermitido");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
