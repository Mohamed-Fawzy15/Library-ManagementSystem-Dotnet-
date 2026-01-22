using library_managemnet_system.src.Application.Loan.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace library_managemnet_system.src.API
{
	[ApiController]
	[Route("api/[controller]")]
	public class LoanController : ControllerBase
    {

		private readonly ILoanService _loanService;

		public LoanController(ILoanService loanService)
		{
			_loanService = loanService;
		}


		[HttpPost]
		public async Task<IActionResult> BorrowBook([FromBody] BorrowBookDto borrowBookDto)
		{
			try
			{
				var loan = await _loanService.BorrowBook(borrowBookDto);
				return Ok(new
				{
					success = true,
					message = "Book Borrowed Successfully",
					data = loan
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

		[HttpPost("return/{loanId}")]
		public async Task<IActionResult> ReturnBook(int loanId)
		{
			try
			{
				var result = await _loanService.ReturnBook(loanId);
				return Ok(new
				{
					success = true,
					message = "Book Returned Successfully",
					data = result
				});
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

		[HttpGet("user/{userId}")]
		public async Task<IActionResult> GetUserLoans(int userId)
		{
			try
			{
				var result = await _loanService.GetUserLoans(userId);
				return Ok(new { success = true, data = result });
			}
			catch (Exception ex)
			{
				return BadRequest(new { success = false, message = ex.Message });
			}
		}
		// GET: api/loan
		[HttpGet]
		[Authorize(Roles = "Librarian")] // Only librarians can see all loans
		public async Task<IActionResult> GetAllLoans()
		{
			try
			{
				var result = await _loanService.GetAllLoans();
				return Ok(new { success = true, data = result });
			}
			catch (Exception ex)
			{
				return BadRequest(new { success = false, message = ex.Message });
			}
		}
		// GET: api/loan/active
		[HttpGet("active")]
		[Authorize(Roles = "Librarian")]
		public async Task<IActionResult> GetActiveLoans()
		{
			try
			{
				var result = await _loanService.GetActiveLoans();
				return Ok(new { success = true, data = result });
			}
			catch (Exception ex)
			{
				return BadRequest(new { success = false, message = ex.Message });
			}
		}
		// GET: api/loan/overdue
		[HttpGet("overdue")]
		[Authorize(Roles = "Librarian")]
		public async Task<IActionResult> GetOverdueLoans()
		{
			try
			{
				var result = await _loanService.GetOverdueLoans();
				return Ok(new { success = true, data = result });
			}
			catch (Exception ex)
			{
				return BadRequest(new { success = false, message = ex.Message });
			}
		}

	}
}
