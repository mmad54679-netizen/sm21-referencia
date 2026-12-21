// namespace: (global)
// kind: class
// source: dump.cs lines 496079-496103

public class BestTeamAwardTbl : DataServiceTbl // TypeDefIndex: 9643
{
	// Methods

	// RVA: 0x134B5EC Offset: 0x134B5EC VA: 0x134B5EC
	public void .ctor(SQLiteConnection _dbConnection) { }

	// RVA: 0x134B618 Offset: 0x134B618 VA: 0x134B618
	public void CreateTable() { }

	// RVA: 0x134B674 Offset: 0x134B674 VA: 0x134B674
	public void AddSeason(string _SeasonId, int _CompetitionId, int _CompetitionType, BestTeamDictionary _Team) { }

	// RVA: 0x134B688 Offset: 0x134B688 VA: 0x134B688
	public void Add(string _SeasonId, int _Month, int _CompetitionId, int _CompetitionType, BestTeamDictionary _Team) { }

	// RVA: 0x134B740 Offset: 0x134B740 VA: 0x134B740
	public PlayerForBestTeamList SeasonAwards(string seasonId, int _CompetitionId, int _CompetitionType) { }

	// RVA: 0x134BDC4 Offset: 0x134BDC4 VA: 0x134BDC4
	public PlayerForBestTeamList MonthAwards(string seasonId, int _Month, int _CompetitionId, int _CompetitionType) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3A098 Offset: 0xE3A098 VA: 0xE3A098
