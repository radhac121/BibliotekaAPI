namespace LibraryAPI.Models
{
    public class Copy
    {
        public int id { get; set; }
        public int Bookid { get; set; }
        public Book Book { get; set; } = null!;
    }
}
