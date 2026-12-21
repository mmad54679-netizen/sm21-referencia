// namespace: System.Collections
// kind: class
// source: dump.cs lines 97884-98008

public class ArrayList : IList, ICollection, IEnumerable, ICloneable // TypeDefIndex: 1413
{
	// Fields
	private object[] _items; // 0x10
	private int _size; // 0x18
	private int _version; // 0x1C
	private object _syncRoot; // 0x20
	private static readonly object[] emptyArray; // 0x0

	// Properties
	public virtual int Capacity { set; }
	public virtual int Count { get; }
	public virtual bool IsFixedSize { get; }
	public virtual bool IsReadOnly { get; }
	public virtual object SyncRoot { get; }
	public virtual object Item { get; set; }

	// Methods

	// RVA: 0x20012D0 Offset: 0x20012D0 VA: 0x20012D0
	public void .ctor() { }

	// RVA: 0x200134C Offset: 0x200134C VA: 0x200134C
	public void .ctor(int capacity) { }

	// RVA: 0x200148C Offset: 0x200148C VA: 0x200148C
	public void .ctor(ICollection c) { }

	// RVA: 0x200161C Offset: 0x200161C VA: 0x200161C Slot: 20
	public virtual void set_Capacity(int value) { }

	// RVA: 0x2001738 Offset: 0x2001738 VA: 0x2001738 Slot: 21
	public virtual int get_Count() { }

	// RVA: 0x2001740 Offset: 0x2001740 VA: 0x2001740 Slot: 22
	public virtual bool get_IsFixedSize() { }

	// RVA: 0x2001748 Offset: 0x2001748 VA: 0x2001748 Slot: 23
	public virtual bool get_IsReadOnly() { }

	// RVA: 0x2001750 Offset: 0x2001750 VA: 0x2001750 Slot: 24
	public virtual object get_SyncRoot() { }

	// RVA: 0x20017C8 Offset: 0x20017C8 VA: 0x20017C8 Slot: 25
	public virtual object get_Item(int index) { }

	// RVA: 0x20018A8 Offset: 0x20018A8 VA: 0x20018A8 Slot: 26
	public virtual void set_Item(int index, object value) { }

	// RVA: 0x20019BC Offset: 0x20019BC VA: 0x20019BC
	public static ArrayList Adapter(IList list) { }

	// RVA: 0x2001AD4 Offset: 0x2001AD4 VA: 0x2001AD4 Slot: 27
	public virtual int Add(object value) { }

	// RVA: 0x2001BE0 Offset: 0x2001BE0 VA: 0x2001BE0 Slot: 28
	public virtual void AddRange(ICollection c) { }

	// RVA: 0x2001BFC Offset: 0x2001BFC VA: 0x2001BFC Slot: 29
	public virtual void Clear() { }

	// RVA: 0x2001C40 Offset: 0x2001C40 VA: 0x2001C40 Slot: 30
	public virtual object Clone() { }

	// RVA: 0x2001CDC Offset: 0x2001CDC VA: 0x2001CDC Slot: 31
	public virtual bool Contains(object item) { }

	// RVA: 0x2001DB0 Offset: 0x2001DB0 VA: 0x2001DB0 Slot: 32
	public virtual void CopyTo(Array array) { }

	// RVA: 0x2001DC4 Offset: 0x2001DC4 VA: 0x2001DC4 Slot: 33
	public virtual void CopyTo(Array array, int arrayIndex) { }

	// RVA: 0x2001E88 Offset: 0x2001E88 VA: 0x2001E88 Slot: 34
	public virtual void CopyTo(int index, Array array, int arrayIndex, int count) { }

	// RVA: 0x2001B88 Offset: 0x2001B88 VA: 0x2001B88
	private void EnsureCapacity(int min) { }

	// RVA: 0x2001F78 Offset: 0x2001F78 VA: 0x2001F78 Slot: 35
	public virtual IEnumerator GetEnumerator() { }

	// RVA: 0x20020E0 Offset: 0x20020E0 VA: 0x20020E0 Slot: 36
	public virtual int IndexOf(object value) { }

	// RVA: 0x20020F4 Offset: 0x20020F4 VA: 0x20020F4 Slot: 37
	public virtual void Insert(int index, object value) { }

	// RVA: 0x200224C Offset: 0x200224C VA: 0x200224C Slot: 38
	public virtual void InsertRange(int index, ICollection c) { }

	// RVA: 0x20024A8 Offset: 0x20024A8 VA: 0x20024A8
	public static IList ReadOnly(IList list) { }

	// RVA: 0x2002548 Offset: 0x2002548 VA: 0x2002548
	public static ArrayList ReadOnly(ArrayList list) { }

	// RVA: 0x20025E8 Offset: 0x20025E8 VA: 0x20025E8 Slot: 39
	public virtual void Remove(object obj) { }

	// RVA: 0x2002638 Offset: 0x2002638 VA: 0x2002638 Slot: 40
	public virtual void RemoveAt(int index) { }

	// RVA: 0x200274C Offset: 0x200274C VA: 0x200274C Slot: 41
	public virtual void RemoveRange(int index, int count) { }

	// RVA: 0x20028FC Offset: 0x20028FC VA: 0x20028FC Slot: 42
	public virtual void Sort(IComparer comparer) { }

	// RVA: 0x200294C Offset: 0x200294C VA: 0x200294C Slot: 43
	public virtual void Sort(int index, int count, IComparer comparer) { }

	// RVA: 0x2002AB0 Offset: 0x2002AB0 VA: 0x2002AB0 Slot: 44
	public virtual object[] ToArray() { }

	// RVA: 0x2002B28 Offset: 0x2002B28 VA: 0x2002B28 Slot: 45
	public virtual Array ToArray(Type type) { }

	// RVA: 0x2002C48 Offset: 0x2002C48 VA: 0x2002C48
	private static void .cctor() { }
}

// Namespace: 
[DefaultMemberAttribute] // RVA: 0xD9372C Offset: 0xD9372C VA: 0xD9372C
[Serializable]
