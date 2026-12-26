using CrewTeamManagerV2.Data;
using CrewTeamManagerV2.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CrewTeamManagerV2.Services
{
    public class AuthenticationService
    {
        private readonly IDbContextFactory<CTMAppContext> contextFactory;
        private readonly IPasswordHasher<User> passwordHasher;

        public AuthenticationService(IDbContextFactory<CTMAppContext> contextFactory, IPasswordHasher<User> passwordHasher)
        {
            this.contextFactory = contextFactory;
            this.passwordHasher = passwordHasher;
        }

        // Visitors pick a team without logging in
        public async Task<List<Team>> GetTeamsAsync()
        {
            await using var context = await contextFactory.CreateDbContextAsync();
            context.Access = TeamAccess.Unrestricted;

            return await context.Teams.OrderBy(team => team.Name).ToListAsync();
        }

        public async Task<(User User, Team Team)?> LoginAsync(string username, string password)
        {
            await using var context = await contextFactory.CreateDbContextAsync();
            context.Access = TeamAccess.Unrestricted;

            var normalizedUsername = username.Trim();
            var user = await context.Athletes
                .Cast<User>()
                .FirstOrDefaultAsync(candidate => candidate.EmailAddress == normalizedUsername);

            user ??= await context.Coaches
                .Cast<User>()
                .FirstOrDefaultAsync(candidate => candidate.EmailAddress == normalizedUsername);

            if (user is null || string.IsNullOrEmpty(user.PasswordHash))
                return null;

            var verificationResult = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
            if (verificationResult == PasswordVerificationResult.Failed || user.TeamId is null)
                return null;

            var team = await context.Teams.FirstOrDefaultAsync(candidate => candidate.Id == user.TeamId.Value);
            return team is null ? null : (user, team);
        }
    }
}
