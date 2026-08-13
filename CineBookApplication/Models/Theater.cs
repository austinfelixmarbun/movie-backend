using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CineBookApplication.Models
{
    [Table("THEATER")]
    public class Theater
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [Column("THEATER_NAME")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Column("LOCATION")]
        [MaxLength(255)]
        public string Location { get; set; } = string.Empty;

        public ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
    }
}
