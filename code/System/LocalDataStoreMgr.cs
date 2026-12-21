// namespace: System
// kind: class
// source: dump.cs lines 36513-36560

internal sealed class LocalDataStoreMgr // TypeDefIndex: 140
{
	// Fields
	private const int InitialSlotTableSize = 64;
	private const int SlotTableDoubleThreshold = 512;
	private const int LargeSlotTableSizeIncrease = 128;
	private bool[] m_SlotInfoTable; // 0x10
	private int m_FirstAvailableSlot; // 0x18
	private List<LocalDataStore> m_ManagedLocalDataStores; // 0x20
	private Dictionary<string, LocalDataStoreSlot> m_KeyToSlotMap; // 0x28
	private long m_CookieGenerator; // 0x30

	// Methods

	// RVA: 0x1FD6778 Offset: 0x1FD6778 VA: 0x1FD6778
	public LocalDataStoreHolder CreateLocalDataStore() { }

	// RVA: 0x1FD606C Offset: 0x1FD606C VA: 0x1FD606C
	public void DeleteLocalDataStore(LocalDataStore store) { }

	// RVA: 0x1FD6890 Offset: 0x1FD6890 VA: 0x1FD6890
	public LocalDataStoreSlot AllocateDataSlot() { }

	// RVA: 0x1FD6A98 Offset: 0x1FD6A98 VA: 0x1FD6A98
	public LocalDataStoreSlot AllocateNamedDataSlot(string name) { }

	// RVA: 0x1FD6B84 Offset: 0x1FD6B84 VA: 0x1FD6B84
	public LocalDataStoreSlot GetNamedDataSlot(string name) { }

	// RVA: 0x1FD6C70 Offset: 0x1FD6C70 VA: 0x1FD6C70
	public void FreeNamedDataSlot(string name) { }

	// RVA: 0x1FD6D40 Offset: 0x1FD6D40 VA: 0x1FD6D40
	internal void FreeDataSlot(int slot, long cookie) { }

	// RVA: 0x1FD6244 Offset: 0x1FD6244 VA: 0x1FD6244
	public void ValidateSlot(LocalDataStoreSlot slot) { }

	// RVA: 0x1FD66DC Offset: 0x1FD66DC VA: 0x1FD66DC
	internal int GetSlotTableLength() { }

	// RVA: 0x1FD6EA8 Offset: 0x1FD6EA8 VA: 0x1FD6EA8
	public void .ctor() { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8D51C Offset: 0xD8D51C VA: 0xD8D51C
[Serializable]
