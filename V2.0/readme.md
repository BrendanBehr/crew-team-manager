# Crew Team Manager V2
This is an updated project frm the original written as an intern.  The goals are to practice and learn WebDevelopment using a Blazor ASP.NET app. 

The original version had 3 levels:
1. Coach/Captain view
2. Player view
3. Visitor View

### Access levels
V2 has 3 levels, defined in `Models/TeamAccess.cs`. Everyone is limited to one team at a time.

| Level | Who | Read | Write |
|---|---|---|---|
| Admin | Team admins and coaches | Everything on their team | Everything on their team: team info, athletes, coaches, boats, oars, riggers, ergs, crews and races |
| User | Athletes | Everything on their team | Their own athlete record only |
| Visitor | Anyone who picks a team on the login page without logging in | Team info, athletes and races | Nothing |

- The level comes from the account type: `Coach` is Admin and `Athlete` is User. Team admins are stored as coaches.
- Captains are athletes, so they have User access for now.
- Admins can update their own team, but not create or delete teams.
- Visitors don't see erg scores.
- Selecting an athlete's card on the roster shows an Update button to that athlete and to Admins. The form doesn't change the email address, because it is the login name.

The rules are enforced in `Data/CTMAppContext.Access.cs`, so they apply to every query and save. Pages should open the database through `TeamDataAccess`. A context created any other way reads nothing and refuses to save. Don't use `ExecuteUpdate`, `ExecuteDelete` or raw SQL for user changes, because they skip the write checks.

When adding an entity (races, for example), give it a query filter and a case in `CanWriteAsync` in that file. Riggers belong to a team through their boat, so they need the `BoatId` of a boat on the team.

### Teams
Teams consist of rowers, coaches, and captains.  Each team has a roster of rowers, a schedule of games and practices, and a list of equipment.  Teams can be created and managed by coaches and captains.
rowers can be added to teams by coaches and captains, and rowers can request to join a team.  rowers can also be removed from teams by coaches and captains.
rowers and coaches are considered visitors to other teams, and can view the roster and schedule of other teams.  rowers can also view the stats of other rowers on their team, but cannot view the stats of rowers on other teams.

### Equipment
The equipment that rowers can use as per the old version:
- Boats
- Oars
- Ergometers
- Riggers

Equipment that can be added in this version:
- Speed Coaches
- Cox Boxes