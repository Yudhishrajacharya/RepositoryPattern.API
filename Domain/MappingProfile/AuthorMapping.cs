using RepositoryPattern.API.Domain.Entities;
using System.Net.NetworkInformation;
using static RepositoryPattern.API.Contracts.AuthorContracts;

namespace RepositoryPattern.API.Domain.Mapping
{
    public static class AuthorMapping
    {
        //CreateAuthor  DTO  yo xai author entity hunexa 
        public static Author ToEntity(this CreateAuthor dto)
        {
            return new Author
            {
                Name = dto.Name,
                Bio = dto.Bio
            };

        }
        //Update Author Dto  , existing Author Entity lai 
        public static void MapToEntity ( this UpdateAuthor dto, Author author)
        {
            
                author.Name = dto.Name;
                author.Bio = dto.Bio;

                
        }
        public static GetAuthorDto ToDto(this Author author)
        {
            return new GetAuthorDto
            {
                Id = author.Id,
                Name = author.Name,
                Bio = author.Bio,
                Books = author.Books?.Select(b => b.ToDto()).ToList()
            };
        }
    }
}
