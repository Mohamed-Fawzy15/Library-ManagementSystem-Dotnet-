namespace library_managemnet_system.src.Application.Books.DTOs
{
    public class AddBookDTO
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int YearPublished { get; set; }
        public int AvaliableCopies { get; set; }
    }
}
