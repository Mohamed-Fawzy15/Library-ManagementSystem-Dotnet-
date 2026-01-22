using library_managemnet_system.src.Application.Books.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace library_managemnet_system.src.API
{
    [ApiController]
    [Route("api/[controller]")]
	public class BookController : ControllerBase
	{
        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpPost]
        public async Task<IActionResult> AddBook([FromBody] AddBookDTO addBookDto)
        {
			try
			{
				var result = await _bookService.AddBook(addBookDto);
				return Ok(new { success = true, message = "book created successfully", data = result });
			}
			catch (Exception err)
			{
				return BadRequest(new
				{
					success = false,
					message = err.Message
				});
			}
		}

		[HttpGet]
		public async Task<IActionResult> GetAllBooks()
		{
			try
			{
				var books = await _bookService.GetAllBooks();
				return Ok(new
				{
					success = true,
					data = books,
				});
			}catch(Exception err)
			{
				return BadRequest(new
				{
					success = false,
					message = err.Message
				});
			}
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteBook(int id)
		{
			try
			{
			 await _bookService.DeleteBook(id);
				return Ok(new
				{
					success= true,
					message = "book deleted successfully"
				}); 
			}catch(Exception err)
			{
				return BadRequest(new
				{
					success = false,
					message = err.Message
				});
			}
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetBookById(int id)
		{
			try
			{
				var book = await _bookService.GetBookById(id);
				return Ok(new
				{
					success = true,
					data = book,
				});
			}catch (Exception err)
			{
				return BadRequest(new
				{
					success = false,
					message = err.Message
				});
			}
		}

		[HttpPatch("{id}")]
		public async Task<IActionResult> UpdateBook(int id, [FromBody] UpdateBookDTO updateBokkDTO)
		{
			try
			{
				var book = await _bookService.UpdateBook(id, updateBokkDTO);
				return Ok(new
				{
					success = true,
					messasge = "book updated successfully",
					data = book
				});
			}catch(Exception err)
			{
				return BadRequest(new
				{
					success = false,
					message = err.Message
				});
			}
		}

		[HttpGet("search")]
		public async Task<IActionResult> SearchBooks([FromBody] string term)
		{
			try
			{
				var book = await _bookService.SearchBooks(term);
				return Ok(new
				{
					success = false,
					message = "book found successfully",
				});
			}catch (Exception err)
			{
				return BadRequest(new
				{
					success = false,
					message = err.Message
				});
			}
		}

   
    }
}
