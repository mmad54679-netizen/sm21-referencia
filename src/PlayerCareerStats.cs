using System.Collections.Generic;

public class PlayerCareerStats
{
	public Dictionary<string, SeasonStatsContainer> SeasonStats;

	public Dictionary<string, SeasonStatsContainer> LatestMonthStats;

	public PlayerCareerStats()
	{
		throw null;
	}

	public static void InitPlayersStatsIfNeeded(int playerid)
	{
		throw null;
	}

	public static void RecordAllPlayerStats(Fixture fix)
	{
		throw null;
	}

	private static void RecordGeneralStats(FixtureClub _club, int compID, int compType, int oppScore)
	{
		throw null;
	}

	private static void RecordGeneralStatsToContainer(StatContainer stats, FixtureClub _club, int oppScore)
	{
		throw null;
	}

	public void AddToStats(int Value, short clubId, int compID, int compType, StatType statType)
	{
		throw null;
	}

	public static StatContainer GetPlayersStatsFromSelectedFixtures(int playerID, List<Fixture> fixtures)
	{
		throw null;
	}

	public static PlayerCareerStats GetAllStatsForPlayer(int playerID)
	{
		throw null;
	}

	public static StatContainer GetCurrentSeasonStats(int playerID)
	{
		throw null;
	}

	public static StatContainer GetCurrentSeasonStatsForClub(int playerID, short clubId)
	{
		throw null;
	}

	public static StatContainer GetSeasonStats(int playerID, string seasonID)
	{
		throw null;
	}

	public static List<string> GetAllStatsSeasons(int playerID)
	{
		throw null;
	}

	public static StatContainer GetCurrentLeagueStats(int playerID)
	{
		throw null;
	}

	public static StatContainer GetLastMonthLeagueStats(int playerID)
	{
		throw null;
	}

	public static StatContainer GetCurrentCupStats(int playerID, int compid)
	{
		throw null;
	}

	public static StatContainer GetCurrentContinentalStats(int playerID, int compid)
	{
		throw null;
	}

	public static void PersistSeasonStats(List<int> _completedLeagueAssociations)
	{
		throw null;
	}

	public static void ResetLatestMonthObject()
	{
		throw null;
	}

	public static StatContainer GetLeagueStats(int playerID, SeasonStatsContainer stats)
	{
		throw null;
	}

	public static StatContainer GetCupStats(int player, SeasonStatsContainer stats, int compid)
	{
		throw null;
	}

	public static StatContainer GetContinentalStats(int playerID, SeasonStatsContainer stats, int compId)
	{
		throw null;
	}

	private static void CreateSeasonRecordIfNeeded(Dictionary<string, SeasonStatsContainer> stats, string seasonID)
	{
		throw null;
	}
}
