using System.ComponentModel.DataAnnotations;

namespace KursovaDB.Models
{
    public class VotingOption
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public virtual ICollection<Vote> Votes { get; set; } = new List<Vote>();
    }
}

