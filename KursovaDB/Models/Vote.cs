using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KursovaDB.Models
{
    public class Vote
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int VoterId { get; set; }

        [Required]
        public int VotingOptionId { get; set; }

        public DateTime VotedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey(nameof(VoterId))]
        public virtual Voter Voter { get; set; } = null!;

        [ForeignKey(nameof(VotingOptionId))]
        public virtual VotingOption VotingOption { get; set; } = null!;
    }
}

