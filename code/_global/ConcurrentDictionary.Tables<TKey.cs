// namespace: (global)
// kind: class
// source: dump.cs lines 110007-110029

private sealed class ConcurrentDictionary.Tables<TKey, TValue> // TypeDefIndex: 1471
{
	// Fields
	internal readonly ConcurrentDictionary.Node<TKey, TValue>[] _buckets; // 0x0
	internal readonly object[] _locks; // 0x0
	internal int[] _countPerLock; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(ConcurrentDictionary.Node<TKey, TValue>[] buckets, object[] locks, int[] countPerLock) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2798774 Offset: 0x2798774 VA: 0x2798774
	|-ConcurrentDictionary.Tables<StructMultiKey<object, object>, object>..ctor
	|
	|-RVA: 0x27987C0 Offset: 0x27987C0 VA: 0x27987C0
	|-ConcurrentDictionary.Tables<object, object>..ctor
	*/
}

// Namespace: 
[Serializable]
