using System.Collections.Generic;

public class ClubSquadStatusManager
{
	public const int MaxAgeForYouthPlayerStatus = 22;

	private (int, int) NumKeyPlayers;

	private (int, int, int) NumFirstTeamPlayers;

	private (int, int, int) NumRotationPlayers;

	private (int, int) NumSquadPlayers;

	private int MinSquadGoalKeepers;

	private List<int> playersByRatingAsc;

	private int playersByRatingAscIndex;

	private Team strongestTeam;

	private bool hasStrongestTeam;

	private ClubSquadStatusProfile squadStatusProfile;

	public void SetNumKeyPlayers((int, int) minMax)
	{
		throw null;
	}

	public void SetNumFirstTeamPlayers((int, int, int) minMax)
	{
		throw null;
	}

	public void SetNumRotationPlayers((int, int, int) minMax)
	{
		throw null;
	}

	public void SetNumSquadPlayers((int, int) minMax)
	{
		throw null;
	}

	public void SetMinSquadGoalkeepers(int min)
	{
		throw null;
	}

	public ClubSquadStatusManager(IClubSquadStatusManagerConfig config)
	{
		throw null;
	}

	public ClubSquadStatusProfile CalculateAllPlayerSquadStatusesForClub(short clubID)
	{
		throw null;
	}

	public ePlayerSquadStatus GetExpectedSquadStatusForNewPlayer(short clubID, int playerID)
	{
		throw null;
	}

	private void Init(short clubID)
	{
		throw null;
	}

	private bool SetStrongestTeam(short clubID)
	{
		throw null;
	}

	private void SetKeyPlayers()
	{
		throw null;
	}

	private void SetKeyPlayer(int playerID)
	{
		throw null;
	}

	private void SetFirstTeamPlayers()
	{
		throw null;
	}

	private void SetFirstTeamPlayer(int playerID)
	{
		throw null;
	}

	private void SetRotationPlayers()
	{
		throw null;
	}

	private void SetRotationPlayer(int playerID)
	{
		throw null;
	}

	private void SetBackUpPlayers()
	{
		throw null;
	}

	private void SetBackUpPlayer(int playerID)
	{
		throw null;
	}

	private void SetRestOfTeamPlayers()
	{
		throw null;
	}

	private void SetYoungPlayer(int playerID)
	{
		throw null;
	}

	private void SetNotNeededPlayer(int playerID)
	{
		throw null;
	}

	private bool IsYoungPlayer(int playerID)
	{
		throw null;
	}

	private bool IsPotentialFirstTeamPlayer(int playerID)
	{
		throw null;
	}

	public bool QualifiesForStatus(int playerID, ePlayerSquadStatus squadStatus, (int, int) minMaxCount)
	{
		throw null;
	}

	public bool QualifiesForStatus(int playerID, ePlayerSquadStatus squadStatus, (int, int, int) minMaxCount)
	{
		throw null;
	}

	protected virtual ePlayerSquadStatus GetPlayerSquadStatus(int playerID)
	{
		throw null;
	}

	protected virtual void SetPlayerSquadStatus(int playerID, ePlayerSquadStatus status)
	{
		throw null;
	}
}
