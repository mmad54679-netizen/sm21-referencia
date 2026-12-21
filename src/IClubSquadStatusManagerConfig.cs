public interface IClubSquadStatusManagerConfig
{
	(int, int) GetNumKeyPlayers();

	(int, int, int) GetNumFirstTeamPlayers();

	(int, int, int) GetNumRotationPlayers();

	(int, int) GetNumSquadPlayers();

	int GetMinSquadGoalKeepers();
}
