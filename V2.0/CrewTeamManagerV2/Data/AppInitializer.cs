using CrewTeamManagerV2.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Storage;

namespace CrewTeamManagerV2.Data
{
    public class AppInitializer
    {
        public static void Initialize(CTMAppContext context)
        {
            context.Access = TeamAccess.Unrestricted;
            context.Database.EnsureCreated();

            // Only initialize if no data exists
            if (context.Teams.Any() || context.Athletes.Any() || context.Coaches.Any())
            {
                return;
            }

            AddAC(context);
        }

        private static void AddAC(CTMAppContext context)
        {
            var team = new Team
            {
                Name = "NYAC",
                PostalCode = "10001",
                Country = "USA",
                StreetAddress = "123 Shore Rd",
                City = "New York",
                State = "NY",
                Color = "RED",
                Logo = "Winged Foot",
            };

            context.Teams.Add(team);
            context.SaveChanges();


            var oars = new List<Oar>
            {
                new Oar { Name = "Oar 1" , BladeColor = "RED", HandleType = "Suede", Length = 371},
                new Oar { Name = "Oar 2", BladeColor = "RED", HandleType = "Suede", Length = 371},
                new Oar { Name = "Oar 3", BladeColor = "RED", HandleType = "Suede", Length = 371},
                new Oar { Name = "Oar 4", BladeColor = "RED", HandleType = "Suede", Length = 371},
                new Oar { Name = "Oar 5", BladeColor = "RED", HandleType = "Rubber", Length = 281},
                new Oar { Name = "Oar 6", BladeColor = "RED", HandleType = "Rubber", Length = 281},
                new Oar { Name = "Oar 7", BladeColor = "RED", HandleType = "Rubber", Length = 281},
                new Oar { Name = "Oar 8", BladeColor = "RED", HandleType = "Rubber", Length = 281},
            };

            var users = new List<User>
            {
                new Athlete { EmailAddress = "ac@example.com", FirstName = "John", LastName = "Doe", Side = Side.Port, ErgScoreSeconds = 365.8f },
                new Athlete { EmailAddress = "a2@nyac.org", FirstName = "Jane", LastName = "Smith", Side = Side.Starboard, ErgScoreSeconds = 375.2f },
                new Athlete { EmailAddress = "a3@nyac.org", FirstName = "Bob", LastName = "Johnson", Side = Side.Sculling, ErgScoreSeconds = 376.3f },
                new Athlete { EmailAddress = "a4@nyac.org", FirstName = "Alice", LastName = "Williams", Side = Side.Sculling, ErgScoreSeconds = 384.4f },
                new Coach { EmailAddress = "coach@nyac.org", FirstName = "Mike", LastName = "Brown" },
                new Athlete { EmailAddress = "cox@nyac.org", FirstName = "Sarah", LastName = "Davis", Side = Side.Cox },
            };
            var passwordHasher = new PasswordHasher<User>();

            var admin = new Coach
            {
                EmailAddress = "admin@nyac.org",
                FirstName = "Team",
                LastName = "Admin"
            };

            users.Add(admin);

            var boats = new List<Boat>
            {
                new Boat { Name = "Boat 1", Type = BoatType.Sweep, Size = 4, BoatId = Guid.NewGuid(), Manufacturer = "Vespo",  Rig = Rigging.Starboard },
                new Boat { Name = "Boat 2", Type = BoatType.Scull, Size = 4, BoatId = Guid.NewGuid(), Manufacturer = "Filippi" },
                new Boat { Name = "Boat 3", Type = BoatType.Scull, Size = 2, BoatId = Guid.NewGuid(), Manufacturer = "Filippi" },
            };

            var ergs = new List<Erg>
            {
                new Erg { Location = "Erg 1", Condition = Condition.Average, Model = ErgModel.C2Row, Number = 1 },
                new Erg { Location = "Erg 2", Condition = Condition.AboveAverage, Model = ErgModel.C2Bike, Number = 2 },
                new Erg { Location = "Erg 3", Condition = Condition.Average, Model = ErgModel.RP3, Number = 3 },
            };

            var riggers = new List<Rigger>
            {
                new Rigger { BoatId = boats[0].BoatId, Type = RiggerType.Wing, Style = Style.Sweep, Mounted = Mount.Bow },
                new Rigger { BoatId = boats[0].BoatId, Type = RiggerType.Wing, Style = Style.Sweep, Mounted = Mount.Bow },
                new Rigger { BoatId = boats[0].BoatId, Type = RiggerType.Wing, Style = Style.Sweep, Mounted = Mount.Bow },
                new Rigger { BoatId = boats[0].BoatId, Type = RiggerType.Wing, Style = Style.Sweep, Mounted = Mount.Bow },
                new Rigger { BoatId = boats[1].BoatId, Type = RiggerType.Euro, Style = Style.Scull, Mounted = Mount.Side },
                new Rigger { BoatId = boats[2].BoatId, Type = RiggerType.Wing, Style = Style.Scull, Mounted = Mount.Stern },
            };

            var crews = new List<Crew>
            {
                new Crew { Shell = boats[0], Athletes = new List<Athlete> { (Athlete)users[0], (Athlete)users[1], (Athlete)users[2], (Athlete)users[3] }, Coxswain = (Athlete)users[5], Oars = oars.Take(4).ToList() },
                new Crew { Shell = boats[1], Athletes = new List<Athlete> { (Athlete)users[0], (Athlete)users[1], (Athlete)users[2], (Athlete)users[3] }, Coxswain = (Athlete)users[5], Oars = oars.Skip(4).ToList() },
                new Crew { Shell = boats[2], Athletes = new List<Athlete> { (Athlete)users[0], (Athlete)users[1] }, Oars = oars.Skip(4).Take(2).ToList() },
            };

            // Everything seeded here belongs to the team; team pages filter on TeamId
            users.ForEach(u => u.TeamId = team.Id);
            oars.ForEach(o => o.TeamId = team.Id);
            boats.ForEach(b => b.TeamId = team.Id);
            ergs.ForEach(e => e.TeamId = team.Id);

            context.Athletes.AddRange(users.Where(u => u is Athlete).Select(u => (Athlete)u));
            context.Coaches.AddRange(users.Where(u => u is Coach).Select(u => (Coach)u));
            context.Oars.AddRange(oars);
            context.Boats.AddRange(boats);
            context.Ergs.AddRange(ergs);
            context.SaveChanges();
        }
    }
}
