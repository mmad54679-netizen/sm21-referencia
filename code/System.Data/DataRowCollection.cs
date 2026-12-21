// namespace: System.Data
// kind: class
// source: dump.cs lines 322492-322548

public sealed class DataRowCollection : InternalDataCollectionBase // TypeDefIndex: 5334
{
	// Fields
	private readonly DataTable _table; // 0x10
	private readonly DataRowCollection.DataRowTree _list; // 0x18
	internal int _nullInList; // 0x20

	// Properties
	public override int Count { get; }
	public DataRow Item { get; }

	// Methods

	// RVA: 0x1812A10 Offset: 0x1812A10 VA: 0x1812A10
	internal void .ctor(DataTable table) { }

	// RVA: 0x1812AFC Offset: 0x1812AFC VA: 0x1812AFC Slot: 8
	public override int get_Count() { }

	// RVA: 0x1812B54 Offset: 0x1812B54 VA: 0x1812B54
	public DataRow get_Item(int index) { }

	// RVA: 0x1812BBC Offset: 0x1812BBC VA: 0x1812BBC
	public void Add(DataRow row) { }

	// RVA: 0x1812BF0 Offset: 0x1812BF0 VA: 0x1812BF0
	internal void DiffInsertAt(DataRow row, int pos) { }

	// RVA: 0x1812DF4 Offset: 0x1812DF4 VA: 0x1812DF4
	public int IndexOf(DataRow row) { }

	// RVA: 0x1812EA4 Offset: 0x1812EA4 VA: 0x1812EA4
	internal DataRow AddWithColumnEvents(object[] values) { }

	// RVA: 0x1812FB4 Offset: 0x1812FB4 VA: 0x1812FB4
	internal void ArrayAdd(DataRow row) { }

	// RVA: 0x1813030 Offset: 0x1813030 VA: 0x1813030
	internal void ArrayInsert(DataRow row, int pos) { }

	// RVA: 0x18130B4 Offset: 0x18130B4 VA: 0x18130B4
	internal void ArrayClear() { }

	// RVA: 0x181310C Offset: 0x181310C VA: 0x181310C
	internal void ArrayRemove(DataRow row) { }

	// RVA: 0x18131A8 Offset: 0x18131A8 VA: 0x18131A8 Slot: 9
	public override void CopyTo(Array ar, int index) { }

	// RVA: 0x1813218 Offset: 0x1813218 VA: 0x1813218
	public void CopyTo(DataRow[] array, int index) { }

	// RVA: 0x1813288 Offset: 0x1813288 VA: 0x1813288 Slot: 10
	public override IEnumerator GetEnumerator() { }
}

// Namespace: 
