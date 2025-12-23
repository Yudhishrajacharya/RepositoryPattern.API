using RepositoryPattern.API.Domain.Entities;
using static RepositoryPattern.API.Contracts.BookContract;

namespace RepositoryPattern.API.Domain.Mapping
{
    public static class BookMapping
    {
        public static Book ToEntity(this CreateBook dto)
        {
            return new Book
            {
                Title = dto.Title,
                Description = dto.Description,
                Price = dto.Price,
                AuthorId = dto.AuthorId,
            };

            

        }
        public static void  MapToEntity(this UpdateBook dto , Book book)
        {
            book.Title = dto.Title;
            book.Description = dto.Description;
            book.Price = dto.Price; 
            book.AuthorId = dto.AuthorId;
        }
        public static GetBookDto ToDto(this Book book)
        {
            return new GetBookDto
            {
               Id = book.Id,
               Title = book.Title,
               Description = book.Description,  
               Price = book.Price,  
               AuthorId = book.AuthorId,

            };

        }
    }
}
