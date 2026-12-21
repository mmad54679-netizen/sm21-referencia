// namespace: (global)
// kind: class
// source: dump.cs lines 501595-501621

public class TransferProfileTbl : DataServiceTbl // TypeDefIndex: 9721
{
	// Fields
	private TransferProfileRec _transferProfileRec; // 0x18

	// Methods

	// RVA: 0x17B6EB0 Offset: 0x17B6EB0 VA: 0x17B6EB0
	public void .ctor(SQLiteConnection _dbConnection) { }

	// RVA: 0x17B6F2C Offset: 0x17B6F2C VA: 0x17B6F2C
	public void CreateTable() { }

	// RVA: 0x17B6F88 Offset: 0x17B6F88 VA: 0x17B6F88
	public void Add(TransferProfileData profile, short clubId, bool isOriginal) { }

	// RVA: 0x17B6FDC Offset: 0x17B6FDC VA: 0x17B6FDC
	public IEnumerable<TransferProfileRec> GetItems() { }

	// RVA: 0x17B7034 Offset: 0x17B7034 VA: 0x17B7034
	public List<TransferProfile> GetHistory() { }

	// RVA: 0x17B72FC Offset: 0x17B72FC VA: 0x17B72FC
	public void AddItem(TransferProfile _Record) { }
}

// Namespace: 
