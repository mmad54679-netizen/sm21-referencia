// namespace: System.Data
// kind: class
// source: dump.cs lines 326919-326989

internal sealed class RecordManager // TypeDefIndex: 5405
{
	// Fields
	private readonly DataTable _table; // 0x10
	private int _lastFreeRecord; // 0x18
	private int _minimumCapacity; // 0x1C
	private int _recordCapacity; // 0x20
	private readonly List<int> _freeRecordList; // 0x28
	private DataRow[] _rows; // 0x30

	// Properties
	internal int LastFreeRecord { get; }
	internal int MinimumCapacity { get; set; }
	internal int RecordCapacity { get; set; }
	internal DataRow Item { get; set; }

	// Methods

	// RVA: 0x1B725CC Offset: 0x1B725CC VA: 0x1B725CC
	internal void .ctor(DataTable table) { }

	// RVA: 0x1B72680 Offset: 0x1B72680 VA: 0x1B72680
	private void GrowRecordCapacity() { }

	// RVA: 0x1B728B4 Offset: 0x1B728B4 VA: 0x1B728B4
	internal int get_LastFreeRecord() { }

	// RVA: 0x1B728BC Offset: 0x1B728BC VA: 0x1B728BC
	internal int get_MinimumCapacity() { }

	// RVA: 0x1B728C4 Offset: 0x1B728C4 VA: 0x1B728C4
	internal void set_MinimumCapacity(int value) { }

	// RVA: 0x1B7293C Offset: 0x1B7293C VA: 0x1B7293C
	internal int get_RecordCapacity() { }

	// RVA: 0x1B72818 Offset: 0x1B72818 VA: 0x1B72818
	internal void set_RecordCapacity(int value) { }

	// RVA: 0x1B727CC Offset: 0x1B727CC VA: 0x1B727CC
	internal static int NewCapacity(int capacity) { }

	// RVA: 0x1B727E0 Offset: 0x1B727E0 VA: 0x1B727E0
	private int NormalizedMinimumCapacity(int capacity) { }

	// RVA: 0x1B72944 Offset: 0x1B72944 VA: 0x1B72944
	internal int NewRecordBase() { }

	// RVA: 0x1B729E4 Offset: 0x1B729E4 VA: 0x1B729E4
	internal void FreeRecord(ref int record) { }

	// RVA: 0x1B72B70 Offset: 0x1B72B70 VA: 0x1B72B70
	internal void Clear(bool clearAll) { }

	// RVA: 0x1B6820C Offset: 0x1B6820C VA: 0x1B6820C
	internal DataRow get_Item(int record) { }

	// RVA: 0x1B72AF8 Offset: 0x1B72AF8 VA: 0x1B72AF8
	internal void set_Item(int record, DataRow value) { }

	// RVA: 0x1B72D60 Offset: 0x1B72D60 VA: 0x1B72D60
	internal int ImportRecord(DataTable src, int record) { }

	// RVA: 0x1B72D68 Offset: 0x1B72D68 VA: 0x1B72D68
	internal int CopyRecord(DataTable src, int record, int copy) { }

	// RVA: 0x1B730A4 Offset: 0x1B730A4 VA: 0x1B730A4
	internal void SetRowCache(DataRow[] newRows) { }
}

// Namespace: System.Data
