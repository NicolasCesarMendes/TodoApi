using System.ComponentModel.DataAnnotations;
using TodoApi.Models;

namespace TodoApi.Dtos;

// DTO (Data Transfer Object) usado para enviar e receber dados da API.
// Neste caso, ele representa apenas os campos que desejamos expor ao cliente.
public class TodoItemDto
{
    // Identificador da tarefa.
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome é obrigatório.")]
    [MinLength(3, ErrorMessage = "O nome deve ter pelo menos 3 caracteres.")]
    [MaxLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]

    // Nome da tarefa.
    public string Name { get; set; } = string.Empty;

    // Indica se a tarefa está concluída.
    public bool IsComplete { get; set; }

    [Required(ErrorMessage = "A data limite é obrigatória.")]
    public DateTime Deadline { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "StudentId deve ser maior que zero.")]
    public int StudentId { get; set; }

    // Construtor vazio.
    // É útil para desserialização automática do JSON recebido pela API.
    public TodoItemDto()
    {
    }

    // Construtor de conveniência para converter uma entidade Todo em DTO.
    // Facilita o retorno dos dados ao cliente sem expor diretamente a entidade do banco.
    public TodoItemDto(Todo todo)
    {
        Id = todo.Id;
        Name = todo.Name;
        IsComplete = todo.IsComplete;
        Deadline = todo.Deadline;
        StudentId = todo.StudentId;
    }
}