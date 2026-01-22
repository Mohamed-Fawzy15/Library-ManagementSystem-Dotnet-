using library_managemnet_system.src.Application.Books.DTOs;
using library_managemnet_system.src.Data;
using library_managemnet_system.src.Domains;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace library_managemnet_system.src.Application.Books
{
    public class BookService : IBookService
    {
        private readonly LibraryDbContext _context;

        public BookService(LibraryDbContext context)
        {
            _context = context;
        }
        public async Task<BookResponseDTO> AddBook(AddBookDTO addBookDTO)
        {

            var existingBook = await _context.Books.FirstOrDefaultAsync(
                b => b.Title == addBookDTO.Title && b.Author == addBookDTO.Author);

            if(existingBook != null)
            {
                existingBook.AvailableCopies += addBookDTO.AvaliableCopies;
                await _context.SaveChangesAsync();

                return new BookResponseDTO
                {
                    Id = existingBook.Id,
                    Title = existingBook.Title,
                    Author = existingBook.Author,
                    YearPublished = existingBook.YearPublished,
                    AvaliableCopies = existingBook.AvailableCopies,
                    IsBorrowed = existingBook.IsBorrowed
                };
            }


			var book = new Book
            {
                Title = addBookDTO.Title,
                Author = addBookDTO.Author,
                YearPublished = addBookDTO.YearPublished,
                AvailableCopies = addBookDTO.AvaliableCopies,
                IsBorrowed = false
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            return new BookResponseDTO
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                YearPublished = book.YearPublished,
                AvaliableCopies = book.AvailableCopies,
                IsBorrowed = book.IsBorrowed
            };

		}

        public async Task<List<BookResponseDTO>> GetAllBooks()
        {
            var books = await _context.Books.ToListAsync();

            return books.Select(book => new BookResponseDTO
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                YearPublished = book.YearPublished,
                AvaliableCopies = book.AvailableCopies,
                IsBorrowed = book.IsBorrowed
            }).ToList();
        }

        public async Task<BookResponseDTO> GetBookById(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if(book == null)
            {
                throw new Exception("Book not found");
            }

            return new BookResponseDTO
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                YearPublished = book.YearPublished,
                AvaliableCopies = book.AvailableCopies,
                IsBorrowed = book.IsBorrowed
            };
        }

        public async Task<BookResponseDTO> UpdateBook(int id, UpdateBookDTO updateBookDto)
        {
            var book = await _context.Books.FindAsync(id);

            if(book == null)
            {
                throw new Exception("book not found");
            }

            book.Title = updateBookDto.Title;
            book.Author = updateBookDto.Author;
            book.YearPublished = updateBookDto.YearPublished;
            book.AvailableCopies = updateBookDto.AvailableCopies;

            await _context.SaveChangesAsync();

            return new BookResponseDTO
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                YearPublished = book.YearPublished,
                AvaliableCopies = book.AvailableCopies,
                IsBorrowed = book.IsBorrowed
            };
		}

        public async Task<bool> DeleteBook(int id)
        {
            var book = await _context.Books.FindAsync(id);

            if(book == null)
            {
                throw new Exception("can't delete the book becuase it is not found");
            }
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<BookResponseDTO>> SearchBooks(string searchTerm)
        {
            var books = await _context.Books.Where
                (b => b.Title.Contains(searchTerm) || b.Author.Contains(searchTerm)).ToListAsync();

            return books.Select(book => new BookResponseDTO
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                YearPublished = book.YearPublished,
                AvaliableCopies = book.AvailableCopies,
                IsBorrowed = book.IsBorrowed
            }).ToList();
        }
    }
}
