namespace CrewTeamManagerV2.Models
{
    // The only three levels. Check for them by name rather than comparing with < or >. See "Access levels" in V2.0/readme.md.
    public enum AccessLevel
    {
        Visitor,
        User,
        Admin
    }

    /// <summary>
    /// Who a database context is acting for. CTMAppContext uses this to limit what can be read and written.
    /// </summary>
    public sealed record TeamAccess
    {
        // The default for a new context: reads return nothing and writes are refused
        public static readonly TeamAccess None = new();

        // Only for the app's own work, such as seeding and checking a login. Never use it to serve a page.
        public static readonly TeamAccess Unrestricted = new() { IsUnrestricted = true };

        public bool IsUnrestricted { get; private init; }
        public AccessLevel? Level { get; private init; }
        public int TeamId { get; private init; }
        public int? UserId { get; private init; }

        public static TeamAccess For(User? user, Team team) => new()
        {
            Level = LevelOf(user),
            TeamId = team.Id,
            UserId = user?.Id
        };

        // Team admins are stored as coaches
        public static AccessLevel LevelOf(User? user) => user switch
        {
            Coach => AccessLevel.Admin,
            Athlete => AccessLevel.User,
            _ => AccessLevel.Visitor
        };
    }
}
