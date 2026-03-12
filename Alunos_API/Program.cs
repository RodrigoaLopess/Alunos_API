using Alunos_API.Application;
using Alunos_API.Domain;
using Alunos_API.Infrastructure;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddSingleton<IAlunoRepository, AlunoRepository>();
builder.Services.AddScoped<AlunoService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();