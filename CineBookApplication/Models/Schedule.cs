using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CineBookApplication.Models
{
    [Table("SCHEDULE")]
    public class Schedule
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [Column("MOVIE_ID")]
        [ForeignKey(nameof(Movie))]
        public long MovieId { get; set; }
        public Movie? Movie { get; set; }

        [Required]
        [Column("THEATER_ID")]
        [ForeignKey(nameof(Theater))]
        public long TheaterId { get; set; }
        public Theater? Theater { get; set; }

        [Required]
        [Column("START_TIME")]
        public DateTime StartTime { get; set; }

        [Required]
        [Column("PRICE", TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public ICollection<Seat> Seats { get; set; } = new List<Seat>();


    }
}
