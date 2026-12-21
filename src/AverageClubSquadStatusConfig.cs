public class AverageClubSquadStatusConfig : IClubSquadStatusManagerConfig
{
	private readonly (int, int) NumKeyPlayers;

	private readonly (int, int, int) NumFirstTeamPlayers;

	private readonly (int, int, int) NumRotationPlayers;

	private readonly (int, int) NumSquadPlayers;

	private const int MinSquadGoalKeepers = 3;

	public (int, int) GetNumKeyPlayers()
	{
		throw null;
	}

	public (int, int, int) GetNumFirstTeamPlayers()
	{
		throw null;
	}

	public (int, int, int) GetNumRotationPlayers()
	{
		throw null;
	}

	public (int, int) GetNumSquadPlayers()
	{
		throw null;
	}

	public int GetMinSquadGoalKeepers()
	{
		throw null;
	}

	public AverageClubSquadStatusConfig()
	{
		throw null;
	}
}
