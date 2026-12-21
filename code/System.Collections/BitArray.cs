// namespace: System.Collections
// kind: class
// source: dump.cs lines 98304-98370

public sealed class BitArray : ICollection, IEnumerable, ICloneable // TypeDefIndex: 1419
{
	// Fields
	private int[] m_array; // 0x10
	private int m_length; // 0x18
	private int _version; // 0x1C
	private object _syncRoot; // 0x20

	// Properties
	public bool Item { get; set; }
	public int Length { get; set; }
	public int Count { get; }
	public object SyncRoot { get; }

	// Methods

	// RVA: 0x20C9B00 Offset: 0x20C9B00 VA: 0x20C9B00
	private void .ctor() { }

	// RVA: 0x20C9B08 Offset: 0x20C9B08 VA: 0x20C9B08
	public void .ctor(int length) { }

	// RVA: 0x20C9B10 Offset: 0x20C9B10 VA: 0x20C9B10
	public void .ctor(int length, bool defaultValue) { }

	// RVA: 0x20C9C6C Offset: 0x20C9C6C VA: 0x20C9C6C
	public void .ctor(int[] values) { }

	// RVA: 0x20C9E08 Offset: 0x20C9E08 VA: 0x20C9E08
	public bool get_Item(int index) { }

	// RVA: 0x20C9F04 Offset: 0x20C9F04 VA: 0x20C9F04
	public void set_Item(int index, bool value) { }

	// RVA: 0x20C9E0C Offset: 0x20C9E0C VA: 0x20C9E0C
	public bool Get(int index) { }

	// RVA: 0x20C9F0C Offset: 0x20C9F0C VA: 0x20C9F0C
	public void Set(int index, bool value) { }

	// RVA: 0x20CA020 Offset: 0x20CA020 VA: 0x20CA020
	public int get_Length() { }

	// RVA: 0x20CA028 Offset: 0x20CA028 VA: 0x20CA028
	public void set_Length(int value) { }

	// RVA: 0x20CA204 Offset: 0x20CA204 VA: 0x20CA204 Slot: 4
	public void CopyTo(Array array, int index) { }

	// RVA: 0x20CA590 Offset: 0x20CA590 VA: 0x20CA590 Slot: 5
	public int get_Count() { }

	// RVA: 0x20CA598 Offset: 0x20CA598 VA: 0x20CA598 Slot: 8
	public object Clone() { }

	// RVA: 0x20CA61C Offset: 0x20CA61C VA: 0x20CA61C Slot: 6
	public object get_SyncRoot() { }

	// RVA: 0x20CA694 Offset: 0x20CA694 VA: 0x20CA694 Slot: 7
	public IEnumerator GetEnumerator() { }

	// RVA: 0x20C9C50 Offset: 0x20C9C50 VA: 0x20C9C50
	private static int GetArrayLength(int n, int div) { }
}

// Namespace: 
[Serializable]
