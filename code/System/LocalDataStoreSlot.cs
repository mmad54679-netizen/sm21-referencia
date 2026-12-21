// namespace: System
// kind: class
// source: dump.cs lines 36482-36512

public sealed class LocalDataStoreSlot // TypeDefIndex: 139
{
	// Fields
	private LocalDataStoreMgr m_mgr; // 0x10
	private int m_slot; // 0x18
	private long m_cookie; // 0x20

	// Properties
	internal LocalDataStoreMgr Manager { get; }
	internal int Slot { get; }
	internal long Cookie { get; }

	// Methods

	// RVA: 0x1FD6A88 Offset: 0x1FD6A88 VA: 0x1FD6A88
	internal void .ctor(LocalDataStoreMgr mgr, int slot, long cookie) { }

	// RVA: 0x1FD6F50 Offset: 0x1FD6F50 VA: 0x1FD6F50
	internal LocalDataStoreMgr get_Manager() { }

	// RVA: 0x1FD6F58 Offset: 0x1FD6F58 VA: 0x1FD6F58
	internal int get_Slot() { }

	// RVA: 0x1FD6F60 Offset: 0x1FD6F60 VA: 0x1FD6F60
	internal long get_Cookie() { }

	// RVA: 0x1FD6F68 Offset: 0x1FD6F68 VA: 0x1FD6F68 Slot: 1
	protected override void Finalize() { }
}

// Namespace: System
