using System.ComponentModel.DataAnnotations;

namespace LibraryAPI.Models
{
    public class Book
    {
        public int id { get; set; }
        [Required]
        public string title { get; set; } = null!;
        [Range(0, int.MaxValue)]
        public int year { get; set; }
        public int Authorid { get; set; }
        public Author Author { get; set; } = null!;
        public ICollection<Copy> Copies { get; set; } = new List<Copy>();
    }
}
