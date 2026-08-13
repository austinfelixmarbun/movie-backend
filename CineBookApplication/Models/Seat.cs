using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CineBookApplication.Models
{
    [Table("SEAT")]
    public class Seat
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [Column("SCHEDULE_ID")]
        [ForeignKey(nameof(Schedule))]
        public long ScheduleId { get; set; }
        public Schedule? Schedule { get; set; }

        [Required]
        [Column("SEAT_NUMBER")]
        public string SeatNumber { get; set; }

        [Required]
        [Column("IS_AVAILABLE")]
        public bool isAvailable { get; set; } = true;

        public ICollection<BookingSeat> BookingSeats { get; set; } = new List<BookingSeat>();

    }
}
