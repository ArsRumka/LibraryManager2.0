using LibraryManager.Application.Abstractions.IServices;
using LibraryManager.Domain.Entities;
using LibraryManager.Presentation.DTOs.AuthorDto.Request;
using LibraryManager.Presentation.DTOs.AuthorDto.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManager.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly IAuthorService _authorService;

        public AuthorsController(IAuthorService authorService)
        {
            _authorService = authorService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var authors = await _authorService.GetAllAsync();
            var response = authors.Select(a => new AuthorResponseDto
            {
                Id = a.Id,
                Name = a.Name,
                DateOfBirthday = a.DateOfBirthday
            });
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var author = await _authorService.GetByIdAsync(id);
            return Ok(new AuthorResponseDto
            {
                Id = author.Id,
                Name = author.Name,
                DateOfBirthday = author.DateOfBirthday
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AuthorCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var author = new Author
            {
                Name = dto.Name,
                DateOfBirthday = dto.DateOfBirth!.Value
            };

            await _authorService.CreateAsync(author);
            return CreatedAtAction(nameof(GetById), new { id = author.Id }, author);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] AuthorUpdateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var author = new Author
            {
                Name = dto.Name,
                DateOfBirthday = dto.DateOfBirth!.Value
            };

            await _authorService.UpdateAsync(id, author);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _authorService.DeleteByIdAsync(id);
            return NoContent();
        }
    }
}
