// namespace: (global)
// kind: class
// source: dump.cs lines 501565-501594

public class TransferHistoryTbl : DataServiceTbl // TypeDefIndex: 9720
{
	// Fields
	private TransferHistoryRec _transferHistoryRec; // 0x18

	// Methods

	// RVA: 0x17B25D0 Offset: 0x17B25D0 VA: 0x17B25D0
	public void .ctor(SQLiteConnection _dbConnection) { }

	// RVA: 0x17B264C Offset: 0x17B264C VA: 0x17B264C
	public void CreateTable() { }

	// RVA: 0x17B26A8 Offset: 0x17B26A8 VA: 0x17B26A8
	public IEnumerable<TransferHistoryRec> GetItems() { }

	// RVA: 0x17B0A24 Offset: 0x17B0A24 VA: 0x17B0A24
	public List<Transfer> GetHistory() { }

	// RVA: 0x17B1308 Offset: 0x17B1308 VA: 0x17B1308
	public List<Transfer> GetHistoryForSeason(string seasonId) { }

	// RVA: 0x17B0EDC Offset: 0x17B0EDC VA: 0x17B0EDC
	public List<Transfer> GetHistoryForPlayer(int PlayerId) { }

	// RVA: 0x17A98CC Offset: 0x17A98CC VA: 0x17A98CC
	public void AddItem(Transfer _Record) { }
}

// Namespace: 
