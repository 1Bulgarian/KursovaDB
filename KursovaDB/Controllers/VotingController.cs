using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KursovaDB.Data;
using KursovaDB.Models;
using KursovaDB.Models.DTOs;

namespace KursovaDB.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VotingController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<VotingController> _logger;

        public VotingController(ApplicationDbContext context, ILogger<VotingController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Gets all active voting options (GET endpoint for easier access)
        /// </summary>
        [HttpGet("options")]
        public async Task<ActionResult<List<VotingOptionDto>>> GetVotingOptions()
        {
            try
            {
                var votingOptions = await _context.VotingOptions
                    .Where(vo => vo.IsActive)
                    .Select(vo => new VotingOptionDto
                    {
                        Id = vo.Id,
                        Title = vo.Title,
                        Description = vo.Description
                    })
                    .ToListAsync();

                return Ok(votingOptions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting voting options");
                return StatusCode(500, new { error = "An error occurred while getting voting options" });
            }
        }

        /// <summary>
        /// Checks if a voter has voted and returns available voting options
        /// </summary>
        [HttpPost("check-status")]
        public async Task<ActionResult<VotingStatusResponse>> CheckVotingStatus([FromBody] VotingRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.HashedEGN))
            {
                return BadRequest(new { error = "HashedEGN is required" });
            }

            // Validate SHA256 hash format (64 hex characters)
            if (request.HashedEGN.Length != 64 || !System.Text.RegularExpressions.Regex.IsMatch(request.HashedEGN, @"^[0-9a-fA-F]+$"))
            {
                return BadRequest(new { error = "Invalid SHA256 hash format" });
            }

            try
            {
                // Find or create voter
                var voter = await _context.Voters
                    .FirstOrDefaultAsync(v => v.HashedEGN == request.HashedEGN);

                bool hasVoted = false;
                if (voter != null)
                {
                    // Check if this voter has cast any votes
                    hasVoted = await _context.Votes
                        .AnyAsync(v => v.VoterId == voter.Id);
                }

                // Get all active voting options
                var votingOptions = await _context.VotingOptions
                    .Where(vo => vo.IsActive)
                    .Select(vo => new VotingOptionDto
                    {
                        Id = vo.Id,
                        Title = vo.Title,
                        Description = vo.Description
                    })
                    .ToListAsync();

                return Ok(new VotingStatusResponse
                {
                    HasVoted = hasVoted,
                    VotingOptions = votingOptions
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking voting status for HashedEGN: {HashedEGN}", request.HashedEGN);
                return StatusCode(500, new { error = "An error occurred while checking voting status" });
            }
        }

        /// <summary>
        /// Submits a vote for a specific voting option
        /// </summary>
        [HttpPost("submit")]
        public async Task<ActionResult<VoteResponse>> SubmitVote([FromBody] SubmitVoteRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.HashedEGN))
            {
                return BadRequest(new VoteResponse
                {
                    Success = false,
                    Message = "HashedEGN is required"
                });
            }

            // Validate SHA256 hash format
            if (request.HashedEGN.Length != 64 || !System.Text.RegularExpressions.Regex.IsMatch(request.HashedEGN, @"^[0-9a-fA-F]+$"))
            {
                return BadRequest(new VoteResponse
                {
                    Success = false,
                    Message = "Invalid SHA256 hash format"
                });
            }

            if (request.VotingOptionId <= 0)
            {
                return BadRequest(new VoteResponse
                {
                    Success = false,
                    Message = "Valid VotingOptionId is required"
                });
            }

            try
            {
                // Verify voting option exists and is active
                var votingOption = await _context.VotingOptions
                    .FirstOrDefaultAsync(vo => vo.Id == request.VotingOptionId && vo.IsActive);

                if (votingOption == null)
                {
                    return BadRequest(new VoteResponse
                    {
                        Success = false,
                        Message = "Voting option not found or inactive"
                    });
                }

                // Find or create voter
                var voter = await _context.Voters
                    .FirstOrDefaultAsync(v => v.HashedEGN == request.HashedEGN);

                if (voter == null)
                {
                    voter = new Voter
                    {
                        HashedEGN = request.HashedEGN,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Voters.Add(voter);
                    await _context.SaveChangesAsync();
                }

                // Check if voter has already voted for this option
                var existingVote = await _context.Votes
                    .FirstOrDefaultAsync(v => v.VoterId == voter.Id && v.VotingOptionId == request.VotingOptionId);

                if (existingVote != null)
                {
                    return BadRequest(new VoteResponse
                    {
                        Success = false,
                        Message = "You have already voted for this option"
                    });
                }

                // Create new vote
                var vote = new Vote
                {
                    VoterId = voter.Id,
                    VotingOptionId = request.VotingOptionId,
                    VotedAt = DateTime.UtcNow
                };

                _context.Votes.Add(vote);
                await _context.SaveChangesAsync();

                return Ok(new VoteResponse
                {
                    Success = true,
                    Message = "Vote submitted successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting vote for HashedEGN: {HashedEGN}, VotingOptionId: {VotingOptionId}", 
                    request.HashedEGN, request.VotingOptionId);
                return StatusCode(500, new VoteResponse
                {
                    Success = false,
                    Message = "An error occurred while submitting the vote"
                });
            }
        }
    }
}

