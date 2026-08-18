using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CineBookApplication.Models
{
    [Table("MOVIE")]
    public class Movie
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [Column("TITLE")]
        [MaxLength(255)]
        public string Title { get; set; } = string.Empty;

        [Column("DESCRIPTION")]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Column("DURATION")]
        public int Duration { get; set; }

        public ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
    }
}
