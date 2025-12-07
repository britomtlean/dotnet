using Microsoft.AspNetCore.Mvc;
using Web_API.Context;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args); //Cria o builder da aplicação.

//usando context para realizar conexão com db
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    )
);

builder.Services.AddOpenApi(); //Ativa a geração automática da documentação OpenAPI/Swagger.

builder.Services.AddControllers(); //diz ao ASP.NET Core que você quer usar Controllers.

var app = builder.Build(); //inicia a aplicação

app.UseStaticFiles(); //Habilita arquivos estáticos

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.MapGet("/", () => "API funcionando! 🚀"); //criação de rota

app.Run(); //iniciar o servidor
