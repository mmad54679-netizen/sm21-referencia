// namespace: System.Collections
// kind: class
// source: dump.cs lines 98718-98883

public class Hashtable : IDictionary, ICollection, IEnumerable, ISerializable, IDeserializationCallback, ICloneable // TypeDefIndex: 1428
{
	// Fields
	internal const int HashPrime = 101;
	private const int InitialSize = 3;
	private const string LoadFactorName = "LoadFactor";
	private const string VersionName = "Version";
	private const string ComparerName = "Comparer";
	private const string HashCodeProviderName = "HashCodeProvider";
	private const string HashSizeName = "HashSize";
	private const string KeysName = "Keys";
	private const string ValuesName = "Values";
	private const string KeyComparerName = "KeyComparer";
	private Hashtable.bucket[] buckets; // 0x10
	private int count; // 0x18
	private int occupancy; // 0x1C
	private int loadsize; // 0x20
	private float loadFactor; // 0x24
	private int version; // 0x28
	private bool isWriterInProgress; // 0x2C
	private ICollection keys; // 0x30
	private ICollection values; // 0x38
	private IEqualityComparer _keycomparer; // 0x40
	private object _syncRoot; // 0x48

	// Properties
	public virtual object Item { get; set; }
	public virtual bool IsReadOnly { get; }
	public virtual ICollection Keys { get; }
	public virtual ICollection Values { get; }
	public virtual object SyncRoot { get; }
	public virtual int Count { get; }

	// Methods

	// RVA: 0x20CDED8 Offset: 0x20CDED8 VA: 0x20CDED8
	internal void .ctor(bool trash) { }

	// RVA: 0x20CDEE0 Offset: 0x20CDEE0 VA: 0x20CDEE0
	public void .ctor() { }

	// RVA: 0x20CE190 Offset: 0x20CE190 VA: 0x20CE190
	public void .ctor(int capacity) { }

	// RVA: 0x20CDEEC Offset: 0x20CDEEC VA: 0x20CDEEC
	public void .ctor(int capacity, float loadFactor) { }

	[ObsoleteAttribute] // RVA: 0xD9AEB0 Offset: 0xD9AEB0 VA: 0xD9AEB0
	// RVA: 0x20CE198 Offset: 0x20CE198 VA: 0x20CE198
	public void .ctor(int capacity, float loadFactor, IHashCodeProvider hcp, IComparer comparer) { }

	// RVA: 0x20CE244 Offset: 0x20CE244 VA: 0x20CE244
	public void .ctor(int capacity, float loadFactor, IEqualityComparer equalityComparer) { }

	[ObsoleteAttribute] // RVA: 0xD9AEE8 Offset: 0xD9AEE8 VA: 0xD9AEE8
	// RVA: 0x20CE26C Offset: 0x20CE26C VA: 0x20CE26C
	public void .ctor(IHashCodeProvider hcp, IComparer comparer) { }

	// RVA: 0x20CE280 Offset: 0x20CE280 VA: 0x20CE280
	public void .ctor(IEqualityComparer equalityComparer) { }

	// RVA: 0x20CE2B0 Offset: 0x20CE2B0 VA: 0x20CE2B0
	public void .ctor(int capacity, IEqualityComparer equalityComparer) { }

	// RVA: 0x20CE2DC Offset: 0x20CE2DC VA: 0x20CE2DC
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x20CE374 Offset: 0x20CE374 VA: 0x20CE374
	private uint InitHash(object key, int hashsize, out uint seed, out uint incr) { }

	// RVA: 0x20CE3D4 Offset: 0x20CE3D4 VA: 0x20CE3D4 Slot: 21
	public virtual void Add(object key, object value) { }

	[ReliabilityContractAttribute] // RVA: 0xD9AF20 Offset: 0xD9AF20 VA: 0xD9AF20
	// RVA: 0x20CE8C0 Offset: 0x20CE8C0 VA: 0x20CE8C0 Slot: 22
	public virtual void Clear() { }

	// RVA: 0x20CE9E4 Offset: 0x20CE9E4 VA: 0x20CE9E4 Slot: 23
	public virtual object Clone() { }

	// RVA: 0x20CEB10 Offset: 0x20CEB10 VA: 0x20CEB10 Slot: 24
	public virtual bool Contains(object key) { }

	// RVA: 0x20CEB20 Offset: 0x20CEB20 VA: 0x20CEB20 Slot: 25
	public virtual bool ContainsKey(object key) { }

	// RVA: 0x20CECC0 Offset: 0x20CECC0 VA: 0x20CECC0
	private void CopyKeys(Array array, int arrayIndex) { }

	// RVA: 0x20CED6C Offset: 0x20CED6C VA: 0x20CED6C
	private void CopyEntries(Array array, int arrayIndex) { }

	// RVA: 0x20CEE74 Offset: 0x20CEE74 VA: 0x20CEE74 Slot: 26
	public virtual void CopyTo(Array array, int arrayIndex) { }

	// RVA: 0x20CF010 Offset: 0x20CF010 VA: 0x20CF010
	private void CopyValues(Array array, int arrayIndex) { }

	// RVA: 0x20CF0C8 Offset: 0x20CF0C8 VA: 0x20CF0C8 Slot: 27
	public virtual object get_Item(object key) { }

	// RVA: 0x20CF308 Offset: 0x20CF308 VA: 0x20CF308 Slot: 28
	public virtual void set_Item(object key, object value) { }

	// RVA: 0x20CF310 Offset: 0x20CF310 VA: 0x20CF310
	private void expand() { }

	// RVA: 0x20CF4F0 Offset: 0x20CF4F0 VA: 0x20CF4F0
	private void rehash() { }

	// RVA: 0x20CE9B4 Offset: 0x20CE9B4 VA: 0x20CE9B4
	private void UpdateVersion() { }

	[ReliabilityContractAttribute] // RVA: 0xD9AF38 Offset: 0xD9AF38 VA: 0xD9AF38
	// RVA: 0x20CF390 Offset: 0x20CF390 VA: 0x20CF390
	private void rehash(int newsize, bool forceNewHashCode) { }

	// RVA: 0x20CF5F4 Offset: 0x20CF5F4 VA: 0x20CF5F4 Slot: 17
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x20CF6BC Offset: 0x20CF6BC VA: 0x20CF6BC Slot: 29
	public virtual IDictionaryEnumerator GetEnumerator() { }

	// RVA: 0x20CF720 Offset: 0x20CF720 VA: 0x20CF720 Slot: 30
	protected virtual int GetHash(object key) { }

	// RVA: 0x20CF804 Offset: 0x20CF804 VA: 0x20CF804 Slot: 31
	public virtual bool get_IsReadOnly() { }

	// RVA: 0x20CF80C Offset: 0x20CF80C VA: 0x20CF80C Slot: 32
	protected virtual bool KeyEquals(object item, object key) { }

	// RVA: 0x20CF924 Offset: 0x20CF924 VA: 0x20CF924 Slot: 33
	public virtual ICollection get_Keys() { }

	// RVA: 0x20CF9C0 Offset: 0x20CF9C0 VA: 0x20CF9C0 Slot: 34
	public virtual ICollection get_Values() { }

	[ReliabilityContractAttribute] // RVA: 0xD9AF50 Offset: 0xD9AF50 VA: 0xD9AF50
	// RVA: 0x20CE3DC Offset: 0x20CE3DC VA: 0x20CE3DC
	private void Insert(object key, object nvalue, bool add) { }

	// RVA: 0x20CF510 Offset: 0x20CF510 VA: 0x20CF510
	private void putEntry(Hashtable.bucket[] newBuckets, object key, object nvalue, int hashcode) { }

	[ReliabilityContractAttribute] // RVA: 0xD9AF68 Offset: 0xD9AF68 VA: 0xD9AF68
	// RVA: 0x20CFA5C Offset: 0x20CFA5C VA: 0x20CFA5C Slot: 35
	public virtual void Remove(object key) { }

	// RVA: 0x20CFCC0 Offset: 0x20CFCC0 VA: 0x20CFCC0 Slot: 36
	public virtual object get_SyncRoot() { }

	// RVA: 0x20CFD38 Offset: 0x20CFD38 VA: 0x20CFD38 Slot: 37
	public virtual int get_Count() { }

	// RVA: 0x20CFD40 Offset: 0x20CFD40 VA: 0x20CFD40
	public static Hashtable Synchronized(Hashtable table) { }

	// RVA: 0x20CFE10 Offset: 0x20CFE10 VA: 0x20CFE10 Slot: 38
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x20D02D0 Offset: 0x20D02D0 VA: 0x20D02D0 Slot: 39
	public virtual void OnDeserialization(object sender) { }
}

// Namespace: 
