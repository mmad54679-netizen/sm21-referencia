// namespace: System
// kind: class
// source: dump.cs lines 36453-36481

internal sealed class LocalDataStore // TypeDefIndex: 138
{
	// Fields
	private LocalDataStoreElement[] m_DataTable; // 0x10
	private LocalDataStoreMgr m_Manager; // 0x18

	// Methods

	// RVA: 0x1FD5FE4 Offset: 0x1FD5FE4 VA: 0x1FD5FE4
	public void .ctor(LocalDataStoreMgr mgr, int InitialCapacity) { }

	// RVA: 0x1FD6050 Offset: 0x1FD6050 VA: 0x1FD6050
	internal void Dispose() { }

	// RVA: 0x1FD613C Offset: 0x1FD613C VA: 0x1FD613C
	public object GetData(LocalDataStoreSlot slot) { }

	// RVA: 0x1FD62F0 Offset: 0x1FD62F0 VA: 0x1FD62F0
	public void SetData(LocalDataStoreSlot slot, object data) { }

	// RVA: 0x1FD6688 Offset: 0x1FD6688 VA: 0x1FD6688
	internal void FreeData(int slot, long cookie) { }

	// RVA: 0x1FD6404 Offset: 0x1FD6404 VA: 0x1FD6404
	private LocalDataStoreElement PopulateElement(LocalDataStoreSlot slot) { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8D508 Offset: 0xD8D508 VA: 0xD8D508
