using CrewTeamManagerV2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace CrewTeamManagerV2.Data
{
    // Enforces the access levels described in V2.0/readme.md for every query and save.
    // A new entity needs a query filter and a case in CanWriteAsync; without the case, saving it is refused.
    public partial class CTMAppContext
    {
        public TeamAccess Access { get; set; } = TeamAccess.None;

        // Query filters read these from the current context each time a query runs
        private bool IsUnrestricted => Access.IsUnrestricted;
        private bool IsMember => Access.Level is AccessLevel.Admin or AccessLevel.User;
        private int AccessTeamId => Access.TeamId;

        private void ConfigureReadAccess(ModelBuilder modelBuilder)
        {
            // All levels, visitors included
            modelBuilder.Entity<Team>().HasQueryFilter(team => IsUnrestricted || team.Id == AccessTeamId);
            modelBuilder.Entity<Athlete>().HasQueryFilter(athlete => IsUnrestricted || athlete.TeamId == AccessTeamId);

            // Team members only
            modelBuilder.Entity<Coach>().HasQueryFilter(coach => IsUnrestricted || (IsMember && coach.TeamId == AccessTeamId));
            modelBuilder.Entity<Boat>().HasQueryFilter(boat => IsUnrestricted || (IsMember && boat.TeamId == AccessTeamId));
            modelBuilder.Entity<Oar>().HasQueryFilter(oar => IsUnrestricted || (IsMember && oar.TeamId == AccessTeamId));
            modelBuilder.Entity<Erg>().HasQueryFilter(erg => IsUnrestricted || (IsMember && erg.TeamId == AccessTeamId));
            modelBuilder.Entity<Crew>().HasQueryFilter(crew => IsUnrestricted || (IsMember && crew.Shell.TeamId == AccessTeamId));

            // Riggers have no TeamId; they belong to the team that owns their boat
            modelBuilder.Entity<Rigger>().HasQueryFilter(rigger => IsUnrestricted ||
                (IsMember && rigger.BoatId != Guid.Empty && Boats.Any(boat => boat.BoatId == rigger.BoatId)));
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            if (!Access.IsUnrestricted)
                throw new InvalidOperationException("Use SaveChangesAsync, which checks the user's write access.");

            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            if (!Access.IsUnrestricted)
            {
                var changes = ChangeTracker.Entries()
                    .Where(entry => entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
                    .ToList();

                foreach (var entry in changes)
                {
                    if (!await CanWriteAsync(entry, cancellationToken))
                        throw new UnauthorizedAccessException($"You do not have permission to change this {entry.Metadata.ClrType.Name}.");
                }
            }

            return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        // The queries here go through the filters above, so finding a stored row proves it belongs to the team
        private async Task<bool> CanWriteAsync(EntityEntry entry, CancellationToken token)
        {
            var isNew = entry.State == EntityState.Added;
            var teamId = Access.TeamId;

            // Athletes can update their own record, but not move, add or delete it
            if (Access.Level == AccessLevel.User)
            {
                return entry.Entity is Athlete self
                    && entry.State == EntityState.Modified
                    && self.Id == Access.UserId
                    && self.TeamId == teamId
                    && await Athletes.AnyAsync(stored => stored.Id == self.Id, token);
            }

            if (Access.Level != AccessLevel.Admin)
                return false;

            return entry.Entity switch
            {
                Team team => entry.State == EntityState.Modified && team.Id == teamId,
                Athlete athlete => athlete.TeamId == teamId
                    && (isNew || await Athletes.AnyAsync(stored => stored.Id == athlete.Id, token)),
                Coach coach => coach.TeamId == teamId
                    && (isNew || await Coaches.AnyAsync(stored => stored.Id == coach.Id, token)),
                Boat boat => boat.TeamId == teamId
                    && (isNew || await Boats.AnyAsync(stored => stored.Id == boat.Id, token)),
                Oar oar => oar.TeamId == teamId
                    && (isNew || await Oars.AnyAsync(stored => stored.Id == oar.Id, token)),
                Erg erg => erg.TeamId == teamId
                    && (isNew || await Ergs.AnyAsync(stored => stored.Id == erg.Id, token)),
                Rigger rigger => await OwnsBoatAsync(rigger.BoatId, token)
                    && (isNew || await Riggers.AnyAsync(stored => stored.Id == rigger.Id, token)),
                Crew crew => HasTeamShell(entry, crew)
                    && (isNew || await Crews.AnyAsync(stored => stored.Id == crew.Id, token)),
                _ => false
            };
        }

        private async Task<bool> OwnsBoatAsync(Guid boatId, CancellationToken token)
        {
            if (boatId == Guid.Empty)
                return false;

            // The boat may be new and part of the same save
            return ChangeTracker.Entries<Boat>().Any(entry => entry.State == EntityState.Added
                    && entry.Entity.BoatId == boatId
                    && entry.Entity.TeamId == Access.TeamId)
                || await Boats.AnyAsync(boat => boat.BoatId == boatId, token);
        }

        private bool HasTeamShell(EntityEntry entry, Crew crew)
        {
            // Shell is null when it was not loaded, which is fine as long as it is not being changed
            if (crew.Shell is null)
                return entry.State != EntityState.Added && !entry.Reference(nameof(Crew.Shell)).IsModified;

            return crew.Shell.TeamId == Access.TeamId;
        }
    }
}
