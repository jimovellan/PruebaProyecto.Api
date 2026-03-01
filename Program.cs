using PruebaProyecto.Api.Configuration;

var builder = WebApplication.CreateBuilder(args);

// Agregar servicios de la aplicación usando StartBootstrap
builder.Services.AddApplicationServices(builder.Configuration);

var app = builder.Build();

// Configurar middleware usando StartBootstrap
app.UseApplicationMiddleware(app.Configuration);

app.Run();
