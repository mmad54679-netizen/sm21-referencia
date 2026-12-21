// namespace: System.Collections.Generic
// kind: class
// source: dump.cs lines 110241-110265

public static class CollectionExtensions // TypeDefIndex: 1476
{
	// Methods

	[ExtensionAttribute] // RVA: 0xD9C078 Offset: 0xD9C078 VA: 0xD9C078
	// RVA: -1 Offset: -1
	public static TValue GetValueOrDefault<TKey, TValue>(IReadOnlyDictionary<TKey, TValue> dictionary, TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F4DCE8 Offset: 0x1F4DCE8 VA: 0x1F4DCE8
	|-CollectionExtensions.GetValueOrDefault<object, object>
	|-CollectionExtensions.GetValueOrDefault<string, LocalDataStoreSlot>
	*/

	[ExtensionAttribute] // RVA: 0xD9C088 Offset: 0xD9C088 VA: 0xD9C088
	// RVA: -1 Offset: -1
	public static TValue GetValueOrDefault<TKey, TValue>(IReadOnlyDictionary<TKey, TValue> dictionary, TKey key, TValue defaultValue) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F4DCFC Offset: 0x1F4DCFC VA: 0x1F4DCFC
	|-CollectionExtensions.GetValueOrDefault<object, object>
	*/
}

// Namespace: System.Collections.Generic
