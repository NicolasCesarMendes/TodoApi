using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Dtos;
using TodoApi.Models;
using System.Net.Mail;

// Cria o builder da aplicação ASP.NET.
// Ele é responsável por configurar serviços, dependências e opções da aplicação.
var builder = WebApplication.CreateBuilder(args);

// Registra o contexto do Entity Framework no container de injeção de dependência.
// Aqui estamos dizendo que o TodoDb usará SQL Server e a connection string "DefaultConnection" definida no appsettings.json.
builder.Services.AddDbContext<TodoDb>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Adiciona um filtro de exceções voltado ao desenvolvimento.
// Ele ajuda a exibir erros relacionados ao banco de dados de forma mais detalhada, para o desenvolvedor.
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Constrói a aplicação com base nas configurações definidas acima.
var app = builder.Build();

// Cria um grupo de rotas com o prefixo "/todoitems".
// Isso evita repetir esse trecho em todos os endpoints.
var todoItems = app.MapGroup("/todoitems");

// Cria um grupo de rotas com o prefixo "/students".
var students = app.MapGroup("/students");

// =========================
// GET /todoitems
// GET /todoitems?isComplete=true
// =========================
// Retorna todos os itens.
// Se o parâmetro opcional "isComplete" for enviado, filtra pelos itens completos ou incompletos.
//todoItems.MapGet("/", async (bool? isComplete, TodoDb db) =>
//{
//    // Começa a consulta a partir da tabela Todos.
//    var query = db.Todos.AsQueryable();

//    // Se o usuário informou o parâmetro isComplete, aplica o filtro correspondente.
//    if (isComplete.HasValue)
//    {
//        query = query.Where(t => t.IsComplete == isComplete.Value);
//    }

//    // Ordena por Id, converte cada entidade Todo para TodoItemDto e materializa a lista de forma assíncrona.
//    var items = await query
//        .OrderBy(t => t.Id)
//        .Select(t => new TodoItemDto(t))
//        .ToListAsync();

//    // Retorna HTTP 200 OK com a lista de itens.
//    return Results.Ok(items);
//});

// =========================
// Método GET com query parameter nomeado, sem usar Lambda, se for usar esse, tem que comentar o que está usando Lambda
// =========================
// GET /todoitems
// GET /todoitems?isComplete=true
// =========================
// Retorna todos os itens.
// Se o parâmetro opcional "isComplete" for enviado, filtra pelos itens completos ou incompletos.

todoItems.MapGet("/", GetTodoItems);

static async Task<IResult> GetTodoItems(bool? isComplete, TodoDb db)
{
    var query = db.Todos.AsQueryable();

    if (isComplete.HasValue)
    {
        query = query.Where(t => t.IsComplete == isComplete.Value);
    }

    var items = await query
        .OrderBy(t => t.Id)
        .Select(t => new TodoItemDto(t))
        .ToListAsync();

    return Results.Ok(items);
}

// =========================
// GET /todoitems/{id}
// =========================
// Retorna um item específico pelo Id.
todoItems.MapGet("/{id:int}", async (int id, TodoDb db) =>
{
    // Procura o item pelo Id informado.
    var todo = await db.Todos.FindAsync(id);

    // Se não encontrou, retorna HTTP 404 Not Found.
    if (todo is null)
        return Results.NotFound();

    // Se encontrou, retorna HTTP 200 OK com o item convertido para DTO.
    return Results.Ok(new TodoItemDto(todo));
});

// =========================
// POST /todoitems
// =========================
// Cria um novo item no banco.
todoItems.MapPost("/", async (TodoItemDto input, TodoDb db) =>
{
    // Validação simples: o Name é obrigatório.
    if (string.IsNullOrWhiteSpace(input.Name))
    {
        // Retorna HTTP 400 Bad Request com detalhes de validação.
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["name"] = new[] { "The Name field is required." }
        });
    }

    if (input.Deadline <= DateTime.Now)
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["deadline"] = new[] { "Deadline must be a future date." }
        });
    }

    var studentExists = await db.Students
        .AnyAsync(s => s.Id == input.StudentId);

    if (!studentExists)
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["studentId"] = new[] { "Student not found." }
        });
    }

    // Cria a entidade Todo a partir do DTO recebido.
    var todo = new Todo
    {
        Name = input.Name.Trim(),
        IsComplete = input.IsComplete,
        Deadline = input.Deadline,
        StudentId = input.StudentId
    };

    // Adiciona o novo item ao contexto.
    db.Todos.Add(todo);

    // Persiste as alterações no banco.
    await db.SaveChangesAsync();

    // Retorna HTTP 201 Created com a URL do recurso recém criado e o objeto criado no corpo da resposta.
    return Results.Created($"/todoitems/{todo.Id}", new TodoItemDto(todo));
});

// =========================
// PUT /todoitems/{id}
// =========================
// Atualiza completamente um item existente.
todoItems.MapPut("/{id:int}", async (int id, TodoItemDto input, TodoDb db) =>
{
    // Validação simples: o Name é obrigatório.
    if (string.IsNullOrWhiteSpace(input.Name))
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["name"] = new[] { "The Name field is required." }
        });
    }

    if (input.Deadline <= DateTime.Now)
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["deadline"] = new[] { "Deadline must be a future date." }
        });
    }

    var studentExists = await db.Students
        .AnyAsync(s => s.Id == input.StudentId);

    if (!studentExists)
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["studentId"] = new[] { "Student not found." }
        });
    }

    // Busca o item existente pelo Id.
    var todo = await db.Todos.FindAsync(id);

    // Se não existir, retorna 404.
    if (todo is null)
        return Results.NotFound();

    // Atualiza todos os campos relevantes do recurso.
    todo.Name = input.Name.Trim();
    todo.IsComplete = input.IsComplete;
    todo.Deadline = input.Deadline;
    todo.StudentId = input.StudentId;

    // Salva no banco.
    await db.SaveChangesAsync();

    // Retorna HTTP 204 No Content, indicando sucesso sem corpo na resposta.
    return Results.NoContent();
});

// =========================
// PATCH /todoitems/{id}
// =========================
// Atualiza parcialmente um item existente.
todoItems.MapPatch("/{id:int}", async (int id, TodoPatchDto input, TodoDb db) =>
{
    // Busca o item existente.
    var todo = await db.Todos.FindAsync(id);

    // Se não existir, retorna 404.
    if (todo is null)
        return Results.NotFound();

    // Se o campo Name veio na requisição, tenta atualizá-lo.
    if (input.Name is not null)
    {
        // Se veio vazio ou só com espaços, retorna erro de validação.
        if (string.IsNullOrWhiteSpace(input.Name))
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["name"] = new[] { "The Name field cannot be empty." }
            });
        }

        // Atualiza o nome com remoção de espaços extras nas extremidades.
        todo.Name = input.Name.Trim();
    }

    // Se o campo IsComplete veio na requisição, atualiza esse valor.
    if (input.IsComplete.HasValue)
    {
        todo.IsComplete = input.IsComplete.Value;
    }

    if (input.Deadline.HasValue)
    {
        if (input.Deadline.Value <= DateTime.Now)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["deadline"] = new[] { "Deadline must be a future date." }
            });
        }

        todo.Deadline = input.Deadline.Value;
    }

    if (input.StudentId.HasValue)
    {
        var studentExists = await db.Students
            .AnyAsync(s => s.Id == input.StudentId.Value);

        if (!studentExists)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["studentId"] = new[] { "Student not found." }
            });
        }

        todo.StudentId = input.StudentId.Value;
    }

    // Salva as alterações no banco.
    await db.SaveChangesAsync();

    // Retorna HTTP 204 No Content.
    return Results.NoContent();
});

// =========================
// DELETE /todoitems/{id}
// =========================
// Remove um item existente.
todoItems.MapDelete("/{id:int}", async (int id, TodoDb db) =>
{
    // Busca o item pelo Id.
    var todo = await db.Todos.FindAsync(id);

    // Se não existir, retorna 404.
    if (todo is null)
        return Results.NotFound();

    // Remove o item do contexto.
    db.Todos.Remove(todo);

    // Persiste a remoção no banco.
    await db.SaveChangesAsync();

    // Retorna HTTP 204 No Content.
    return Results.NoContent();
});

// =========================
// GET /students
// =========================
// Retorna todos os alunos.
students.MapGet("/", async (TodoDb db) =>
{
    var items = await db.Students
        .OrderBy(s => s.Id)
        .Select(s => new StudentItemDto(s))
        .ToListAsync();

    return Results.Ok(items);
});

// =========================
// GET /students/{id}
// =========================
// Retorna um aluno específico.
students.MapGet("/{id:int}", async (int id, TodoDb db) =>
{
    var student = await db.Students.FindAsync(id);

    if (student is null)
        return Results.NotFound();

    return Results.Ok(new StudentItemDto(student));
});

// =========================
// POST /students
// =========================
// Cria um novo aluno.
students.MapPost("/", async (StudentItemDto input, TodoDb db) =>
{
    if (string.IsNullOrWhiteSpace(input.Name))
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["name"] = new[] { "The Name field is required." }
        });
    }

    if (input.Age < 1 || input.Age > 120)
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["age"] = new[] { "Age must be between 1 and 120." }
        });
    }

    if (string.IsNullOrWhiteSpace(input.Email))
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["email"] = new[] { "The Email field is required." }
        });
    }

    try
    {
        var mail = new MailAddress(input.Email);
    }
    catch
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["email"] = new[] { "Invalid email format." }
        });
    }

    var student = new Student
    {
        Name = input.Name.Trim(),
        Age = input.Age,
        Email = input.Email.Trim()
    };

    db.Students.Add(student);

    await db.SaveChangesAsync();

    return Results.Created(
        $"/students/{student.Id}",
        new StudentItemDto(student));
});

// =========================
// PUT /students/{id}
// =========================
// Atualiza completamente um aluno existente.
students.MapPut("/{id:int}", async (int id, StudentItemDto input, TodoDb db) =>
{
    if (string.IsNullOrWhiteSpace(input.Name))
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["name"] = new[] { "The Name field is required." }
        });
    }

    if (input.Age < 1 || input.Age > 120)
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["age"] = new[] { "Age must be between 1 and 120." }
        });
    }

    if (string.IsNullOrWhiteSpace(input.Email))
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["email"] = new[] { "The Email field is required." }
        });
    }

    try
    {
        var mail = new MailAddress(input.Email);
    }
    catch
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["email"] = new[] { "Invalid email format." }
        });
    }

    var student = await db.Students.FindAsync(id);

    if (student is null)
        return Results.NotFound();

    student.Name = input.Name.Trim();
    student.Age = input.Age;
    student.Email = input.Email.Trim();

    await db.SaveChangesAsync();

    return Results.NoContent();
});

// =========================
// PATCH /students/{id}
// =========================
// Atualiza parcialmente um aluno existente.
students.MapPatch("/{id:int}", async (int id, StudentPatchDto input, TodoDb db) =>
{
    var student = await db.Students.FindAsync(id);

    if (student is null)
        return Results.NotFound();

    if (input.Name is not null)
    {
        if (string.IsNullOrWhiteSpace(input.Name))
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["name"] = new[] { "The Name field cannot be empty." }
            });
        }

        student.Name = input.Name.Trim();
    }

    if (input.Age.HasValue)
    {
        if (input.Age.Value < 1 || input.Age.Value > 120)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["age"] = new[] { "Age must be between 1 and 120." }
            });
        }

        student.Age = input.Age.Value;
    }

    if (input.Email is not null)
    {
        if (string.IsNullOrWhiteSpace(input.Email))
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["email"] = new[] { "The Email field cannot be empty." }
            });
        }

        try
        {
            var mail = new MailAddress(input.Email);
        }
        catch
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["email"] = new[] { "Invalid email format." }
            });
        }

        student.Email = input.Email.Trim();
    }

    await db.SaveChangesAsync();

    return Results.NoContent();
});

// =========================
// DELETE /students/{id}
// =========================
// Remove um aluno existente.
students.MapDelete("/{id:int}", async (int id, TodoDb db) =>
{
    var student = await db.Students.FindAsync(id);

    if (student is null)
        return Results.NotFound();

    var hasTodos = await db.Todos
    .AnyAsync(t => t.StudentId == id);

    if (hasTodos)
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["student"] = new[]
            {
            "Cannot delete a student that has associated tasks."
        }
        });
    }

    db.Students.Remove(student);

    await db.SaveChangesAsync();

    return Results.NoContent();
});

// Inicia a aplicação e começa a escutar requisições HTTP.
app.Run();