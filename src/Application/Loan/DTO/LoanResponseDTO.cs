namespace library_managemnet_system.src.Application.Loan.DTO
{
    public class LoanResponseDTO
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public int BookId { get; set; }
        public string BookTitle { get; set; }
		public DateTime LoanDate { get; set; }
		public DateTime? ReturnDate { get; set; }
		public string Status { get; set; }
	}
}
