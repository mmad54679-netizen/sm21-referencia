// namespace: System.Collections.Specialized
// kind: class
// source: dump.cs lines 225543-225630

public abstract class NameObjectCollectionBase : ICollection, IEnumerable, ISerializable, IDeserializationCallback // TypeDefIndex: 3004
{
	// Fields
	private bool _readOnly; // 0x10
	private ArrayList _entriesArray; // 0x18
	private IEqualityComparer _keyComparer; // 0x20
	private Hashtable _entriesTable; // 0x28
	private NameObjectCollectionBase.NameObjectEntry _nullKeyEntry; // 0x30
	private SerializationInfo _serializationInfo; // 0x38
	private int _version; // 0x40
	private object _syncRoot; // 0x48
	private static StringComparer defaultComparer; // 0x0

	// Properties
	protected bool IsReadOnly { get; }
	public virtual int Count { get; }
	private object System.Collections.ICollection.SyncRoot { get; }

	// Methods

	// RVA: 0x22642A4 Offset: 0x22642A4 VA: 0x22642A4
	protected void .ctor() { }

	// RVA: 0x2264314 Offset: 0x2264314 VA: 0x2264314
	protected void .ctor(IEqualityComparer equalityComparer) { }

	// RVA: 0x2264454 Offset: 0x2264454 VA: 0x2264454
	protected void .ctor(int capacity, IEqualityComparer equalityComparer) { }

	// RVA: 0x2264538 Offset: 0x2264538 VA: 0x2264538
	internal void .ctor(DBNull dummy) { }

	// RVA: 0x2264540 Offset: 0x2264540 VA: 0x2264540
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x226456C Offset: 0x226456C VA: 0x226456C Slot: 10
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x2264AA0 Offset: 0x2264AA0 VA: 0x2264AA0 Slot: 11
	public virtual void OnDeserialization(object sender) { }

	// RVA: 0x22643AC Offset: 0x22643AC VA: 0x22643AC
	private void Reset() { }

	// RVA: 0x2264484 Offset: 0x2264484 VA: 0x2264484
	private void Reset(int capacity) { }

	// RVA: 0x2265240 Offset: 0x2265240 VA: 0x2265240
	private NameObjectCollectionBase.NameObjectEntry FindEntry(string key) { }

	// RVA: 0x2265308 Offset: 0x2265308 VA: 0x2265308
	protected bool get_IsReadOnly() { }

	// RVA: 0x22650F0 Offset: 0x22650F0 VA: 0x22650F0
	protected void BaseAdd(string name, object value) { }

	// RVA: 0x2265348 Offset: 0x2265348 VA: 0x2265348
	protected void BaseRemove(string name) { }

	// RVA: 0x22655F8 Offset: 0x22655F8 VA: 0x22655F8
	protected object BaseGet(string name) { }

	// RVA: 0x2265614 Offset: 0x2265614 VA: 0x2265614
	protected void BaseSet(string name, object value) { }

	// RVA: 0x22656E8 Offset: 0x22656E8 VA: 0x22656E8
	protected object BaseGet(int index) { }

	// RVA: 0x226554C Offset: 0x226554C VA: 0x226554C
	protected string BaseGetKey(int index) { }

	// RVA: 0x2265794 Offset: 0x2265794 VA: 0x2265794 Slot: 12
	public virtual IEnumerator GetEnumerator() { }

	// RVA: 0x2265838 Offset: 0x2265838 VA: 0x2265838 Slot: 13
	public virtual int get_Count() { }

	// RVA: 0x226585C Offset: 0x226585C VA: 0x226585C Slot: 4
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	// RVA: 0x2265B6C Offset: 0x2265B6C VA: 0x2265B6C Slot: 6
	private object System.Collections.ICollection.get_SyncRoot() { }

	// RVA: 0x2265BE8 Offset: 0x2265BE8 VA: 0x2265BE8
	private static void .cctor() { }
}

// Namespace: 
