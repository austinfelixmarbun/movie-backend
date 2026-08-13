using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CineBookApplication.Models
{
    [Table("BOOKING_SEAT")]
    public class BookingSeat
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [Column("BOOKING_ID")]
        [ForeignKey(nameof(Booking))]
        public long BookingId { get; set; }
        public Booking? Booking { get; set; }

        [Required]
        [Column("SEAT_ID")]
        [ForeignKey(nameof(Seat))]
        public long SeatId { get; set; }
        public Seat? Seat { get; set; }

    }
}
