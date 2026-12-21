// namespace: System.Runtime.Remoting.Messaging
// kind: class
// source: dump.cs lines 93992-94082

internal class MessageDictionary : IDictionary, ICollection, IEnumerable // TypeDefIndex: 1289
{
	// Fields
	private IDictionary _internalProperties; // 0x10
	protected IMethodMessage _message; // 0x18
	private string[] _methodKeys; // 0x20
	private bool _ownProperties; // 0x28

	// Properties
	internal IDictionary InternalDictionary { get; }
	public string[] MethodKeys { set; }
	public bool IsReadOnly { get; }
	public object Item { get; set; }
	public ICollection Keys { get; }
	public ICollection Values { get; }
	public int Count { get; }
	public object SyncRoot { get; }

	// Methods

	// RVA: 0x1ED4138 Offset: 0x1ED4138 VA: 0x1ED4138
	public void .ctor(IMethodMessage message) { }

	// RVA: 0x1ED7214 Offset: 0x1ED7214 VA: 0x1ED7214
	internal bool HasUserData() { }

	// RVA: 0x1ED7324 Offset: 0x1ED7324 VA: 0x1ED7324
	internal IDictionary get_InternalDictionary() { }

	// RVA: 0x1ED73C0 Offset: 0x1ED73C0 VA: 0x1ED73C0
	public void set_MethodKeys(string[] value) { }

	// RVA: 0x1ED73C8 Offset: 0x1ED73C8 VA: 0x1ED73C8 Slot: 18
	protected virtual IDictionary AllocInternalProperties() { }

	// RVA: 0x1ED7430 Offset: 0x1ED7430 VA: 0x1ED7430
	public IDictionary GetInternalProperties() { }

	// RVA: 0x1ED746C Offset: 0x1ED746C VA: 0x1ED746C
	private bool IsOverridenKey(string key) { }

	// RVA: 0x1ED7504 Offset: 0x1ED7504 VA: 0x1ED7504 Slot: 11
	public bool get_IsReadOnly() { }

	// RVA: 0x1ED750C Offset: 0x1ED750C VA: 0x1ED750C Slot: 4
	public object get_Item(object key) { }

	// RVA: 0x1ED7664 Offset: 0x1ED7664 VA: 0x1ED7664 Slot: 5
	public void set_Item(object key, object value) { }

	// RVA: 0x1ED4550 Offset: 0x1ED4550 VA: 0x1ED4550 Slot: 19
	protected virtual object GetMethodProperty(string key) { }

	// RVA: 0x1ED4D3C Offset: 0x1ED4D3C VA: 0x1ED4D3C Slot: 20
	protected virtual void SetMethodProperty(string key, object value) { }

	// RVA: 0x1ED77DC Offset: 0x1ED77DC VA: 0x1ED77DC Slot: 6
	public ICollection get_Keys() { }

	// RVA: 0x1ED7B88 Offset: 0x1ED7B88 VA: 0x1ED7B88 Slot: 7
	public ICollection get_Values() { }

	// RVA: 0x1ED7668 Offset: 0x1ED7668 VA: 0x1ED7668 Slot: 9
	public void Add(object key, object value) { }

	// RVA: 0x1ED7F18 Offset: 0x1ED7F18 VA: 0x1ED7F18 Slot: 10
	public void Clear() { }

	// RVA: 0x1ED7FD4 Offset: 0x1ED7FD4 VA: 0x1ED7FD4 Slot: 8
	public bool Contains(object key) { }

	// RVA: 0x1ED8128 Offset: 0x1ED8128 VA: 0x1ED8128 Slot: 13
	public void Remove(object key) { }

	// RVA: 0x1ED82AC Offset: 0x1ED82AC VA: 0x1ED82AC Slot: 15
	public int get_Count() { }

	// RVA: 0x1ED8384 Offset: 0x1ED8384 VA: 0x1ED8384 Slot: 16
	public object get_SyncRoot() { }

	// RVA: 0x1ED8388 Offset: 0x1ED8388 VA: 0x1ED8388 Slot: 14
	public void CopyTo(Array array, int index) { }

	// RVA: 0x1ED8458 Offset: 0x1ED8458 VA: 0x1ED8458 Slot: 17
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x1ED85B4 Offset: 0x1ED85B4 VA: 0x1ED85B4 Slot: 12
	public IDictionaryEnumerator GetEnumerator() { }
}

// Namespace: 
