// namespace: (global)
// kind: class
// source: dump.cs lines 500360-500393

public class FreeAgentTbl : DataServiceTbl // TypeDefIndex: 9708
{
	// Fields
	private FreeAgentRec _freeAgentRec; // 0x18
	private RecordManager recordManager; // 0x20

	// Methods

	// RVA: 0x13D2E00 Offset: 0x13D2E00 VA: 0x13D2E00
	public void .ctor(SQLiteConnection _dbConnection) { }

	// RVA: 0x13D2E9C Offset: 0x13D2E9C VA: 0x13D2E9C
	public void CreateTable() { }

	// RVA: 0x13D2EF8 Offset: 0x13D2EF8 VA: 0x13D2EF8
	public IEnumerable<FreeAgentRec> GetItems() { }

	// RVA: 0x13D2F50 Offset: 0x13D2F50 VA: 0x13D2F50
	public Dictionary<int, FreeAgent> Restore() { }

	// RVA: 0x13D327C Offset: 0x13D327C VA: 0x13D327C
	public void AddItem(int playerId) { }

	// RVA: 0x13D3298 Offset: 0x13D3298 VA: 0x13D3298
	public void ModifyItem(int playerId) { }

	// RVA: 0x13D32B4 Offset: 0x13D32B4 VA: 0x13D32B4
	public void DeleteItem(int playerId) { }

	// RVA: 0x13D32D0 Offset: 0x13D32D0 VA: 0x13D32D0
	public void Persist(Dictionary<int, FreeAgent> freeAgents) { }
}

// Namespace: 
