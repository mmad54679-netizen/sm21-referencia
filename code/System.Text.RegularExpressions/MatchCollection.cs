// namespace: System.Text.RegularExpressions
// kind: class
// source: dump.cs lines 212639-212688

public class MatchCollection : ICollection, IEnumerable // TypeDefIndex: 2611
{
	// Fields
	internal Regex _regex; // 0x10
	internal ArrayList _matches; // 0x18
	internal bool _done; // 0x20
	internal string _input; // 0x28
	internal int _beginning; // 0x30
	internal int _length; // 0x34
	internal int _startat; // 0x38
	internal int _prevlen; // 0x3C
	private static int infinite; // 0x0

	// Properties
	public int Count { get; }
	public object SyncRoot { get; }
	public virtual Match Item { get; }

	// Methods

	// RVA: 0x1FC1374 Offset: 0x1FC1374 VA: 0x1FC1374
	internal void .ctor(Regex regex, string input, int beginning, int length, int startat) { }

	// RVA: 0x1FC1498 Offset: 0x1FC1498 VA: 0x1FC1498
	internal Match GetMatch(int i) { }

	// RVA: 0x1FC1608 Offset: 0x1FC1608 VA: 0x1FC1608 Slot: 5
	public int get_Count() { }

	// RVA: 0x1FC169C Offset: 0x1FC169C VA: 0x1FC169C Slot: 6
	public object get_SyncRoot() { }

	// RVA: 0x1FC16A0 Offset: 0x1FC16A0 VA: 0x1FC16A0 Slot: 8
	public virtual Match get_Item(int i) { }

	// RVA: 0x1FC1738 Offset: 0x1FC1738 VA: 0x1FC1738 Slot: 4
	public void CopyTo(Array array, int arrayIndex) { }

	// RVA: 0x1FC18DC Offset: 0x1FC18DC VA: 0x1FC18DC Slot: 7
	public IEnumerator GetEnumerator() { }

	// RVA: 0x1FC196C Offset: 0x1FC196C VA: 0x1FC196C
	private static void .cctor() { }

	// RVA: 0x1FC19C0 Offset: 0x1FC19C0 VA: 0x1FC19C0
	internal void .ctor() { }
}

// Namespace: System.Text.RegularExpressions
[Serializable]
