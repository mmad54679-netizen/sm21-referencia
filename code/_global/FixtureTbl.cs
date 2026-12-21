// namespace: (global)
// kind: class
// source: dump.cs lines 496675-496705

public class FixtureTbl : DataServiceTbl // TypeDefIndex: 9653
{
	// Fields
	private FixtureRec fixtureRec; // 0x18

	// Methods

	// RVA: 0x17F22FC Offset: 0x17F22FC VA: 0x17F22FC
	public void .ctor(SQLiteConnection _dbConnection) { }

	// RVA: 0x17F2378 Offset: 0x17F2378 VA: 0x17F2378
	public void CreateTable() { }

	// RVA: 0x17F23D4 Offset: 0x17F23D4 VA: 0x17F23D4
	public int AddItem(Fixture _Fixture) { }

	// RVA: 0x17F2410 Offset: 0x17F2410 VA: 0x17F2410
	public void RemoveAllForCompetitionId(int _competitionid) { }

	// RVA: 0x17F28F8 Offset: 0x17F28F8 VA: 0x17F28F8
	public IEnumerable<FixtureRec> GetFixtureRecsForDate(DateTime _time) { }

	// RVA: 0x17F2BD8 Offset: 0x17F2BD8 VA: 0x17F2BD8
	public IEnumerable<FixtureRec> GetFixtureRecsForClub(short _ClubId) { }

	// RVA: 0x17F2FCC Offset: 0x17F2FCC VA: 0x17F2FCC
	public int GetFixtureRecIdForFixture(DateTime _time, int _competitionid, short _homeClubId, short _awayClubId) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3A0F8 Offset: 0xE3A0F8 VA: 0xE3A0F8
