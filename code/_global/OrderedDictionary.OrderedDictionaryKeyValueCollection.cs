// namespace: (global)
// kind: class
// source: dump.cs lines 225980-226010

private class OrderedDictionary.OrderedDictionaryKeyValueCollection : ICollection, IEnumerable // TypeDefIndex: 3014
{
	// Fields
	private ArrayList _objects; // 0x10
	private bool isKeys; // 0x18

	// Properties
	private int System.Collections.ICollection.Count { get; }
	private object System.Collections.ICollection.SyncRoot { get; }

	// Methods

	// RVA: 0x22676E8 Offset: 0x22676E8 VA: 0x22676E8
	public void .ctor(ArrayList array, bool isKeys) { }

	// RVA: 0x2268C14 Offset: 0x2268C14 VA: 0x2268C14 Slot: 4
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }

	// RVA: 0x2268F1C Offset: 0x2268F1C VA: 0x2268F1C Slot: 5
	private int System.Collections.ICollection.get_Count() { }

	// RVA: 0x2268F40 Offset: 0x2268F40 VA: 0x2268F40 Slot: 6
	private object System.Collections.ICollection.get_SyncRoot() { }

	// RVA: 0x2268F64 Offset: 0x2268F64 VA: 0x2268F64 Slot: 7
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
}

// Namespace: System.Collections.Specialized
[DefaultMemberAttribute] // RVA: 0xDA3D90 Offset: 0xDA3D90 VA: 0xDA3D90
[Serializable]
