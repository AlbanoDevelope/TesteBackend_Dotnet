using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Modelo de Tarefa
var tarefas = new List<Tarefa>();

app.MapPost("/tarefas", (NovaTarefa novaTarefa) =>
{
    if (string.IsNullOrWhiteSpace(novaTarefa.Titulo))
        return Results.BadRequest("O título é obrigatório.");

    var tarefa = new Tarefa
    {
        Id = Guid.NewGuid(),
        Titulo = novaTarefa.Titulo,
        Status = false,
        Deletado = false
    };

    tarefas.Add(tarefa);
    return Results.Created($"/tarefas/{tarefa.Id}", tarefa);
});

app.MapGet("/tarefas", () =>
{
    var lista = tarefas.Where(t => !t.Deletado).ToList();
    return Results.Ok(lista);
});

app.MapPut("/tarefas/{id}/concluir", (Guid id) =>
{
    var tarefa = tarefas.FirstOrDefault(t => t.Id == id && !t.Deletado);
    if (tarefa is null)
        return Results.NotFound();

    tarefa.Status = true;
    return Results.NoContent();
});

app.MapDelete("/tarefas/{id}", (Guid id) =>
{
    var tarefa = tarefas.FirstOrDefault(t => t.Id == id && !t.Deletado);
    if (tarefa is null)
        return Results.NotFound();

    tarefa.Deletado = true;
    return Results.NoContent();
});

app.Run();

// Classes

record NovaTarefa(string Titulo);

class Tarefa
{
    public Guid Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public bool Status { get; set; }
    public bool Deletado { get; set; }
}
