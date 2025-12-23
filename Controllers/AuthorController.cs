using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using RepositoryPattern.API.Domain.Entities;
using RepositoryPattern.API.Domain.Mapping;
using RepositoryPattern.API.Repositories;
using static RepositoryPattern.API.Contracts.AuthorContracts;

namespace RepositoryPattern.API.Controllers
{
    [ApiController]
    [Route("api/")]
    public class AuthorController : ControllerBase

    {
        private readonly IBaseRepository<Author> _authorRepository;
        

        public AuthorController(IBaseRepository<Author> authorRepository, IMapper mapper)
        {
            _authorRepository = authorRepository;
           

        }
        [HttpGet("authors")]
        public async Task<IActionResult> GetAuthors()
       
        {
            var authors = await _authorRepository.GetAll(a => a.Books);
            var authorDtos = authors.Select(a => a.ToDto()).ToList();
            return Ok(authorDtos);

        }


        [HttpGet("authors/{id}")]
        public async Task<IActionResult> GetAuthor(Guid id)
        {
            var authors = await _authorRepository.GetAll(a => a.Books);
            var authorDtos = authors.Select(a => a.ToDto()).ToList();
            return Ok(authorDtos);

        }
        [HttpPost("author/{id}")]
        public async Task<IActionResult> CreateAuthor([FromBody] CreateAuthor createAuthor) //body bata author liyera createAuthor name diyo
        {
            var author = createAuthor.ToEntity();
            var createdAuthor = await _authorRepository.Add(author);

            return CreatedAtAction(
                nameof(GetAuthor),
                new { id = createdAuthor.Id },
                createdAuthor.ToDto()
            );

        }

        [HttpPut("authors/{id}")]
        public async Task<IActionResult> UpdateAuthor(Guid id, [FromBody] UpdateAuthor updateAuthor)
        {
            var author = await _authorRepository.Get(id);
            if (author == null) return NotFound();

            updateAuthor.MapToEntity(author);
            var updatedAuthor = await _authorRepository.Update(author);

            return Ok(updatedAuthor.ToDto());


        }
        [HttpDelete("authors/{id}")]

        public async Task<IActionResult> DeleteAuthor(Guid id)
        {
            var deletedAuthor = await _authorRepository.Delete(id);
            if (deletedAuthor == null) return NotFound();

            return Ok(deletedAuthor.ToDto());



        }






    }
}
