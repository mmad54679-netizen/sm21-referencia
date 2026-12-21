// namespace: Firebase
// kind: class
// source: dump.cs lines 340107-340210

internal class StringStringMap : IDisposable, IDictionary<string, string>, ICollection<KeyValuePair<string, string>>, IEnumerable<KeyValuePair<string, string>>, IEnumerable // TypeDefIndex: 5693
{
	// Fields
	private HandleRef swigCPtr; // 0x10
	protected bool swigCMemOwn; // 0x20

	// Properties
	public string Item { get; set; }
	public int Count { get; }
	public bool IsReadOnly { get; }
	public ICollection<string> Keys { get; }
	public ICollection<string> Values { get; }

	// Methods

	// RVA: 0x282A308 Offset: 0x282A308 VA: 0x282A308
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x282A36C Offset: 0x282A36C VA: 0x282A36C
	public void .ctor() { }

	// RVA: 0x282A3FC Offset: 0x282A3FC VA: 0x282A3FC
	internal static HandleRef getCPtr(StringStringMap obj) { }

	// RVA: 0x282A46C Offset: 0x282A46C VA: 0x282A46C Slot: 1
	protected override void Finalize() { }

	// RVA: 0x282A4E0 Offset: 0x282A4E0 VA: 0x282A4E0 Slot: 22
	public virtual void Dispose() { }

	// RVA: 0x282A650 Offset: 0x282A650 VA: 0x282A650 Slot: 5
	public string get_Item(string key) { }

	// RVA: 0x282A6F8 Offset: 0x282A6F8 VA: 0x282A6F8 Slot: 6
	public void set_Item(string key, string value) { }

	// RVA: 0x282A7A0 Offset: 0x282A7A0 VA: 0x282A7A0 Slot: 12
	public bool TryGetValue(string key, out string value) { }

	// RVA: 0x282A89C Offset: 0x282A89C VA: 0x282A89C Slot: 13
	public int get_Count() { }

	// RVA: 0x282A934 Offset: 0x282A934 VA: 0x282A934 Slot: 14
	public bool get_IsReadOnly() { }

	// RVA: 0x282A93C Offset: 0x282A93C VA: 0x282A93C Slot: 7
	public ICollection<string> get_Keys() { }

	// RVA: 0x282AC54 Offset: 0x282AC54 VA: 0x282AC54 Slot: 8
	public ICollection<string> get_Values() { }

	// RVA: 0x282B0E0 Offset: 0x282B0E0 VA: 0x282B0E0 Slot: 15
	public void Add(KeyValuePair<string, string> item) { }

	// RVA: 0x282B1E0 Offset: 0x282B1E0 VA: 0x282B1E0 Slot: 19
	public bool Remove(KeyValuePair<string, string> item) { }

	// RVA: 0x282B260 Offset: 0x282B260 VA: 0x282B260 Slot: 17
	public bool Contains(KeyValuePair<string, string> item) { }

	// RVA: 0x282B368 Offset: 0x282B368 VA: 0x282B368 Slot: 18
	public void CopyTo(KeyValuePair<string, string>[] array, int arrayIndex) { }

	// RVA: 0x282B66C Offset: 0x282B66C VA: 0x282B66C Slot: 20
	private IEnumerator<KeyValuePair<string, string>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<string,string>>.GetEnumerator() { }

	// RVA: 0x282B788 Offset: 0x282B788 VA: 0x282B788 Slot: 21
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x282AE1C Offset: 0x282AE1C VA: 0x282AE1C
	public StringStringMap.StringStringMapEnumerator GetEnumerator() { }

	// RVA: 0x282A8A0 Offset: 0x282A8A0 VA: 0x282A8A0
	private uint size() { }

	// RVA: 0x282B7E8 Offset: 0x282B7E8 VA: 0x282B7E8 Slot: 16
	public void Clear() { }

	// RVA: 0x282A654 Offset: 0x282A654 VA: 0x282A654
	private string getitem(string key) { }

	// RVA: 0x282A6FC Offset: 0x282A6FC VA: 0x282A6FC
	private void setitem(string key, string x) { }

	// RVA: 0x282A7F8 Offset: 0x282A7F8 VA: 0x282A7F8 Slot: 9
	public bool ContainsKey(string key) { }

	// RVA: 0x282B13C Offset: 0x282B13C VA: 0x282B13C Slot: 10
	public void Add(string key, string val) { }

	// RVA: 0x282B2C4 Offset: 0x282B2C4 VA: 0x282B2C4 Slot: 11
	public bool Remove(string key) { }

	// RVA: 0x282AA80 Offset: 0x282AA80 VA: 0x282AA80
	private IntPtr create_iterator_begin() { }

	// RVA: 0x282AB14 Offset: 0x282AB14 VA: 0x282AB14
	private string get_next_key(IntPtr swigiterator) { }

	// RVA: 0x282ABB8 Offset: 0x282ABB8 VA: 0x282ABB8
	private void destroy_iterator(IntPtr swigiterator) { }
}

// Namespace: 
