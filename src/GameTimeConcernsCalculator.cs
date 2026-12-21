using System;

public class GameTimeConcernsCalculator
{
	private const float MinutesForFullAppearance = 55f;

	private const int MinGamesForTooLittleGameTime = 10;

	private const int MinGamesForTooMuchGameTime = 20;

	private const int RecentNumGames = 5;

	private ExpectedGameTimeRatioByPositionFactory expectedGameTimeByPositionFactory;

	public GameTimeConcernsCalculator()
	{
		throw null;
	}

	public bool IsGameTimeTooHighForSquadStatus(int playerID)
	{
		throw null;
	}

	public bool IsGameTimeTooLowForSquadStatus(int playerID)
	{
		throw null;
	}

	public float GetSeasonActualGameTimeRatio(int playerID)
	{
		throw null;
	}

	public bool EnoughGamesForTooLittleGameTime(int playerID)
	{
		throw null;
	}

	public bool EnoughGamesForTooMuchGameTime(int playerID)
	{
		throw null;
	}

	public int GetSeasonPotentialNumGamesSoFar(int playerID)
	{
		throw null;
	}

	public float GetRecentActualGameTimeRatio(int playerID)
	{
		throw null;
	}

	public float GetMinExpectedRatioOfMinutesForPlayer(PlayerData playerData)
	{
		throw null;
	}

	public float GetMaxExpectedRatioOfMinutesForPlayer(PlayerData playerData)
	{
		throw null;
	}

	public ePlayerSquadStatus GetExpectedSquadStatusFromPlayerGameTime(int playerID)
	{
		throw null;
	}

	private DateTime GetPlayerSeasonStartDate(int playerID)
	{
		throw null;
	}

	private bool IsCompetitiveMatch(int competitionType)
	{
		throw null;
	}
}
