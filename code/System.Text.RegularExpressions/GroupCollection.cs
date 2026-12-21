// namespace: System.Text.RegularExpressions
// kind: class
// source: dump.cs lines 212330-212376

public class GroupCollection : ICollection, IEnumerable // TypeDefIndex: 2606
{
	// Fields
	internal Match _match; // 0x10
	internal Hashtable _captureMap; // 0x18
	internal Group[] _groups; // 0x20

	// Properties
	public object SyncRoot { get; }
	public int Count { get; }
	public Group Item { get; }
	public Group Item { get; }

	// Methods

	// RVA: 0x1FBFB48 Offset: 0x1FBFB48 VA: 0x1FBFB48
	internal void .ctor(Match match, Hashtable caps) { }

	// RVA: 0x1FBFB80 Offset: 0x1FBFB80 VA: 0x1FBFB80 Slot: 6
	public object get_SyncRoot() { }

	// RVA: 0x1FBFB88 Offset: 0x1FBFB88 VA: 0x1FBFB88 Slot: 5
	public int get_Count() { }

	// RVA: 0x1FBFBB0 Offset: 0x1FBFBB0 VA: 0x1FBFBB0
	public Group get_Item(int groupnum) { }

	// RVA: 0x1FBFCE0 Offset: 0x1FBFCE0 VA: 0x1FBFCE0
	public Group get_Item(string groupname) { }

	// RVA: 0x1FBFBB4 Offset: 0x1FBFBB4 VA: 0x1FBFBB4
	internal Group GetGroup(int groupnum) { }

	// RVA: 0x1FBFEE4 Offset: 0x1FBFEE4 VA: 0x1FBFEE4
	internal Group GetGroupImpl(int groupnum) { }

	// RVA: 0x1FC0220 Offset: 0x1FC0220 VA: 0x1FC0220 Slot: 4
	public void CopyTo(Array array, int arrayIndex) { }

	// RVA: 0x1FC0304 Offset: 0x1FC0304 VA: 0x1FC0304 Slot: 7
	public IEnumerator GetEnumerator() { }

	// RVA: 0x1FC03A4 Offset: 0x1FC03A4 VA: 0x1FC03A4
	internal void .ctor() { }
}

// Namespace: System.Text.RegularExpressions
