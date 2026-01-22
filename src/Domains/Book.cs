namespace library_managemnet_system.src.Domains
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public bool IsBorrowed { get; set; }
        public int YearPublished { get; set; }
        public int AvailableCopies { get; set; }
        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
	}
}
