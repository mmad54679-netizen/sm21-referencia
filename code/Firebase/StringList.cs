// namespace: Firebase
// kind: class
// source: dump.cs lines 339985-340071

internal class StringList : IDisposable, IEnumerable, IList<string>, ICollection<string>, IEnumerable<string> // TypeDefIndex: 5691
{
	// Fields
	private HandleRef swigCPtr; // 0x10
	protected bool swigCMemOwn; // 0x20

	// Properties
	public bool IsReadOnly { get; }
	public string Item { get; set; }
	public int Count { get; }

	// Methods

	// RVA: 0x282937C Offset: 0x282937C VA: 0x282937C
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x28293E0 Offset: 0x28293E0 VA: 0x28293E0
	public void .ctor() { }

	// RVA: 0x2829470 Offset: 0x2829470 VA: 0x2829470
	internal static HandleRef getCPtr(StringList obj) { }

	// RVA: 0x28294E0 Offset: 0x28294E0 VA: 0x28294E0 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x2829554 Offset: 0x2829554 VA: 0x2829554 Slot: 19
	public virtual void Dispose() { }

	// RVA: 0x28296C4 Offset: 0x28296C4 VA: 0x28296C4 Slot: 12
	public bool get_IsReadOnly() { }

	// RVA: 0x28296CC Offset: 0x28296CC VA: 0x28296CC Slot: 6
	public string get_Item(int index) { }

	// RVA: 0x2829774 Offset: 0x2829774 VA: 0x2829774 Slot: 7
	public void set_Item(int index, string value) { }

	// RVA: 0x282981C Offset: 0x282981C VA: 0x282981C Slot: 11
	public int get_Count() { }

	// RVA: 0x28298B4 Offset: 0x28298B4 VA: 0x28298B4 Slot: 16
	public void CopyTo(string[] array, int arrayIndex) { }

	// RVA: 0x28298F8 Offset: 0x28298F8 VA: 0x28298F8
	public void CopyTo(int index, string[] array, int arrayIndex, int count) { }

	// RVA: 0x2829B8C Offset: 0x2829B8C VA: 0x2829B8C Slot: 18
	private IEnumerator<string> System.Collections.Generic.IEnumerable<string>.GetEnumerator() { }

	// RVA: 0x2829C38 Offset: 0x2829C38 VA: 0x2829C38 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x2829C98 Offset: 0x2829C98 VA: 0x2829C98 Slot: 14
	public void Clear() { }

	// RVA: 0x2829D24 Offset: 0x2829D24 VA: 0x2829D24 Slot: 13
	public void Add(string x) { }

	// RVA: 0x2829820 Offset: 0x2829820 VA: 0x2829820
	private uint size() { }

	// RVA: 0x2829AE8 Offset: 0x2829AE8 VA: 0x2829AE8
	private string getitemcopy(int index) { }

	// RVA: 0x28296D0 Offset: 0x28296D0 VA: 0x28296D0
	private string getitem(int index) { }

	// RVA: 0x2829778 Offset: 0x2829778 VA: 0x2829778
	private void setitem(int index, string val) { }

	// RVA: 0x2829DC0 Offset: 0x2829DC0 VA: 0x2829DC0 Slot: 9
	public void Insert(int index, string x) { }

	// RVA: 0x2829E64 Offset: 0x2829E64 VA: 0x2829E64 Slot: 10
	public void RemoveAt(int index) { }

	// RVA: 0x2829F00 Offset: 0x2829F00 VA: 0x2829F00 Slot: 15
	public bool Contains(string value) { }

	// RVA: 0x2829FA4 Offset: 0x2829FA4 VA: 0x2829FA4 Slot: 8
	public int IndexOf(string value) { }

	// RVA: 0x282A048 Offset: 0x282A048 VA: 0x282A048 Slot: 17
	public bool Remove(string value) { }
}

// Namespace: 
