namespace LibraryManager.Presentation.DTOs.BookDto.Response
{
    public class BookResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int PublishedYear { get; set; }
        public int AuthorId { get; set; }
    }
}
