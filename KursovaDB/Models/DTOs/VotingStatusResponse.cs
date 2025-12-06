namespace KursovaDB.Models.DTOs
{
    public class VotingStatusResponse
    {
        public bool HasVoted { get; set; }
        public List<VotingOptionDto> VotingOptions { get; set; } = new List<VotingOptionDto>();
    }

    public class VotingOptionDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}

