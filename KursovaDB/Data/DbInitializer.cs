using KursovaDB.Models;

namespace KursovaDB.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            // Ensure database is created
            context.Database.EnsureCreated();

            // Check if voting options already exist
            if (context.VotingOptions.Any())
            {
                return; // Database has been seeded
            }

            // Seed initial voting options
            var votingOptions = new VotingOption[]
            {
                new VotingOption
                {
                    Title = "Option 1",
                    Description = "First voting option",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new VotingOption
                {
                    Title = "Option 2",
                    Description = "Second voting option",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new VotingOption
                {
                    Title = "Option 3",
                    Description = "Third voting option",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            };

            context.VotingOptions.AddRange(votingOptions);
            context.SaveChanges();
        }
    }
}

