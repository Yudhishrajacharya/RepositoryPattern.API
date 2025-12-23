using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using RepositoryPattern.API.Domain.Entities;
using RepositoryPattern.API.Domain.Mapping;
using RepositoryPattern.API.Repositories;
using static RepositoryPattern.API.Contracts.BookContract;
using static System.Reflection.Metadata.BlobBuilder;

namespace RepositoryPattern.API.Controllers
{
    [ApiController]
    [Route("api/")]
    public class BookController :ControllerBase
    {
        private readonly IBaseRepository<Book> _bookRepository;
        

        public BookController(IBaseRepository<Book> bookRepository, IMapper mapper)
        {
            _bookRepository = bookRepository;
            

        }
        [HttpGet("books")]
        public async Task<IActionResult> GetBooks()
        {
            var  books = await _bookRepository.GetAll(b => b.Author);

           var bookDtos = books.Select(b=>b.ToDto()).ToList();
            return Ok(bookDtos);
        }

        [HttpGet("book/{id}")]

        public async Task<IActionResult> GetBook(Guid id)
        {
            var book = await _bookRepository.Get(id, b => b.Author);
            if (book == null)
            {
                return NotFound();

            }
           
            return Ok(book.ToDto());
        }

        [HttpPost("book")]
        public async Task<IActionResult> CreateBook([FromBody] CreateBook createBook)
        {


            var book = createBook.ToEntity();
            var createdBook = await _bookRepository.Add(book);

            return CreatedAtAction(
                nameof(GetBook),
                new { id = createdBook.Id },
                createdBook.ToDto()
            );


        }
        [HttpPut("books/{id}")]
        public async Task<IActionResult> UpdateBook(Guid id, [FromBody] UpdateBook updateBook)
        {

            var book = await _bookRepository.Get(id);
            if (book == null) return NotFound();

            updateBook.MapToEntity(book);
            var updatedBook = await _bookRepository.Update(book);

            return Ok(updatedBook.ToDto());

        }
        [HttpDelete("books/{id}")]
        public async Task<IActionResult> DeleteBook(Guid id , [FromBody] DeleteBook deleteBook)
        {
            var deletedBook = await _bookRepository.Delete(id);
            if (deletedBook == null) return NotFound();

            return Ok(deletedBook.ToDto());



        }










    }
 
}
