using BackendMachineCode.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace BackendMachineCode.DBContext
{
    public class UserContext : DbContext
    {
        public UserContext(DbContextOptions<UserContext> options) : base(options) { }

        public DbSet<User> User { get; set; }
        public DbSet<State> State { get; set; }
        public DbSet<City> City { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ===================== STATE =====================
            modelBuilder.Entity<State>(entity =>
            {
                entity.HasKey(s => s.Id);
                entity.Property(s => s.Name)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.HasMany(s => s.City)
                      .WithOne(c => c.State)
                      .HasForeignKey(c => c.StateId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ===================== CITY =====================
            modelBuilder.Entity<City>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Name)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.HasOne(c => c.State)
                      .WithMany(s => s.City)
                      .HasForeignKey(c => c.StateId);
            });

            // ===================== USER =====================
            var hobbiesConverter = new ValueConverter<List<string>, string>(
                v => string.Join(",", v), 
                v => string.IsNullOrEmpty(v) ? new List<string>() : v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
            );

            modelBuilder.Entity<User>(entity =>
            {
                

                entity.HasOne(u => u.State)
                      .WithMany()
                      .HasForeignKey(u => u.StateId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(u => u.City)
                      .WithMany()
                      .HasForeignKey(u => u.CityId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ===================== DATA SEEDING =====================
            var state1Id = Guid.NewGuid();
            var state2Id = Guid.NewGuid();
            var city1Id = Guid.NewGuid();
            var city2Id = Guid.NewGuid();
            var city3Id = Guid.NewGuid();

            modelBuilder.Entity<State>().HasData(
                new State { Id = state1Id, Name = "Delhi" },
                new State { Id = state2Id, Name = "Uttar Pradesh" }
            );

            modelBuilder.Entity<City>().HasData(
                new City { Id = city1Id, Name = "New Delhi", StateId = state1Id },
                new City { Id = city2Id, Name = "Noida", StateId = state2Id },
                new City { Id = city3Id, Name = "Lucknow", StateId = state2Id }
            );

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = Guid.NewGuid(),
                    Name = "John Doe",
                    Gender = "Male",
                    DateOfBirth = new DateTime(1990, 1, 1),
                    Email = "john@example.com",
                    Mobile = "9999999999",
                    Phone = "0112345678",
                    StateId = state1Id,
                    CityId = city1Id,
                    Hobbies = new List<string> { "Reading", "Traveling" }, // Will be stored as "Reading,Traveling"
                    PhotoPath = null,
                    AgreeTerms = true
                }
            );
        }
    }
}
