// namespace: System.Collections
// kind: class
// source: dump.cs lines 99652-99785

public class SortedList : IDictionary, ICollection, IEnumerable, ICloneable // TypeDefIndex: 1456
{
	// Fields
	private object[] keys; // 0x10
	private object[] values; // 0x18
	private int _size; // 0x20
	private int version; // 0x24
	private IComparer comparer; // 0x28
	private SortedList.KeyList keyList; // 0x30
	private SortedList.ValueList valueList; // 0x38
	private object _syncRoot; // 0x40
	private const int _defaultCapacity = 16;
	private static object[] emptyArray; // 0x0

	// Properties
	public virtual int Capacity { get; set; }
	public virtual int Count { get; }
	public virtual ICollection Keys { get; }
	public virtual ICollection Values { get; }
	public virtual bool IsReadOnly { get; }
	public virtual object SyncRoot { get; }
	public virtual object Item { get; set; }

	// Methods

	// RVA: 0x20D481C Offset: 0x20D481C VA: 0x20D481C
	public void .ctor() { }

	// RVA: 0x20D4844 Offset: 0x20D4844 VA: 0x20D4844
	private void Init() { }

	// RVA: 0x20D491C Offset: 0x20D491C VA: 0x20D491C
	public void .ctor(int initialCapacity) { }

	// RVA: 0x20D4A4C Offset: 0x20D4A4C VA: 0x20D4A4C
	public void .ctor(IComparer comparer) { }

	// RVA: 0x20D4A84 Offset: 0x20D4A84 VA: 0x20D4A84
	public void .ctor(IComparer comparer, int capacity) { }

	// RVA: 0x20D4ABC Offset: 0x20D4ABC VA: 0x20D4ABC Slot: 19
	public virtual void Add(object key, object value) { }

	// RVA: 0x20D4DA0 Offset: 0x20D4DA0 VA: 0x20D4DA0 Slot: 20
	public virtual int get_Capacity() { }

	// RVA: 0x20D4DBC Offset: 0x20D4DBC VA: 0x20D4DBC Slot: 21
	public virtual void set_Capacity(int value) { }

	// RVA: 0x20D4F60 Offset: 0x20D4F60 VA: 0x20D4F60 Slot: 22
	public virtual int get_Count() { }

	// RVA: 0x20D4F68 Offset: 0x20D4F68 VA: 0x20D4F68 Slot: 23
	public virtual ICollection get_Keys() { }

	// RVA: 0x20D4F78 Offset: 0x20D4F78 VA: 0x20D4F78 Slot: 24
	public virtual ICollection get_Values() { }

	// RVA: 0x20D4F88 Offset: 0x20D4F88 VA: 0x20D4F88 Slot: 25
	public virtual bool get_IsReadOnly() { }

	// RVA: 0x20D4F90 Offset: 0x20D4F90 VA: 0x20D4F90 Slot: 26
	public virtual object get_SyncRoot() { }

	// RVA: 0x20D5008 Offset: 0x20D5008 VA: 0x20D5008 Slot: 27
	public virtual void Clear() { }

	// RVA: 0x20D5058 Offset: 0x20D5058 VA: 0x20D5058 Slot: 28
	public virtual object Clone() { }

	// RVA: 0x20D511C Offset: 0x20D511C VA: 0x20D511C Slot: 29
	public virtual bool Contains(object key) { }

	// RVA: 0x20D5144 Offset: 0x20D5144 VA: 0x20D5144 Slot: 30
	public virtual bool ContainsKey(object key) { }

	// RVA: 0x20D516C Offset: 0x20D516C VA: 0x20D516C Slot: 31
	public virtual bool ContainsValue(object value) { }

	// RVA: 0x20D5194 Offset: 0x20D5194 VA: 0x20D5194 Slot: 32
	public virtual void CopyTo(Array array, int arrayIndex) { }

	// RVA: 0x20D53F0 Offset: 0x20D53F0 VA: 0x20D53F0
	private void EnsureCapacity(int min) { }

	// RVA: 0x20D543C Offset: 0x20D543C VA: 0x20D543C Slot: 33
	public virtual object GetByIndex(int index) { }

	// RVA: 0x20D5530 Offset: 0x20D5530 VA: 0x20D5530 Slot: 17
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x20D5614 Offset: 0x20D5614 VA: 0x20D5614 Slot: 34
	public virtual IDictionaryEnumerator GetEnumerator() { }

	// RVA: 0x20D568C Offset: 0x20D568C VA: 0x20D568C Slot: 35
	public virtual object GetKey(int index) { }

	// RVA: 0x20D5780 Offset: 0x20D5780 VA: 0x20D5780 Slot: 36
	public virtual IList GetKeyList() { }

	// RVA: 0x20D581C Offset: 0x20D581C VA: 0x20D581C Slot: 37
	public virtual IList GetValueList() { }

	// RVA: 0x20D58B8 Offset: 0x20D58B8 VA: 0x20D58B8 Slot: 38
	public virtual object get_Item(object key) { }

	// RVA: 0x20D591C Offset: 0x20D591C VA: 0x20D591C Slot: 39
	public virtual void set_Item(object key, object value) { }

	// RVA: 0x20D5A6C Offset: 0x20D5A6C VA: 0x20D5A6C Slot: 40
	public virtual int IndexOfKey(object key) { }

	// RVA: 0x20D5B3C Offset: 0x20D5B3C VA: 0x20D5B3C Slot: 41
	public virtual int IndexOfValue(object value) { }

	// RVA: 0x20D4C64 Offset: 0x20D4C64 VA: 0x20D4C64
	private void Insert(int index, object key, object value) { }

	// RVA: 0x20D5BA4 Offset: 0x20D5BA4 VA: 0x20D5BA4 Slot: 42
	public virtual void RemoveAt(int index) { }

	// RVA: 0x20D5D18 Offset: 0x20D5D18 VA: 0x20D5D18 Slot: 43
	public virtual void Remove(object key) { }

	// RVA: 0x20D5D68 Offset: 0x20D5D68 VA: 0x20D5D68
	public static SortedList Synchronized(SortedList list) { }

	// RVA: 0x20D5EAC Offset: 0x20D5EAC VA: 0x20D5EAC
	private static void .cctor() { }
}

// Namespace: 
[DefaultMemberAttribute] // RVA: 0xD93D78 Offset: 0xD93D78 VA: 0xD93D78
[Serializable]
