using CMaps.Data;
using CMaps.Data.Serveis;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<CMapsContext>();

builder.Services.AddScoped<LlocService>();
builder.Services.AddScoped<RessenyaService>();
builder.Services.AddScoped<ZonaService>();
builder.Services.AddScoped<UsuariService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();