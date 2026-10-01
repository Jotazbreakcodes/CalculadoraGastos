using CalculadoraGastos.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();


builder.Services.AddSingleton<Gerenciador>();

var app = builder.Build();


app.UseDefaultFiles();
app.UseStaticFiles();


app.MapControllers();


app.MapFallbackToFile("index.html");

app.Run();