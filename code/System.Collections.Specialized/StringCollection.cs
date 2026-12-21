// namespace: System.Collections.Specialized
// kind: class
// source: dump.cs lines 226011-226102

public class StringCollection : IList, ICollection, IEnumerable // TypeDefIndex: 3015
{
	// Fields
	private ArrayList data; // 0x10

	// Properties
	public string Item { get; set; }
	public int Count { get; }
	private bool System.Collections.IList.IsReadOnly { get; }
	private bool System.Collections.IList.IsFixedSize { get; }
	public object SyncRoot { get; }
	private object System.Collections.IList.Item { get; set; }

	// Methods

	// RVA: 0x2268FE4 Offset: 0x2268FE4 VA: 0x2268FE4
	public string get_Item(int index) { }

	// RVA: 0x2269070 Offset: 0x2269070 VA: 0x2269070
	public void set_Item(int index, string value) { }

	// RVA: 0x2269094 Offset: 0x2269094 VA: 0x2269094 Slot: 16
	public int get_Count() { }

	// RVA: 0x22690B8 Offset: 0x22690B8 VA: 0x22690B8 Slot: 9
	private bool System.Collections.IList.get_IsReadOnly() { }

	// RVA: 0x22690C0 Offset: 0x22690C0 VA: 0x22690C0 Slot: 10
	private bool System.Collections.IList.get_IsFixedSize() { }

	// RVA: 0x22690C8 Offset: 0x22690C8 VA: 0x22690C8
	public int Add(string value) { }

	// RVA: 0x22690EC Offset: 0x22690EC VA: 0x22690EC Slot: 8
	public void Clear() { }

	// RVA: 0x2269110 Offset: 0x2269110 VA: 0x2269110
	public bool Contains(string value) { }

	// RVA: 0x2269134 Offset: 0x2269134 VA: 0x2269134
	public void CopyTo(string[] array, int index) { }

	// RVA: 0x2269158 Offset: 0x2269158 VA: 0x2269158
	public int IndexOf(string value) { }

	// RVA: 0x226917C Offset: 0x226917C VA: 0x226917C
	public void Insert(int index, string value) { }

	// RVA: 0x22691A0 Offset: 0x22691A0 VA: 0x22691A0
	public void Remove(string value) { }

	// RVA: 0x22691C4 Offset: 0x22691C4 VA: 0x22691C4 Slot: 14
	public void RemoveAt(int index) { }

	// RVA: 0x22691E8 Offset: 0x22691E8 VA: 0x22691E8 Slot: 17
	public object get_SyncRoot() { }

	// RVA: 0x226920C Offset: 0x226920C VA: 0x226920C Slot: 4
	private object System.Collections.IList.get_Item(int index) { }

	// RVA: 0x2269210 Offset: 0x2269210 VA: 0x2269210 Slot: 5
	private void System.Collections.IList.set_Item(int index, object value) { }

	// RVA: 0x22692A4 Offset: 0x22692A4 VA: 0x22692A4 Slot: 6
	private int System.Collections.IList.Add(object value) { }

	// RVA: 0x2269330 Offset: 0x2269330 VA: 0x2269330 Slot: 7
	private bool System.Collections.IList.Contains(object value) { }

	// RVA: 0x22693BC Offset: 0x22693BC VA: 0x22693BC Slot: 11
	private int System.Collections.IList.IndexOf(object value) { }

	// RVA: 0x2269448 Offset: 0x2269448 VA: 0x2269448 Slot: 12
	private void System.Collections.IList.Insert(int index, object value) { }

	// RVA: 0x22694DC Offset: 0x22694DC VA: 0x22694DC Slot: 13
	private void System.Collections.IList.Remove(object value) { }

	// RVA: 0x2269568 Offset: 0x2269568 VA: 0x2269568 Slot: 15
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	// RVA: 0x226958C Offset: 0x226958C VA: 0x226958C Slot: 18
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x22695B0 Offset: 0x22695B0 VA: 0x22695B0
	public void .ctor() { }
}

// Namespace: System.Collections.Specialized
[DesignerSerializerAttribute] // RVA: 0xDA3DC8 Offset: 0xDA3DC8 VA: 0xDA3DC8
[DefaultMemberAttribute] // RVA: 0xDA3DC8 Offset: 0xDA3DC8 VA: 0xDA3DC8
[Serializable]
