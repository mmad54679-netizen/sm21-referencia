// namespace: Newtonsoft.Json.Utilities
// kind: interface
// source: dump.cs lines 379209-379225

internal interface IWrappedDictionary : IDictionary, ICollection, IEnumerable // TypeDefIndex: 6797
{
	// Properties
	[NullableAttribute] // RVA: 0xE2182C Offset: 0xE2182C VA: 0xE2182C
	public abstract object UnderlyingDictionary { get; }

	// Methods

	[NullableContextAttribute] // RVA: 0xE1AD48 Offset: 0xE1AD48 VA: 0xE1AD48
	// RVA: -1 Offset: -1 Slot: 0
	public abstract object get_UnderlyingDictionary();
}

// Namespace: Newtonsoft.Json.Utilities
[DefaultMemberAttribute] // RVA: 0xE13440 Offset: 0xE13440 VA: 0xE13440
[NullableContextAttribute] // RVA: 0xE13440 Offset: 0xE13440 VA: 0xE13440
[NullableAttribute] // RVA: 0xE13440 Offset: 0xE13440 VA: 0xE13440
