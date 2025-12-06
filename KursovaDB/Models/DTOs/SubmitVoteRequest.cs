namespace KursovaDB.Models.DTOs
{
    public class SubmitVoteRequest
    {
        public string HashedEGN { get; set; } = string.Empty;
        public int VotingOptionId { get; set; }
    }
}

