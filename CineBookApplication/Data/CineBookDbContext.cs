using CineBookApplication.Models;
using Microsoft.EntityFrameworkCore;

namespace CineBookApplication.Data
{
    public class CineBookDbContext : DbContext
    {
       public CineBookDbContext(DbContextOptions<CineBookDbContext> options) 
            : base(options) 
        { 
        }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Theater> Theaters { get; set; }
        public DbSet<Schedule> Schedules { get; set; }
        public DbSet<Seat> Seats { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<BookingSeat> BookingSeats { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                      .HasIndex(u => u.Email)
                      .IsUnique();


            modelBuilder.Entity<Booking>()
                      .Property(b => b.Status)
                      .HasConversion<string>();

            modelBuilder.Entity<Schedule>()
                      .HasOne(s => s.Theater)
                      .WithMany(t => t.Schedules)
                      .HasForeignKey(s => s.TheaterId);

            modelBuilder.Entity<Schedule>()
                      .HasOne(s => s.Movie)
                      .WithMany(m => m.Schedules)
                      .HasForeignKey(s => s.MovieId);

            modelBuilder.Entity<Seat>()
                      .HasOne(sr => sr.Schedule)
                      .WithMany(s => s.Seats)
                      .HasForeignKey(sr => sr.ScheduleId);

            modelBuilder.Entity<Booking>()
                      .HasOne(a => a.Schedule)
                      .WithMany(s => s.Bookings)
                      .HasForeignKey(a => a.ScheduleId)
                      .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                      .HasOne(c => c.User)
                      .WithMany(p => p.Bookings)
                      .HasForeignKey(c => c.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

            //Pivot many to many

            modelBuilder.Entity<BookingSeat>()
                       .HasOne(bs => bs.Booking)
                       .WithMany(s => s.BookingSeats)
                       .HasForeignKey(bs => bs.BookingId);

            modelBuilder.Entity<BookingSeat>()
                       .HasOne(bs => bs.Seat)
                       .WithMany(s => s.BookingSeats)
                       .HasForeignKey(bs => bs.SeatId);
        }
    }
}
