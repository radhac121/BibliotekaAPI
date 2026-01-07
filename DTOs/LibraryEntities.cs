using System.Text.Json.Serialization;
using LibraryAPI.Models;

namespace LibraryAPI.DTOs
{
    public record AuthorDto(
        int id,
        [property: JsonPropertyName("first_name")] string first_name,
        [property: JsonPropertyName("last_name")] string last_name
        );


    public record CreateAuthorDto(
        [property: JsonPropertyName("first_name")] string first_name,
        [property: JsonPropertyName("last_name")] string last_name
    );

    public record BookDto(
        int id,
        string title,
        int year,
        AuthorDto author
    );

    public record CreateBookDto(
        string title,
        int year,
        int authorId
    );
    public record CopyDto(
       int id,
       int Bookid
    );
    public record CreateCopyDto(
        int Bookid
    );
}