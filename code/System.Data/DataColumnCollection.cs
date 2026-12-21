// namespace: System.Data
// kind: class
// source: dump.cs lines 320525-320674

public sealed class DataColumnCollection : InternalDataCollectionBase // TypeDefIndex: 5308
{
	// Fields
	private readonly DataTable _table; // 0x10
	private readonly ArrayList _list; // 0x18
	private int _defaultNameIndex; // 0x20
	private DataColumn[] _delayedAddRangeColumns; // 0x28
	private readonly Dictionary<string, DataColumn> _columnFromName; // 0x30
	private bool _fInClear; // 0x38
	private DataColumn[] _columnsImplementingIChangeTracking; // 0x40
	private int _nColumnsImplementingIChangeTracking; // 0x48
	private int _nColumnsImplementingIRevertibleChangeTracking; // 0x4C
	[CompilerGeneratedAttribute] // RVA: 0xDF914C Offset: 0xDF914C VA: 0xDF914C
	private CollectionChangeEventHandler CollectionChanged; // 0x50
	[CompilerGeneratedAttribute] // RVA: 0xDF915C Offset: 0xDF915C VA: 0xDF915C
	private CollectionChangeEventHandler CollectionChanging; // 0x58
	[CompilerGeneratedAttribute] // RVA: 0xDF916C Offset: 0xDF916C VA: 0xDF916C
	private CollectionChangeEventHandler ColumnPropertyChanged; // 0x60

	// Properties
	protected override ArrayList List { get; }
	internal DataColumn[] ColumnsImplementingIChangeTracking { get; }
	internal int ColumnsImplementingIChangeTrackingCount { get; }
	internal int ColumnsImplementingIRevertibleChangeTrackingCount { get; }
	public DataColumn Item { get; }
	public DataColumn Item { get; }
	internal DataColumn Item { get; }

	// Methods

	// RVA: 0x223C9D4 Offset: 0x223C9D4 VA: 0x223C9D4
	internal void .ctor(DataTable table) { }

	// RVA: 0x223CB30 Offset: 0x223CB30 VA: 0x223CB30 Slot: 11
	protected override ArrayList get_List() { }

	// RVA: 0x223CB38 Offset: 0x223CB38 VA: 0x223CB38
	internal DataColumn[] get_ColumnsImplementingIChangeTracking() { }

	// RVA: 0x223CB40 Offset: 0x223CB40 VA: 0x223CB40
	internal int get_ColumnsImplementingIChangeTrackingCount() { }

	// RVA: 0x223CB48 Offset: 0x223CB48 VA: 0x223CB48
	internal int get_ColumnsImplementingIRevertibleChangeTrackingCount() { }

	// RVA: 0x223CB50 Offset: 0x223CB50 VA: 0x223CB50
	public DataColumn get_Item(int index) { }

	// RVA: 0x223CC84 Offset: 0x223CC84 VA: 0x223CC84
	public DataColumn get_Item(string name) { }

	// RVA: 0x223CF30 Offset: 0x223CF30 VA: 0x223CF30
	internal DataColumn get_Item(string name, string ns) { }

	// RVA: 0x223CFE0 Offset: 0x223CFE0 VA: 0x223CFE0
	public void Add(DataColumn column) { }

	// RVA: 0x223CFEC Offset: 0x223CFEC VA: 0x223CFEC
	internal void AddAt(int index, DataColumn column) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF92CC Offset: 0xDF92CC VA: 0xDF92CC
	// RVA: 0x223D67C Offset: 0x223D67C VA: 0x223D67C
	public void add_CollectionChanged(CollectionChangeEventHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF92DC Offset: 0xDF92DC VA: 0xDF92DC
	// RVA: 0x223D720 Offset: 0x223D720 VA: 0x223D720
	public void remove_CollectionChanged(CollectionChangeEventHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF92EC Offset: 0xDF92EC VA: 0xDF92EC
	// RVA: 0x223D7C4 Offset: 0x223D7C4 VA: 0x223D7C4
	internal void add_ColumnPropertyChanged(CollectionChangeEventHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF92FC Offset: 0xDF92FC VA: 0xDF92FC
	// RVA: 0x223D868 Offset: 0x223D868 VA: 0x223D868
	internal void remove_ColumnPropertyChanged(CollectionChangeEventHandler value) { }

	// RVA: 0x223D560 Offset: 0x223D560 VA: 0x223D560
	private void ArrayAdd(DataColumn column) { }

	// RVA: 0x223D51C Offset: 0x223D51C VA: 0x223D51C
	private void ArrayAdd(int index, DataColumn column) { }

	// RVA: 0x223D954 Offset: 0x223D954 VA: 0x223D954
	private void ArrayRemove(DataColumn column) { }

	// RVA: 0x223DBA4 Offset: 0x223DBA4 VA: 0x223DBA4
	internal string AssignName() { }

	// RVA: 0x223D264 Offset: 0x223D264 VA: 0x223D264
	private void BaseAdd(DataColumn column) { }

	// RVA: 0x223DD00 Offset: 0x223DD00 VA: 0x223DD00
	private void BaseGroupSwitch(DataColumn[] oldArray, int oldLength, DataColumn[] newArray, int newLength) { }

	// RVA: 0x223DEF0 Offset: 0x223DEF0 VA: 0x223DEF0
	private void BaseRemove(DataColumn column) { }

	// RVA: 0x223DFB8 Offset: 0x223DFB8 VA: 0x223DFB8
	internal bool CanRemove(DataColumn column, bool fThrowException) { }

	// RVA: 0x223D90C Offset: 0x223D90C VA: 0x223D90C
	private void CheckIChangeTracking(DataColumn column) { }

	// RVA: 0x223E6AC Offset: 0x223E6AC VA: 0x223E6AC
	public void Clear() { }

	// RVA: 0x223E9C0 Offset: 0x223E9C0 VA: 0x223E9C0
	public bool Contains(string name) { }

	// RVA: 0x223EA5C Offset: 0x223EA5C VA: 0x223EA5C
	internal bool Contains(string name, bool caseSensitive) { }

	// RVA: 0x223EB08 Offset: 0x223EB08 VA: 0x223EB08
	public int IndexOf(string columnName) { }

	// RVA: 0x223CDC4 Offset: 0x223CDC4 VA: 0x223CDC4
	internal int IndexOfCaseInsensitive(string name) { }

	// RVA: 0x223DC48 Offset: 0x223DC48 VA: 0x223DC48
	private string MakeName(int index) { }

	// RVA: 0x223D5CC Offset: 0x223D5CC VA: 0x223D5CC
	private void OnCollectionChanged(CollectionChangeEventArgs ccevent) { }

	// RVA: 0x223D244 Offset: 0x223D244 VA: 0x223D244
	private void OnCollectionChanging(CollectionChangeEventArgs ccevent) { }

	// RVA: 0x2238164 Offset: 0x2238164 VA: 0x2238164
	internal void OnColumnPropertyChanged(CollectionChangeEventArgs ccevent) { }

	// RVA: 0x2237E64 Offset: 0x2237E64 VA: 0x2237E64
	internal void RegisterColumnName(string name, DataColumn column) { }

	// RVA: 0x223EC18 Offset: 0x223EC18 VA: 0x223EC18
	internal bool CanRegisterName(string name) { }

	// RVA: 0x223EC8C Offset: 0x223EC8C VA: 0x223EC8C
	public void Remove(DataColumn column) { }

	// RVA: 0x223801C Offset: 0x223801C VA: 0x223801C
	internal void UnregisterName(string name) { }

	// RVA: 0x223E5D4 Offset: 0x223E5D4 VA: 0x223E5D4
	private void AddColumnsImplementingIChangeTrackingList(DataColumn dataColumn) { }

	// RVA: 0x223DA90 Offset: 0x223DA90 VA: 0x223DA90
	private void RemoveColumnsImplementingIChangeTrackingList(DataColumn dataColumn) { }
}

// Namespace: System.Data
