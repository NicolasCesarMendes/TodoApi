using System.ComponentModel.DataAnnotations;

namespace TodoApi.Dtos;

// DTO específico para operações PATCH.
// Como PATCH representa atualização parcial, as propriedades são anuláveis.
// Assim, a API consegue distinguir entre:
// - campo não enviado na requisição
// - campo enviado com valor definido
public class TodoPatchDto
{
    // Nome da tarefa.
    // Se vier nulo, significa que o cliente não quer alterar esse campo.
    [MinLength(3, ErrorMessage = "O nome deve ter pelo menos 3 caracteres.")]
    [MaxLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
    public string? Name { get; set; }

    // Estado de conclusão da tarefa.
    // O tipo bool? permite diferenciar:
    // - null  -> não alterar o campo
    // - true  -> marcar como concluída
    // - false -> marcar como pendente
    public bool? IsComplete { get; set; }

    public DateTime? Deadline { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "StudentId deve ser maior que zero.")]
    public int? StudentId { get; set; }
}