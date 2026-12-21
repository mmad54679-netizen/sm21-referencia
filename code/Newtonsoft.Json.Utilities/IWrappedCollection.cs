// namespace: Newtonsoft.Json.Utilities
// kind: interface
// source: dump.cs lines 378598-378613

internal interface IWrappedCollection : IList, ICollection, IEnumerable // TypeDefIndex: 6786
{
	// Properties
	[NullableAttribute] // RVA: 0xE21818 Offset: 0xE21818 VA: 0xE21818
	public abstract object UnderlyingCollection { get; }

	// Methods

	[NullableContextAttribute] // RVA: 0xE1ACDC Offset: 0xE1ACDC VA: 0xE1ACDC
	// RVA: -1 Offset: -1 Slot: 0
	public abstract object get_UnderlyingCollection();
}

// Namespace: Newtonsoft.Json.Utilities
[NullableContextAttribute] // RVA: 0xE132CC Offset: 0xE132CC VA: 0xE132CC
[NullableAttribute] // RVA: 0xE132CC Offset: 0xE132CC VA: 0xE132CC
