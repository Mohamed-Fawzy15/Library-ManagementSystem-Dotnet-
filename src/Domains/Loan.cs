namespace library_managemnet_system.src.Domains
{
    public class Loan
    {
        public int Id { get; set; }
        
        public int UserId { get; set; }
        public int BookId { get; set; }
        
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; } // Nullable because book might not be returned yet
        public string Status { get; set; } // e.g., "Active", "Returned", "Overdue"
        
        public User User { get; set; }
        public Book Book { get; set; }
    }
}
