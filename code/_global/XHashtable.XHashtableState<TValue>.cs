// namespace: (global)
// kind: class
// source: dump.cs lines 336967-337026

private sealed class XHashtable.XHashtableState<TValue> // TypeDefIndex: 5608
{
	// Fields
	private int[] buckets; // 0x0
	private XHashtable.XHashtableState.Entry<TValue>[] entries; // 0x0
	private int numEntries; // 0x0
	private XHashtable.ExtractKeyDelegate<TValue> extractKey; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(XHashtable.ExtractKeyDelegate<TValue> extractKey, int capacity) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20A7840 Offset: 0x20A7840 VA: 0x20A7840
	|-XHashtable.XHashtableState<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public XHashtable.XHashtableState<TValue> Resize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20A78F8 Offset: 0x20A78F8 VA: 0x20A78F8
	|-XHashtable.XHashtableState<object>.Resize
	*/

	// RVA: -1 Offset: -1
	public bool TryGetValue(string key, int index, int count, out TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20A7B9C Offset: 0x20A7B9C VA: 0x20A7B9C
	|-XHashtable.XHashtableState<object>.TryGetValue
	*/

	// RVA: -1 Offset: -1
	public bool TryAdd(TValue value, out TValue newValue) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20A7C80 Offset: 0x20A7C80 VA: 0x20A7C80
	|-XHashtable.XHashtableState<object>.TryAdd
	*/

	// RVA: -1 Offset: -1
	private bool FindEntry(int hashCode, string key, int index, int count, ref int entryIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20A7E60 Offset: 0x20A7E60 VA: 0x20A7E60
	|-XHashtable.XHashtableState<object>.FindEntry
	*/

	// RVA: -1 Offset: -1
	private static int ComputeHashCode(string key, int index, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20A8050 Offset: 0x20A8050 VA: 0x20A8050
	|-XHashtable.XHashtableState<object>.ComputeHashCode
	*/
}

// Namespace: 
