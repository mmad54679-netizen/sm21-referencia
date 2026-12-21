// namespace: (global)
// kind: class
// source: dump.cs lines 496757-496784

public class GameAssistEventTbl : DataServiceTbl // TypeDefIndex: 9658
{
	// Methods

	// RVA: 0x12C262C Offset: 0x12C262C VA: 0x12C262C
	public void .ctor(SQLiteConnection _dbConnection) { }

	// RVA: 0x12C2658 Offset: 0x12C2658 VA: 0x12C2658
	public void CreateTable() { }

	// RVA: 0x12C26B4 Offset: 0x12C26B4 VA: 0x12C26B4
	public int AddItem(GameAssistEventRec _Record) { }

	// RVA: 0x12C26D0 Offset: 0x12C26D0 VA: 0x12C26D0
	public IEnumerable<GameAssistEventRec> GetAllForFixture(int _fixtureId) { }

	// RVA: 0x12C294C Offset: 0x12C294C VA: 0x12C294C
	public void Add(List<Assist> _assist, int _fixtureID, int _competitionid) { }

	// RVA: 0x12C2AB0 Offset: 0x12C2AB0 VA: 0x12C2AB0
	public void Restore(List<Assist> _assist, int _fixtureID) { }

	// RVA: 0x12C2D98 Offset: 0x12C2D98 VA: 0x12C2D98
	public void RemoveAllForCompetitionId(int _competitionid) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3A138 Offset: 0xE3A138 VA: 0xE3A138
