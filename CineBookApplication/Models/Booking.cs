using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CineBookApplication.Models
{
    [Table("BOOKING")]
    public class Booking
    {
        [Key]
        public long Id { get; set; }

        
        [Required]
        [Column("USER_ID")]
        [ForeignKey(nameof(User))]
        public long UserId { get; set; }
        public User? User { get; set; }

        [Required]
        [Column("SCHEDULE_ID")]
        [ForeignKey(nameof(Schedule))]
        public long ScheduleId { get; set; }
        public Schedule? Schedule { get; set; }

        [Required]
        [Column("TOTAL_TICKETS")]
        public int TotalTickets { get; set; }


        [Required]
        [Column("TOTAL_PRICE", TypeName = "decimal(10,2)")]
        public decimal TotalPrice { get; set; }

        [Required]
        [Column("STATUS")]
        public BookingStatus Status { get; set; } = BookingStatus.PENDING;

        public ICollection<BookingSeat> BookingSeats { get; set; } = new List<BookingSeat>();
    }
}
