// namespace: Newtonsoft.Json.Serialization
// kind: class
// source: dump.cs lines 382154-382182

internal static class CachedAttributeGetter<T> // TypeDefIndex: 6867
{
	// Fields
	[NullableAttribute] // RVA: 0xE17274 Offset: 0xE17274 VA: 0xE17274
	private static readonly ThreadSafeStore<object, T> TypeAttributeCache; // 0x0

	// Methods

	[NullableContextAttribute] // RVA: 0xE1B4E0 Offset: 0xE1B4E0 VA: 0xE1B4E0
	// RVA: -1 Offset: -1
	public static T GetAttribute(object type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204DAD8 Offset: 0x204DAD8 VA: 0x204DAD8
	|-CachedAttributeGetter<object>.GetAttribute
	|-CachedAttributeGetter<DataContractAttribute>.GetAttribute
	|-CachedAttributeGetter<DataMemberAttribute>.GetAttribute
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x204DC30 Offset: 0x204DC30 VA: 0x204DC30
	|-CachedAttributeGetter<object>..cctor
	*/
}

// Namespace: Newtonsoft.Json.Serialization
