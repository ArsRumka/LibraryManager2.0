using System.ComponentModel.DataAnnotations;
using LibraryManager.Presentation.Validators;
namespace LibraryManager.Presentation.DTOs.BookDto.Request
{
    public class BookUpdateDto
    {

        [Required(ErrorMessage = "Название книги обязательно.")]
        [StringLength(200, ErrorMessage = "Название книги не может превышать 200 символов.")]
        public string Title { get; set; } = string.Empty;

        [YearRange(1300)]
        public int PublishedYear { get; set; }

        [Required(ErrorMessage = "Необходимо указать автора.")]
        public int AuthorId { get; set; }

    }
}
