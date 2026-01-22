using library_managemnet_system.src.Application.Loan.DTO;
using library_managemnet_system.src.Data;
using Microsoft.EntityFrameworkCore;

namespace library_managemnet_system.src.Application.Loan
{
    public class LoanService: ILoanService
    {

        private readonly LibraryDbContext _context;

        public LoanService(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<LoanResponseDTO> BorrowBook(BorrowBookDto data)
        {
            var user = await _context.Users.FindAsync(data.UserId);

            if(user == null)
            {
                throw new Exception("User not found need to refister");
            }

            var book = await _context.Books.FindAsync(data.BookId);

            if(book == null)
            {
                throw new Exception("Book Not Found");
            }

            if (book.AvailableCopies == 0)
            {
                throw new Exception("There is no copies for this book right now");
            }

            var existingLoan = await _context.Loans.FirstOrDefaultAsync(l => l.UserId == data.UserId 
            && l.BookId == data.BookId && l.Status == "Active");

            if(existingLoan != null)
            {
                throw new Exception("I are alreday loan this book");
            }

            var loan = new library_managemnet_system.src.Domains.Loan
            {
                UserId = data.UserId,
                BookId = data.BookId,
                LoanDate = DateTime.UtcNow,
                Status = "Active",
            };

		     _context.Loans.Add(loan);
            book.AvailableCopies--;
            if(book.AvailableCopies == 0)
            {
                book.IsBorrowed = true;
            }
            await _context.SaveChangesAsync();

            return new LoanResponseDTO
            {
                Id = loan.Id,
                UserId = loan.UserId,
                UserName = user.Name,
                BookId = loan.BookId,
                BookTitle = book.Title,
                LoanDate = loan.LoanDate,
                ReturnDate = loan.ReturnDate,
                Status = loan.Status
            };

        }

        public async Task<LoanResponseDTO> ReturnBook(int id)
        {
            var loan = await _context.Loans.
                Include(l => l.User).
                Include(l => l.Book).
                FirstOrDefaultAsync(l => l.Id == id);

            if(loan == null)
            {
                throw new Exception("loan not found");
            }

            if(loan.Status == "Returned")
            {
                throw new Exception("the book is already returned");
            }

            loan.ReturnDate = DateTime.UtcNow;
            loan.Status = "Returned";

            loan.Book.AvailableCopies++;
            loan.Book.IsBorrowed = false;

            await _context.SaveChangesAsync();

			return new LoanResponseDTO
			{
				Id = loan.Id,
				UserId = loan.UserId,
				UserName = loan.User.Name,
				BookId = loan.BookId,
				BookTitle = loan.Book.Title,
				LoanDate = loan.LoanDate,
				ReturnDate = loan.ReturnDate,
				Status = loan.Status
			};
		}

        public async Task<List<LoanResponseDTO>> GetUserLoans(int userId)
        {
            var loans = await _context.Loans.Include(l => l.User)
				.Include(l => l.Book)
				.Where(l => l.UserId == userId)
				.ToListAsync();

            return loans.Select(loan => new LoanResponseDTO
            {
                Id = loan.Id,
                UserId = loan.UserId,
                UserName = loan.User.Name,
                BookId = loan.BookId,
                BookTitle = loan.Book.Title,
                LoanDate = loan.LoanDate,
                ReturnDate = loan.ReturnDate,
                Status = loan.Status
            }).ToList();
		}

		public async Task<List<LoanResponseDTO>> GetAllLoans()
		{
			var loans = await _context.Loans
				.Include(l => l.User)
				.Include(l => l.Book)
				.ToListAsync();
			return loans.Select(loan => new LoanResponseDTO
			{
				Id = loan.Id,
				UserId = loan.UserId,
				UserName = loan.User.Name,
				BookId = loan.BookId,
				BookTitle = loan.Book.Title,
				LoanDate = loan.LoanDate,
				ReturnDate = loan.ReturnDate,
				Status = loan.Status
			}).ToList();
		}
		public async Task<List<LoanResponseDTO>> GetActiveLoans()
		{
			var loans = await _context.Loans
				.Include(l => l.User)
				.Include(l => l.Book)
				.Where(l => l.Status == "Active")
				.ToListAsync();
			return loans.Select(loan => new LoanResponseDTO
			{
				Id = loan.Id,
				UserId = loan.UserId,
				UserName = loan.User.Name,
				BookId = loan.BookId,
				BookTitle = loan.Book.Title,
				LoanDate = loan.LoanDate,
				ReturnDate = loan.ReturnDate,
				Status = loan.Status
			}).ToList();
		}
		public async Task<List<LoanResponseDTO>> GetOverdueLoans()
		{
			var overdueDate = DateTime.UtcNow.AddDays(-14);
			var loans = await _context.Loans
				.Include(l => l.User)
				.Include(l => l.Book)
				.Where(l => l.Status == "Active" && l.LoanDate < overdueDate)
				.ToListAsync();
			return loans.Select(loan => new LoanResponseDTO
			{
				Id = loan.Id,
				UserId = loan.UserId,
				UserName = loan.User.Name,
				BookId = loan.BookId,
				BookTitle = loan.Book.Title,
				LoanDate = loan.LoanDate,
				ReturnDate = loan.ReturnDate,
				Status = "Overdue"
			}).ToList();
		}
	}
}
