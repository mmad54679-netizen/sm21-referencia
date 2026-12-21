// namespace: (global)
// kind: class
// source: dump.cs lines 496916-496943

public class GameInjuryEventTbl : DataServiceTbl // TypeDefIndex: 9667
{
	// Methods

	// RVA: 0x12CE230 Offset: 0x12CE230 VA: 0x12CE230
	public void .ctor(SQLiteConnection _dbConnection) { }

	// RVA: 0x12CE25C Offset: 0x12CE25C VA: 0x12CE25C
	public void CreateTable() { }

	// RVA: 0x12CE2B8 Offset: 0x12CE2B8 VA: 0x12CE2B8
	public void AddItem(GameInjuryEventRec _Record) { }

	// RVA: 0x12CE2D4 Offset: 0x12CE2D4 VA: 0x12CE2D4
	public IEnumerable<GameInjuryEventRec> GetAllForFixture(int _fixtureId) { }

	// RVA: 0x12CE550 Offset: 0x12CE550 VA: 0x12CE550
	public void Add(List<Injury> _injury, int _fixtureID, int _competitionid, DateTime matchDate) { }

	// RVA: 0x12CE700 Offset: 0x12CE700 VA: 0x12CE700
	public void Restore(List<Injury> _injury, int _fixtureID) { }

	// RVA: 0x12CE9F0 Offset: 0x12CE9F0 VA: 0x12CE9F0
	public void RemoveAllForCompetitionId(int _competitionid) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3A198 Offset: 0xE3A198 VA: 0xE3A198
