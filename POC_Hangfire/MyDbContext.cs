using Microsoft.EntityFrameworkCore;

namespace POC_Hangfire
{
    public class MyDbContext: DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options)
        {
        }
        // Define your DbSets here, e.g.:
        public DbSet<MyEntity> MyEntities { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configure your entities here if needed
            modelBuilder.Entity<MyEntity>()
                .ToTable("MyEntities")
                .HasKey(x => x.Id);
        }
    }

    public class MyEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        // Add other properties as needed
    }
}
