using System.ComponentModel.DataAnnotations;

namespace LibraryManager.Presentation.DTOs.AuthorDto.Request
{
    public class AuthorCreateDto
    {

        [Required(ErrorMessage = "Имя автора обязательно.")]
        [StringLength(100, ErrorMessage = "Имя не может превышать 100 символов.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Дата рождения обязательна.")]
        public DateOnly? DateOfBirth { get; set; }


    }
}
