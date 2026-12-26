using CrewTeamManagerV2.Data;
using CrewTeamManagerV2.Models;
using Microsoft.EntityFrameworkCore;

namespace CrewTeamManagerV2.Services
{
    /// <summary>
    /// Opens database contexts limited to the current session's team and access level.
    /// Pages should use this instead of IDbContextFactory.
    /// </summary>
    public class TeamDataAccess
    {
        private readonly IDbContextFactory<CTMAppContext> contextFactory;
        private readonly UserSession userSession;

        public TeamDataAccess(IDbContextFactory<CTMAppContext> contextFactory, UserSession userSession)
        {
            this.contextFactory = contextFactory;
            this.userSession = userSession;
        }

        /// <summary>
        /// Returns null when no team is selected, or when the user is no longer on the team, in which case they are signed out.
        /// The caller disposes the context.
        /// </summary>
        public async Task<CTMAppContext?> OpenAsync()
        {
            var user = userSession.User;
            var team = userSession.Team;
            if (team is null)
                return null;

            var context = await contextFactory.CreateDbContextAsync();
            context.Access = TeamAccess.For(user, team);

            // Athlete and coach ids overlap, so only look in the table the user came from
            var hasAccess = user switch
            {
                Coach => await context.Coaches.AnyAsync(coach => coach.Id == user.Id),
                Athlete => await context.Athletes.AnyAsync(athlete => athlete.Id == user.Id),
                _ => await context.Teams.AnyAsync()
            };

            if (hasAccess)
                return context;

            await context.DisposeAsync();
            userSession.SignOut();
            return null;
        }
    }
}
