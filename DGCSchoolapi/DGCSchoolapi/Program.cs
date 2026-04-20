var builder = WebApplication.CreateBuilder(args);

// 1. Ajoute les services
builder.Services.AddControllers();

// Ces deux lignes sont essentielles pour Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 2. Configure le pipeline (l'ordre est important !)
if (app.Environment.IsDevelopment())
{
    // Ces deux lignes activent l'interface visuelle
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();