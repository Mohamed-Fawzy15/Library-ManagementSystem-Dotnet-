using Microsoft.EntityFrameworkCore;
using library_managemnet_system.src.Domains;

namespace library_managemnet_system.src.Data
{
    public class LibraryDbContext : DbContext
    {

        // this is constructor for the context
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
		public DbSet<User> Users { get; set; }
		public DbSet<Loan> Loans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // configuration for book entity
            modelBuilder.Entity<Book>(entity =>
            {
                entity.HasKey(b => b.Id);
                entity.Property(b => b.Title).IsRequired().HasMaxLength(200);
				entity.Property(b => b.Author).IsRequired().HasMaxLength(100);
				entity.Property(b => b.YearPublished).IsRequired();
				entity.Property(b => b.AvailableCopies).IsRequired();
			});

            // configuration for use entity
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Name).IsRequired().HasMaxLength(100);
				entity.Property(u => u.Email).IsRequired().HasMaxLength(200);
				entity.HasIndex(u => u.Email).IsUnique();
				entity.Property(u => u.Password).IsRequired().HasMaxLength(255);
				entity.Property(u => u.Role).IsRequired().HasMaxLength(50);
			});

            modelBuilder.Entity<Loan>(entity =>
            {
                entity.HasKey(l => l.Id);
                entity.Property(l => l.LoanDate).IsRequired();
                entity.Property(l => l.Status).IsRequired().HasMaxLength(50);
                entity.HasOne(l => l.User).WithMany(u => u.Loans).HasForeignKey(l => l.UserId).OnDelete(DeleteBehavior.Restrict);
				entity.HasOne(l => l.Book).WithMany(b => b.Loans).HasForeignKey(l => l.BookId).OnDelete(DeleteBehavior.Restrict);
			});
        }


	}
}
