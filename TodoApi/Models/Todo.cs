namespace TodoApi.Models;

// Classe de modelo que representa a tabela de tarefas (To-do) no banco de dados.
// Cada objeto Todo corresponde a um registro da tabela Todos.
public class Todo
{
    // Chave primária da tabela.
    // O Entity Framework Core reconhecerá esta propriedade como o identificador do registro.
    public int Id { get; set; }

    // Nome ou descrição curta da tarefa.
    // É inicializada com string vazia para evitar valores nulos no uso da aplicação.
    public string Name { get; set; } = string.Empty;

    // Indica se a tarefa foi concluída.
    // false = pendente
    // true = concluída
    public bool IsComplete { get; set; }

    public DateTime Deadline { get; set; }

    public int StudentId { get; set; }
}