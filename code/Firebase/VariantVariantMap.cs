// namespace: Firebase
// kind: class
// source: dump.cs lines 339137-339234

internal class VariantVariantMap : IDisposable, IDictionary<Variant, Variant>, ICollection<KeyValuePair<Variant, Variant>>, IEnumerable<KeyValuePair<Variant, Variant>>, IEnumerable // TypeDefIndex: 5669
{
	// Fields
	private HandleRef swigCPtr; // 0x10
	protected bool swigCMemOwn; // 0x20

	// Properties
	public Variant Item { get; set; }
	public int Count { get; }
	public bool IsReadOnly { get; }
	public ICollection<Variant> Keys { get; }
	public ICollection<Variant> Values { get; }

	// Methods

	// RVA: 0x282C26C Offset: 0x282C26C VA: 0x282C26C
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x282D530 Offset: 0x282D530 VA: 0x282D530 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x282D5A4 Offset: 0x282D5A4 VA: 0x282D5A4 Slot: 22
	public virtual void Dispose() { }

	// RVA: 0x282D714 Offset: 0x282D714 VA: 0x282D714 Slot: 5
	public Variant get_Item(Variant key) { }

	// RVA: 0x282D7F4 Offset: 0x282D7F4 VA: 0x282D7F4 Slot: 6
	public void set_Item(Variant key, Variant value) { }

	// RVA: 0x282D8CC Offset: 0x282D8CC VA: 0x282D8CC Slot: 12
	public bool TryGetValue(Variant key, out Variant value) { }

	// RVA: 0x282D9DC Offset: 0x282D9DC VA: 0x282D9DC Slot: 13
	public int get_Count() { }

	// RVA: 0x282DA74 Offset: 0x282DA74 VA: 0x282DA74 Slot: 14
	public bool get_IsReadOnly() { }

	// RVA: 0x282DA7C Offset: 0x282DA7C VA: 0x282DA7C Slot: 7
	public ICollection<Variant> get_Keys() { }

	// RVA: 0x282DDB8 Offset: 0x282DDB8 VA: 0x282DDB8 Slot: 8
	public ICollection<Variant> get_Values() { }

	// RVA: 0x282DF80 Offset: 0x282DF80 VA: 0x282DF80 Slot: 15
	public void Add(KeyValuePair<Variant, Variant> item) { }

	// RVA: 0x282E0B0 Offset: 0x282E0B0 VA: 0x282E0B0 Slot: 19
	public bool Remove(KeyValuePair<Variant, Variant> item) { }

	// RVA: 0x282E130 Offset: 0x282E130 VA: 0x282E130 Slot: 17
	public bool Contains(KeyValuePair<Variant, Variant> item) { }

	// RVA: 0x282E24C Offset: 0x282E24C VA: 0x282E24C Slot: 18
	public void CopyTo(KeyValuePair<Variant, Variant>[] array, int arrayIndex) { }

	// RVA: 0x282E550 Offset: 0x282E550 VA: 0x282E550 Slot: 20
	private IEnumerator<KeyValuePair<Variant, Variant>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<Firebase.Variant,Firebase.Variant>>.GetEnumerator() { }

	// RVA: 0x282E66C Offset: 0x282E66C VA: 0x282E66C Slot: 21
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x282CD5C Offset: 0x282CD5C VA: 0x282CD5C
	public VariantVariantMap.VariantVariantMapEnumerator GetEnumerator() { }

	// RVA: 0x282D9E0 Offset: 0x282D9E0 VA: 0x282D9E0
	private uint size() { }

	// RVA: 0x282E6CC Offset: 0x282E6CC VA: 0x282E6CC Slot: 16
	public void Clear() { }

	// RVA: 0x282D718 Offset: 0x282D718 VA: 0x282D718
	private Variant getitem(Variant key) { }

	// RVA: 0x282D7F8 Offset: 0x282D7F8 VA: 0x282D7F8
	private void setitem(Variant key, Variant x) { }

	// RVA: 0x282D924 Offset: 0x282D924 VA: 0x282D924 Slot: 9
	public bool ContainsKey(Variant key) { }

	// RVA: 0x282DFDC Offset: 0x282DFDC VA: 0x282DFDC Slot: 10
	public void Add(Variant key, Variant val) { }

	// RVA: 0x282E194 Offset: 0x282E194 VA: 0x282E194 Slot: 11
	public bool Remove(Variant key) { }

	// RVA: 0x282DBC0 Offset: 0x282DBC0 VA: 0x282DBC0
	private IntPtr create_iterator_begin() { }

	// RVA: 0x282DC54 Offset: 0x282DC54 VA: 0x282DC54
	private Variant get_next_key(IntPtr swigiterator) { }

	// RVA: 0x282DD1C Offset: 0x282DD1C VA: 0x282DD1C
	private void destroy_iterator(IntPtr swigiterator) { }
}

// Namespace: 
