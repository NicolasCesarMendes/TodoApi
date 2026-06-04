using System.ComponentModel.DataAnnotations;

namespace TodoApi.Dtos;

// DTO específico para operações PATCH.
// Como PATCH representa atualização parcial, as propriedades são anuláveis.
public class StudentPatchDto
{
    // Nome do aluno.
    [MinLength(3, ErrorMessage = "The Name field must have at least 3 characters.")]
    [MaxLength(100, ErrorMessage = "The Name field must have at most 100 characters.")]
    public string? Name { get; set; }

    // Idade do aluno.
    [Range(1, 120, ErrorMessage = "Age must be between 1 and 120.")]
    public int? Age { get; set; }

    // E-mail do aluno.
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    public string? Email { get; set; }
}