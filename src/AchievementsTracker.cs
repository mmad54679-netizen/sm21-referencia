using System;

[Serializable]
public class AchievementsTracker
{
	public int consecutiveGamesWithoutGoalsConceded;

	public int consecutiveWins;

	public int seasonWonInRow;

	public int leagueID;

	public short clubID;

	public bool isBottomDivision;

	public void ResetAllStats()
	{
		throw null;
	}

	public void IncrementConsecutiveGamesWithoutGoalsConceded(int amount = 1)
	{
		throw null;
	}

	public void ResetConsecutiveGamesWithoutGoalsConceded()
	{
		throw null;
	}

	public void IncrementConsecutiveWins(int amount = 1)
	{
		throw null;
	}

	public void ResetConsecutiveWins()
	{
		throw null;
	}

	public void IncrementSeasonWonInRow(int amount = 1)
	{
		throw null;
	}

	public void ResetSeasonWonInRow()
	{
		throw null;
	}

	public void UpdateLeagueID(int passedInleagueID)
	{
		throw null;
	}

	public void UpdateClubID(short passedInClubID)
	{
		throw null;
	}

	public void UpdateIsBottomDivision(bool isBottomDivision)
	{
		throw null;
	}

	public AchievementsTracker()
	{
		throw null;
	}
}
