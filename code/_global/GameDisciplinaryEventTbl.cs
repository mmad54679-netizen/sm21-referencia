// namespace: (global)
// kind: class
// source: dump.cs lines 496810-496837

public class GameDisciplinaryEventTbl : DataServiceTbl // TypeDefIndex: 9661
{
	// Methods

	// RVA: 0x12C5EA4 Offset: 0x12C5EA4 VA: 0x12C5EA4
	public void .ctor(SQLiteConnection _dbConnection) { }

	// RVA: 0x12C5ED0 Offset: 0x12C5ED0 VA: 0x12C5ED0
	public void CreateTable() { }

	// RVA: 0x12C5F2C Offset: 0x12C5F2C VA: 0x12C5F2C
	public void AddItem(GameDisciplinaryEventRec _Record) { }

	// RVA: 0x12C5F48 Offset: 0x12C5F48 VA: 0x12C5F48
	public IEnumerable<GameDisciplinaryEventRec> GetAllForFixture(int _fixtureId) { }

	// RVA: 0x12C61C4 Offset: 0x12C61C4 VA: 0x12C61C4
	public void RemoveAllForCompetitionId(int _competitionid) { }

	// RVA: 0x12C66AC Offset: 0x12C66AC VA: 0x12C66AC
	public void Add(List<GameEvent> _yellow, List<GameEvent> _red, int _fixtureID, int _competitionid) { }

	// RVA: 0x12C68EC Offset: 0x12C68EC VA: 0x12C68EC
	public void Restore(List<GameEvent> _yellow, List<GameEvent> _red, int _fixtureID) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3A158 Offset: 0xE3A158 VA: 0xE3A158
