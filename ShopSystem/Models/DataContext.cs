using Microsoft.EntityFrameworkCore;

namespace ShopSystem.Models
{
    public class DataContext : DbContext
    {
        public DataContext() { }
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }
   
    protected override void  OnConfiguring(DbContextOptionsBuilder optionsBuilder) {

            if (!optionsBuilder.IsConfigured)
            {
                
                optionsBuilder.UseSqlServer("Data Source=ANDISHEH\\SQL2025;Initial Catalog=ShopSystem;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");
                    

            }
        
        }
        public DbSet<Persons> Persons { get; set; }
        public DbSet<Transaction>transactions { get; set; }
        public DbSet<Products> products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Persons>().ToTable("Persons");
            modelBuilder.Entity<Products>().ToTable("Products");
            modelBuilder.Entity<Transaction>().ToTable("Transactions");
            modelBuilder.Entity<Transaction>().HasOne(a => a.Persons)
                 .WithMany(p => p.transactions).HasForeignKey(p => p.PersonId).OnDelete(DeleteBehavior.Cascade);
     modelBuilder.Entity<Transaction>().HasOne(a=>a.Products).WithMany(p=>p.Transactions)
                .HasForeignKey(p=>p.productId).OnDelete(DeleteBehavior.Cascade);
        
        
        
        
        }
    
    
    }
}
