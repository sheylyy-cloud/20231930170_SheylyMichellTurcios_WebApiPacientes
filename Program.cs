using WebApiPacientes.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddSingleton<PacienteService>();
builder.Services.AddSingleton<PacienteDomainService>();

builder.Services.AddControllers();

var app = builder.Build();


app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();