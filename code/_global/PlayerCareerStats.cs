// namespace: (global)
// kind: class
// source: dump.cs lines 484558-484633

public class PlayerCareerStats // TypeDefIndex: 9438
{
	// Fields
	public Dictionary<string, SeasonStatsContainer> SeasonStats; // 0x10
	public Dictionary<string, SeasonStatsContainer> LatestMonthStats; // 0x18

	// Methods

	// RVA: 0x16E8900 Offset: 0x16E8900 VA: 0x16E8900
	public void .ctor() { }

	// RVA: 0x16E8994 Offset: 0x16E8994 VA: 0x16E8994
	public static void InitPlayersStatsIfNeeded(int playerid) { }

	// RVA: 0x16E8AA0 Offset: 0x16E8AA0 VA: 0x16E8AA0
	public static void RecordAllPlayerStats(Fixture fix) { }

	// RVA: 0x16E9000 Offset: 0x16E9000 VA: 0x16E9000
	private static void RecordGeneralStats(FixtureClub _club, int compID, int compType, int oppScore) { }

	// RVA: 0x16E93BC Offset: 0x16E93BC VA: 0x16E93BC
	private static void RecordGeneralStatsToContainer(StatContainer stats, FixtureClub _club, int oppScore) { }

	// RVA: 0x16E924C Offset: 0x16E924C VA: 0x16E924C
	public void AddToStats(int Value, short clubId, int compID, int compType, StatType statType) { }

	// RVA: 0x16E95DC Offset: 0x16E95DC VA: 0x16E95DC
	public static StatContainer GetPlayersStatsFromSelectedFixtures(int playerID, List<Fixture> fixtures) { }

	// RVA: 0x16E9864 Offset: 0x16E9864 VA: 0x16E9864
	public static PlayerCareerStats GetAllStatsForPlayer(int playerID) { }

	// RVA: 0x16E98F8 Offset: 0x16E98F8 VA: 0x16E98F8
	public static StatContainer GetCurrentSeasonStats(int playerID) { }

	// RVA: 0x16E9CE4 Offset: 0x16E9CE4 VA: 0x16E9CE4
	public static StatContainer GetCurrentSeasonStatsForClub(int playerID, short clubId) { }

	// RVA: 0x16E997C Offset: 0x16E997C VA: 0x16E997C
	public static StatContainer GetSeasonStats(int playerID, string seasonID) { }

	// RVA: 0x16EA0C4 Offset: 0x16EA0C4 VA: 0x16EA0C4
	public static List<string> GetAllStatsSeasons(int playerID) { }

	// RVA: 0x16EA138 Offset: 0x16EA138 VA: 0x16EA138
	public static StatContainer GetCurrentLeagueStats(int playerID) { }

	// RVA: 0x16EA378 Offset: 0x16EA378 VA: 0x16EA378
	public static StatContainer GetLastMonthLeagueStats(int playerID) { }

	// RVA: 0x16EA438 Offset: 0x16EA438 VA: 0x16EA438
	public static StatContainer GetCurrentCupStats(int playerID, int compid) { }

	// RVA: 0x16EA6A0 Offset: 0x16EA6A0 VA: 0x16EA6A0
	public static StatContainer GetCurrentContinentalStats(int playerID, int compid) { }

	// RVA: 0x16EA908 Offset: 0x16EA908 VA: 0x16EA908
	public static void PersistSeasonStats(List<int> _completedLeagueAssociations) { }

	// RVA: 0x16EB404 Offset: 0x16EB404 VA: 0x16EB404
	public static void ResetLatestMonthObject() { }

	// RVA: 0x16EA1F8 Offset: 0x16EA1F8 VA: 0x16EA1F8
	public static StatContainer GetLeagueStats(int playerID, SeasonStatsContainer stats) { }

	// RVA: 0x16EA508 Offset: 0x16EA508 VA: 0x16EA508
	public static StatContainer GetCupStats(int player, SeasonStatsContainer stats, int compid) { }

	// RVA: 0x16EA770 Offset: 0x16EA770 VA: 0x16EA770
	public static StatContainer GetContinentalStats(int playerID, SeasonStatsContainer stats, int compId) { }

	// RVA: 0x16E9528 Offset: 0x16E9528 VA: 0x16E9528
	private static void CreateSeasonRecordIfNeeded(Dictionary<string, SeasonStatsContainer> stats, string seasonID) { }
}

// Namespace: 
