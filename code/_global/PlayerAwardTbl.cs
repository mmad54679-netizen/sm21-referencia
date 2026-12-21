// namespace: (global)
// kind: class
// source: dump.cs lines 498742-498790

public class PlayerAwardTbl : DataServiceTbl // TypeDefIndex: 9683
{
	// Methods

	// RVA: 0x16E0C34 Offset: 0x16E0C34 VA: 0x16E0C34
	public void .ctor(SQLiteConnection _dbConnection) { }

	// RVA: 0x16E0C60 Offset: 0x16E0C60 VA: 0x16E0C60
	public void CreateTable() { }

	// RVA: 0x16E0CBC Offset: 0x16E0CBC VA: 0x16E0CBC
	public void AddItem(PlayerAwardRec _Record) { }

	// RVA: 0x16E0CD8 Offset: 0x16E0CD8 VA: 0x16E0CD8
	public void AddMonthAward(int playerID, AwardType type, int month, int competitionType, int competitionID) { }

	// RVA: 0x16E0DFC Offset: 0x16E0DFC VA: 0x16E0DFC
	public void AddSeasonAward(int playerID, AwardType type, int _CompetitionType, int _CompetitionId, float AvgRating, short Goals, short CleanSheets) { }

	// RVA: 0x16E0F60 Offset: 0x16E0F60 VA: 0x16E0F60
	public List<PlayerAwardContainer> GetCurrentSeasonAwards(int playerId, string seasonId) { }

	// RVA: 0x16E15DC Offset: 0x16E15DC VA: 0x16E15DC
	public List<PlayerAwardContainer> GetLeagueSeasonAwards(int competitionId, int competitionType, string seasonId) { }

	// RVA: 0x16E1A28 Offset: 0x16E1A28 VA: 0x16E1A28
	public List<PlayerAwardContainer> GetLeagueMonthAwards(int competitionId, int competitionType, string seasonId, int month) { }

	// RVA: 0x16E07B4 Offset: 0x16E07B4 VA: 0x16E07B4
	public AwardsContainerList GetSeasonAward(AwardType award, string seasonId) { }

	// RVA: 0x16E2234 Offset: 0x16E2234 VA: 0x16E2234
	public AwardsContainerList GetLeagueSeasonAward(AwardType award, string seasonId, int leagueId) { }

	// RVA: 0x16E14E0 Offset: 0x16E14E0 VA: 0x16E14E0
	private static List<PlayerAwardContainer> ToList(IEnumerable<PlayerAwardRec> list) { }

	// RVA: 0x16E1F54 Offset: 0x16E1F54 VA: 0x16E1F54
	private static AwardsContainerList ToList50(IEnumerable<PlayerAwardRec> list) { }

	// RVA: 0x16E26B0 Offset: 0x16E26B0 VA: 0x16E26B0
	public AwardsContainerList LastSeasonsAwardWinners(string seasonId) { }

	// RVA: 0x16E2C4C Offset: 0x16E2C4C VA: 0x16E2C4C
	public void RemoveRunnersUp() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3A1E8 Offset: 0xE3A1E8 VA: 0xE3A1E8
