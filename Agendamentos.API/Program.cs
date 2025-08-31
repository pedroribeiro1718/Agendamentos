using Scalar.AspNetCore;
using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddOpenApi();
builder.Services.AddRouting(map => map.LowercaseUrls = true);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseCors();

app.MapOpenApi();
app.UseSwagger();
app.UseSwaggerUI();

app.MapScalarApiReference(options =>
{
    options.WithTheme(ScalarTheme.BluePlanet);
});

var usuarios = new ConcurrentDictionary<string, Usuario>();

app.MapPost("/criar-usuario", (UsuarioCreateRequest request) =>
{
    if (usuarios.ContainsKey(request.Email))
        return Results.BadRequest("Usuário já cadastrado com esse e-mail.");

    var usuario = new Usuario(request.Nome, request.Email, request.Senha);
    usuarios[request.Email] = usuario;

    return Results.Ok("Usuário criado com sucesso!");
});

app.MapPost("/login", (LoginRequest request) =>
{
    if (usuarios.TryGetValue(request.Email, out var usuario))
    {
        if (usuario.Senha == request.Senha)
            return Results.Ok(new { usuario.Nome, usuario.Email });
        else
            return Results.BadRequest("Senha incorreta.");
    }

    return Results.NotFound("Usuário não encontrado.");
});

app.MapGet("/consultar-horarios", () =>
{
    var horarios = new List<object>
    {
        new { Horario = "09:00", Status = "Disponível" },
        new { Horario = "09:30", Status = "Disponível" },
        new { Horario = "10:00", Status = "Disponível" },
        new { Horario = "10:30", Status = "Disponível" },
        new { Horario = "11:00", Status = "Disponível" },
        new { Horario = "11:30", Status = "Disponível" },
        new { Horario = "13:00", Status = "Disponível" },
        new { Horario = "13:30", Status = "Disponível" },
        new { Horario = "14:00", Status = "Disponível" },
        new { Horario = "14:30", Status = "Disponível" },
        new { Horario = "15:00", Status = "Disponível" },
        new { Horario = "15:30", Status = "Disponível" },
        new { Horario = "16:00", Status = "Disponível" },
        new { Horario = "16:30", Status = "Disponível" },
        new { Horario = "17:00", Status = "Disponível" },
        new { Horario = "17:30", Status = "Disponível" }
    };
    return Results.Ok(horarios);
});

app.MapGet("/consultar-servicos", () =>
{
    var servicos = new List<object>
    {
        new { Nome = "Corte de cabelo", DuracaoMinutos = 45, Preco = 50.0 },
        new { Nome = "Barba", DuracaoMinutos = 30, Preco = 35.0 },
        new { Nome = "Corte + Barba", DuracaoMinutos = 70, Preco = 80.0 },
        new { Nome = "Design de sobrancelha", DuracaoMinutos = 20, Preco = 25.0 }
    };
    return Results.Ok(servicos);
});

app.MapGet("/consultar-profissionais", () =>
{
    var profissionais = new List<object>
    {
        new { Nome = "João", Especialidade = "Corte de cabelo" },
        new { Nome = "Pedro", Especialidade = "Barba e Corte" },
        new { Nome = "Carlos", Especialidade = "Corte + Barba" }
    };
    return Results.Ok(profissionais);
});

app.MapPost("/realizar-agendamento", (AgendamentoRequest request) =>
{
    return Results.Ok(new
    {
        Mensagem = "Agendamento realizado com sucesso!",
        Agendamento = request
    });
});

app.Run();

record UsuarioCreateRequest(string Nome, string Email, string Senha);
record LoginRequest(string Email, string Senha);
record Usuario(string Nome, string Email, string Senha);
record AgendamentoRequest(
    string NomeCliente,
    string EmailCliente,
    string Servico,
    string Profissional,
    string Horario
);