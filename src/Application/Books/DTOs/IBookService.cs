namespace library_managemnet_system.src.Application.Books.DTOs
{
    public interface IBookService
    {
        Task<BookResponseDTO> AddBook(AddBookDTO addBookDTO);
        Task<List<BookResponseDTO>> GetAllBooks();
        Task<BookResponseDTO> GetBookById(int id);
        Task<BookResponseDTO> UpdateBook(int id, UpdateBookDTO updateBookDTO);
        Task<bool> DeleteBook(int id);
        Task<List<BookResponseDTO>> SearchBooks(string searchTerm);
    }
}
