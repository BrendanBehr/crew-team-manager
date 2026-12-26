using CrewTeamManagerV2.Models;

namespace CrewTeamManagerV2.Services
{
    public class UserSession
    {
        private readonly object _lock = new object();
        private User? _user;
        private Team? _team;

        public User? User
        {
            get
            {
                lock (_lock)
                {
                    return _user;
                }
            }
        }

        public Team? Team
        {
            get
            {
                lock (_lock)
                {
                    return _team;
                }
            }
        }

        public bool IsAuthenticated
        {
            get
            {
                lock (_lock)
                {
                    return _user is not null && _team is not null;
                }
            }
        }

        public AccessLevel Level => TeamAccess.LevelOf(User);

        public event Action? Changed;

        public void SignIn(User user, Team team)
        {
            lock (_lock)
            {
                _user = user;
                _team = team;
            }
            Changed?.Invoke();
        }

        // Read-only access to one team without an account
        public void Visit(Team team)
        {
            lock (_lock)
            {
                _user = null;
                _team = team;
            }
            Changed?.Invoke();
        }

        public void SignOut()
        {
            lock (_lock)
            {
                _user = null;
                _team = null;
            }
            Changed?.Invoke();
        }
    }
}
