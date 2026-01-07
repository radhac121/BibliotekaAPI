using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;


namespace LibraryAPI.Models
{
    public class Author
    {
        public int id { get; set; }
        [Required]
        public string first_name { get; set; } = null!;
        [Required]
        public string last_name { get; set; } = null!;
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
