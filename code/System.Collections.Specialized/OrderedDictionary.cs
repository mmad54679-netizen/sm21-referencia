// namespace: System.Collections.Specialized
// kind: class
// source: dump.cs lines 225846-225942

public class OrderedDictionary : IDictionary, ICollection, IEnumerable, ISerializable, IDeserializationCallback // TypeDefIndex: 3012
{
	// Fields
	private ArrayList _objectsArray; // 0x10
	private Hashtable _objectsTable; // 0x18
	private int _initialCapacity; // 0x20
	private IEqualityComparer _comparer; // 0x28
	private bool _readOnly; // 0x30
	private object _syncRoot; // 0x38
	private SerializationInfo _siInfo; // 0x40

	// Properties
	public int Count { get; }
	public bool IsReadOnly { get; }
	public ICollection Keys { get; }
	private ArrayList objectsArray { get; }
	private Hashtable objectsTable { get; }
	private object System.Collections.ICollection.SyncRoot { get; }
	public object Item { get; set; }
	public ICollection Values { get; }

	// Methods

	// RVA: 0x22674FC Offset: 0x22674FC VA: 0x22674FC
	public void .ctor() { }

	// RVA: 0x2267528 Offset: 0x2267528 VA: 0x2267528
	public void .ctor(int capacity) { }

	// RVA: 0x2267558 Offset: 0x2267558 VA: 0x2267558
	public void .ctor(int capacity, IEqualityComparer comparer) { }

	// RVA: 0x2267594 Offset: 0x2267594 VA: 0x2267594
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x22675C0 Offset: 0x22675C0 VA: 0x22675C0 Slot: 15
	public int get_Count() { }

	// RVA: 0x2267664 Offset: 0x2267664 VA: 0x2267664 Slot: 11
	public bool get_IsReadOnly() { }

	// RVA: 0x226766C Offset: 0x226766C VA: 0x226766C Slot: 6
	public ICollection get_Keys() { }

	// RVA: 0x22675E8 Offset: 0x22675E8 VA: 0x22675E8
	private ArrayList get_objectsArray() { }

	// RVA: 0x2267728 Offset: 0x2267728 VA: 0x2267728
	private Hashtable get_objectsTable() { }

	// RVA: 0x22677AC Offset: 0x22677AC VA: 0x22677AC Slot: 16
	private object System.Collections.ICollection.get_SyncRoot() { }

	// RVA: 0x2267828 Offset: 0x2267828 VA: 0x2267828 Slot: 4
	public object get_Item(object key) { }

	// RVA: 0x2267860 Offset: 0x2267860 VA: 0x2267860 Slot: 5
	public void set_Item(object key, object value) { }

	// RVA: 0x2267C8C Offset: 0x2267C8C VA: 0x2267C8C Slot: 7
	public ICollection get_Values() { }

	// RVA: 0x2267B68 Offset: 0x2267B68 VA: 0x2267B68 Slot: 9
	public void Add(object key, object value) { }

	// RVA: 0x2267D04 Offset: 0x2267D04 VA: 0x2267D04 Slot: 10
	public void Clear() { }

	// RVA: 0x2267DC4 Offset: 0x2267DC4 VA: 0x2267DC4 Slot: 8
	public bool Contains(object key) { }

	// RVA: 0x2267DFC Offset: 0x2267DFC VA: 0x2267DFC Slot: 14
	public void CopyTo(Array array, int index) { }

	// RVA: 0x22679DC Offset: 0x22679DC VA: 0x22679DC
	private int IndexOfKey(object key) { }

	// RVA: 0x2267E3C Offset: 0x2267E3C VA: 0x2267E3C Slot: 20
	protected virtual void OnDeserialization(object sender) { }

	// RVA: 0x2268168 Offset: 0x2268168 VA: 0x2268168 Slot: 13
	public void Remove(object key) { }

	// RVA: 0x22682A0 Offset: 0x22682A0 VA: 0x22682A0 Slot: 21
	public virtual IDictionaryEnumerator GetEnumerator() { }

	// RVA: 0x226836C Offset: 0x226836C VA: 0x226836C Slot: 17
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x22683E0 Offset: 0x22683E0 VA: 0x22683E0 Slot: 22
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x2268560 Offset: 0x2268560 VA: 0x2268560 Slot: 19
	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }
}

// Namespace: 
