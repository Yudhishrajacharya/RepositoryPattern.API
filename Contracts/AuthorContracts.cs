using static RepositoryPattern.API.Contracts.BookContract;

namespace RepositoryPattern.API.Contracts
{
    public class AuthorContracts
    {
        public record CreateAuthor
        {
            public string Name  { get; init; }
            public string Bio { get; init; }

        }
        public record UpdateAuthor
        {
            public string Name { get; init; }
            public string Bio { get; init;}

        }
        public record DeleteAuthor
        {
            public Guid Id { get; init; }

        }
        public record GetAuthor {
             
            public Guid Id { get; init; }
            public object Books { get; internal set; }
        }
        public class GetAuthorDto
        {
            public Guid Id { get; set; }
            public string Name { get; set; }
            public string Bio { get; set; }
            public ICollection<GetBookDto> Books { get; set; }//may cause problem 
        }

    }
}
