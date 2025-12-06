using System.ComponentModel.DataAnnotations;

namespace KursovaDB.Models
{
    public class Voter
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(64)] // SHA256 produces 64 character hex string
        public string HashedEGN { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public virtual ICollection<Vote> Votes { get; set; } = new List<Vote>();
    }
}

