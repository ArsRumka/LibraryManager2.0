namespace LibraryManager.Presentation.DTOs.AuthorDto.Response
{
    public class AuthorResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateOnly DateOfBirthday { get; set; }
    }
}
