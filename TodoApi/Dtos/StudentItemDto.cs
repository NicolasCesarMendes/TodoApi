using System.ComponentModel.DataAnnotations;
using TodoApi.Models;

namespace TodoApi.Dtos;

// DTO usado para enviar e receber dados de Students.
public class StudentItemDto
{
    // Identificador do aluno.
    public int Id { get; set; }

    // Nome do aluno.
    [Required(ErrorMessage = "The Name field is required.")]
    [MinLength(3, ErrorMessage = "The Name field must have at least 3 characters.")]
    [MaxLength(100, ErrorMessage = "The Name field must have at most 100 characters.")]
    public string Name { get; set; } = string.Empty;

    // Idade do aluno.
    [Range(1, 120, ErrorMessage = "Age must be between 1 and 120.")]
    public int Age { get; set; }

    // E-mail do aluno.
    [Required(ErrorMessage = "The Email field is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    public string Email { get; set; } = string.Empty;

    // Construtor vazio.
    public StudentItemDto()
    {
    }

    // Construtor para converter Student em DTO.
    public StudentItemDto(Student student)
    {
        Id = student.Id;
        Name = student.Name;
        Age = student.Age;
        Email = student.Email;
    }
}