namespace library_managemnet_system.src.Domains
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } // e.g., "Member", "Librarian"        
        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
	}
}
