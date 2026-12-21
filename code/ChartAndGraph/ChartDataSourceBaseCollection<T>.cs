// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 577401-577638

public abstract class ChartDataSourceBaseCollection<T> : ICollection<T>, IEnumerable<T>, IEnumerable // TypeDefIndex: 11665
{
	// Fields
	private Dictionary<string, T> mNameToItem; // 0x0
	private List<T> mItems; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xE4A0CC Offset: 0xE4A0CC VA: 0xE4A0CC
	private Action<string, IDataItem> NameChanged; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xE4A0DC Offset: 0xE4A0DC VA: 0xE4A0DC
	private EventHandler OrderChanged; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xE4A0EC Offset: 0xE4A0EC VA: 0xE4A0EC
	private Action<T> ItemRemoved; // 0x0

	// Properties
	protected abstract string ItemTypeName { get; }
	public T Item { get; }
	public T Item { get; }
	public int Count { get; }
	public bool IsReadOnly { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 13
	protected abstract string get_ItemTypeName();
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-ChartDataSourceBaseCollection<object>.get_ItemTypeName
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public void Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2040A38 Offset: 0x2040A38 VA: 0x2040A38
	|-ChartDataSourceBaseCollection<ChartDataColumn>.Add
	|-ChartDataSourceBaseCollection<ChartDataRow>.Add
	|-ChartDataSourceBaseCollection<object>.Add
	*/

	// RVA: -1 Offset: -1
	public bool TryGetIndexByName(string name, out int result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2040AA0 Offset: 0x2040AA0 VA: 0x2040AA0
	|-ChartDataSourceBaseCollection<ChartDataColumn>.TryGetIndexByName
	|-ChartDataSourceBaseCollection<ChartDataRow>.TryGetIndexByName
	|-ChartDataSourceBaseCollection<object>.TryGetIndexByName
	*/

	// RVA: -1 Offset: -1
	public void Insert(int index, T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2040BF0 Offset: 0x2040BF0 VA: 0x2040BF0
	|-ChartDataSourceBaseCollection<ChartDataColumn>.Insert
	|-ChartDataSourceBaseCollection<object>.Insert
	*/

	[CompilerGeneratedAttribute] // RVA: 0xE653B0 Offset: 0xE653B0 VA: 0xE653B0
	// RVA: -1 Offset: -1
	public void add_NameChanged(Action<string, IDataItem> value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2041044 Offset: 0x2041044 VA: 0x2041044
	|-ChartDataSourceBaseCollection<ChartDataColumn>.add_NameChanged
	|-ChartDataSourceBaseCollection<ChartDataRow>.add_NameChanged
	|-ChartDataSourceBaseCollection<object>.add_NameChanged
	*/

	[CompilerGeneratedAttribute] // RVA: 0xE653C0 Offset: 0xE653C0 VA: 0xE653C0
	// RVA: -1 Offset: -1
	public void remove_NameChanged(Action<string, IDataItem> value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20410FC Offset: 0x20410FC VA: 0x20410FC
	|-ChartDataSourceBaseCollection<object>.remove_NameChanged
	*/

	[CompilerGeneratedAttribute] // RVA: 0xE653D0 Offset: 0xE653D0 VA: 0xE653D0
	// RVA: -1 Offset: -1
	public void add_OrderChanged(EventHandler value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20411B4 Offset: 0x20411B4 VA: 0x20411B4
	|-ChartDataSourceBaseCollection<ChartDataColumn>.add_OrderChanged
	|-ChartDataSourceBaseCollection<ChartDataRow>.add_OrderChanged
	|-ChartDataSourceBaseCollection<object>.add_OrderChanged
	*/

	[CompilerGeneratedAttribute] // RVA: 0xE653E0 Offset: 0xE653E0 VA: 0xE653E0
	// RVA: -1 Offset: -1
	public void remove_OrderChanged(EventHandler value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204126C Offset: 0x204126C VA: 0x204126C
	|-ChartDataSourceBaseCollection<object>.remove_OrderChanged
	*/

	[CompilerGeneratedAttribute] // RVA: 0xE653F0 Offset: 0xE653F0 VA: 0xE653F0
	// RVA: -1 Offset: -1
	public void add_ItemRemoved(Action<T> value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2041324 Offset: 0x2041324 VA: 0x2041324
	|-ChartDataSourceBaseCollection<ChartDataColumn>.add_ItemRemoved
	|-ChartDataSourceBaseCollection<ChartDataRow>.add_ItemRemoved
	|-ChartDataSourceBaseCollection<object>.add_ItemRemoved
	*/

	[CompilerGeneratedAttribute] // RVA: 0xE65400 Offset: 0xE65400 VA: 0xE65400
	// RVA: -1 Offset: -1
	public void remove_ItemRemoved(Action<T> value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20413D0 Offset: 0x20413D0 VA: 0x20413D0
	|-ChartDataSourceBaseCollection<object>.remove_ItemRemoved
	*/

	// RVA: -1 Offset: -1
	public T get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204147C Offset: 0x204147C VA: 0x204147C
	|-ChartDataSourceBaseCollection<ChartDataColumn>.get_Item
	|-ChartDataSourceBaseCollection<ChartDataRow>.get_Item
	|-ChartDataSourceBaseCollection<object>.get_Item
	*/

	// RVA: -1 Offset: -1
	public T get_Item(string name) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20414A4 Offset: 0x20414A4 VA: 0x20414A4
	|-ChartDataSourceBaseCollection<ChartDataColumn>.get_Item
	|-ChartDataSourceBaseCollection<ChartDataRow>.get_Item
	|-ChartDataSourceBaseCollection<object>.get_Item
	*/

	// RVA: -1 Offset: -1
	private void NameChangedHandler(string prevName, IDataItem item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20415A8 Offset: 0x20415A8 VA: 0x20415A8
	|-ChartDataSourceBaseCollection<object>.NameChangedHandler
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20419A8 Offset: 0x20419A8 VA: 0x20419A8
	|-ChartDataSourceBaseCollection<ChartDataColumn>.Clear
	|-ChartDataSourceBaseCollection<ChartDataRow>.Clear
	|-ChartDataSourceBaseCollection<object>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public bool Contains(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2041C9C Offset: 0x2041C9C VA: 0x2041C9C
	|-ChartDataSourceBaseCollection<ChartDataColumn>.Contains
	|-ChartDataSourceBaseCollection<ChartDataRow>.Contains
	|-ChartDataSourceBaseCollection<object>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public void CopyTo(T[] array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2041CC4 Offset: 0x2041CC4 VA: 0x2041CC4
	|-ChartDataSourceBaseCollection<ChartDataColumn>.CopyTo
	|-ChartDataSourceBaseCollection<ChartDataRow>.CopyTo
	|-ChartDataSourceBaseCollection<object>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2041CEC Offset: 0x2041CEC VA: 0x2041CEC
	|-ChartDataSourceBaseCollection<ChartDataColumn>.get_Count
	|-ChartDataSourceBaseCollection<ChartDataRow>.get_Count
	|-ChartDataSourceBaseCollection<object>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public bool get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2041D14 Offset: 0x2041D14 VA: 0x2041D14
	|-ChartDataSourceBaseCollection<ChartDataColumn>.get_IsReadOnly
	|-ChartDataSourceBaseCollection<ChartDataRow>.get_IsReadOnly
	|-ChartDataSourceBaseCollection<object>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 10
	public bool Remove(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2041D1C Offset: 0x2041D1C VA: 0x2041D1C
	|-ChartDataSourceBaseCollection<ChartDataColumn>.Remove
	|-ChartDataSourceBaseCollection<ChartDataRow>.Remove
	|-ChartDataSourceBaseCollection<object>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public IEnumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2041F9C Offset: 0x2041F9C VA: 0x2041F9C
	|-ChartDataSourceBaseCollection<ChartDataColumn>.GetEnumerator
	|-ChartDataSourceBaseCollection<ChartDataRow>.GetEnumerator
	|-ChartDataSourceBaseCollection<object>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 12
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204201C Offset: 0x204201C VA: 0x204201C
	|-ChartDataSourceBaseCollection<ChartDataColumn>.System.Collections.IEnumerable.GetEnumerator
	|-ChartDataSourceBaseCollection<ChartDataRow>.System.Collections.IEnumerable.GetEnumerator
	|-ChartDataSourceBaseCollection<object>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1
	protected void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204209C Offset: 0x204209C VA: 0x204209C
	|-ChartDataSourceBaseCollection<ChartDataColumn>..ctor
	|-ChartDataSourceBaseCollection<ChartDataRow>..ctor
	|-ChartDataSourceBaseCollection<object>..ctor
	*/
}

// Namespace: ChartAndGraph
