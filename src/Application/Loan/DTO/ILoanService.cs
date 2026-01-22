namespace library_managemnet_system.src.Application.Loan.DTO
{
    public interface ILoanService
    {

        Task<LoanResponseDTO> BorrowBook(BorrowBookDto borrowBookDto);
        Task<LoanResponseDTO> ReturnBook(int id);
        Task<List<LoanResponseDTO>> GetUserLoans(int userId);
		Task<List<LoanResponseDTO>> GetAllLoans();
		Task<List<LoanResponseDTO>> GetActiveLoans();
		Task<List<LoanResponseDTO>> GetOverdueLoans();

	}
}
