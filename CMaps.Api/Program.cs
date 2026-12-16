using CMaps.Data;
using CMaps.Data.Serveis;
using CMaps.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<CMapsContext>();

builder.Services.AddScoped<LlocService>();
builder.Services.AddScoped<RessenyaService>();
builder.Services.AddScoped<ZonaService>();
builder.Services.AddScoped<UsuariService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddExceptionHandler<GestorExcepcions>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();