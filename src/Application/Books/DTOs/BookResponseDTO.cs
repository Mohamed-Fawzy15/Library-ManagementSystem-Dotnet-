namespace library_managemnet_system.src.Application.Books.DTOs
{
    public class BookResponseDTO
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int YearPublished { get; set; }
        public int AvaliableCopies { get; set; }
        public bool IsBorrowed { get; set; }
    }
}
