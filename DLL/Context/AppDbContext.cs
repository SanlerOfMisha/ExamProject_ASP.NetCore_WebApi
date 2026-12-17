using Microsoft.EntityFrameworkCore;
using Domain.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Domain.Enums;

namespace DLL.Context
{
    public class AppDbContext  : IdentityDbContext<User>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {
            
        }

        //public DbSet<Book> Books { get; set; }
        //public DbSet<Author> Author { get; set; } 
        public DbSet<Movie> Movies { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<MovieComment> MovieComments { get; set; }
        public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; }
        public DbSet<UserSubscription> UserSubscriptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<User>().Property(u => u.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            modelBuilder.Entity<MovieComment>()
                .HasOne(mc => mc.Movie)
                .WithMany(m => m.MovieComments)
                .HasForeignKey(mc => mc.MovieId);

            modelBuilder.Entity<MovieComment>()
                .HasOne(mc => mc.User)
                .WithMany(u => u.MovieComments)
                .HasForeignKey(mc => mc.UserId);

            modelBuilder.Entity<Movie>()
                .HasMany(m => m.Users)
                .WithMany(u => u.OldMovies);

            modelBuilder.Entity<RefreshToken>()
                .HasIndex(x => x.TokenHash)
                .IsUnique();

            modelBuilder.Entity<UserSubscription>()
                .HasOne(us => us.User)
                .WithOne(u => u.Subscription)
                .HasForeignKey<UserSubscription>(us => us.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserSubscription>()
                .HasOne(us => us.SubscriptionPlan)
                .WithMany(sp => sp.Subscriptions)
                .HasForeignKey(us => us.SubscriptionPlanId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<SubscriptionPlan>().HasData( // we add those plans as a default
                new SubscriptionPlan
                {
                    Id = 1,
                    Name = "Free",
                    Description = "Access to free movies.",
                    Level = SubscriptionLevel.Free,
                    Price = 0,
                    DurationDays = 0
                },
                new SubscriptionPlan
                {
                    Id = 2,
                    Name = "Standard",
                    Description = "Access to free and standard movies.",
                    Level = SubscriptionLevel.Standard,
                    Price = 99m,
                    DurationDays = 30
                },
                new SubscriptionPlan
                {
                    Id = 3,
                    Name = "Premium",
                    Description = "Access to all available movies.",
                    Level = SubscriptionLevel.Premium,
                    Price = 199m,
                    DurationDays = 30
                }
            );
        }

    }

    
}
