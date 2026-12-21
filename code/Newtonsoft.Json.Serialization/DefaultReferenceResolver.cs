// namespace: Newtonsoft.Json.Serialization
// kind: class
// source: dump.cs lines 382629-382657

internal class DefaultReferenceResolver : IReferenceResolver // TypeDefIndex: 6880
{
	// Fields
	private int _referenceCount; // 0x10

	// Methods

	// RVA: 0x1ADA888 Offset: 0x1ADA888 VA: 0x1ADA888
	private BidirectionalDictionary<string, object> GetMappings(object context) { }

	// RVA: 0x1ADA988 Offset: 0x1ADA988 VA: 0x1ADA988 Slot: 4
	public object ResolveReference(object context, string reference) { }

	// RVA: 0x1ADAA04 Offset: 0x1ADAA04 VA: 0x1ADAA04 Slot: 5
	public string GetReference(object context, object value) { }

	// RVA: 0x1ADAAF8 Offset: 0x1ADAAF8 VA: 0x1ADAAF8 Slot: 7
	public void AddReference(object context, string reference, object value) { }

	// RVA: 0x1ADAB6C Offset: 0x1ADAB6C VA: 0x1ADAB6C Slot: 6
	public bool IsReferenced(object context, object value) { }

	// RVA: 0x1ADABE8 Offset: 0x1ADABE8 VA: 0x1ADABE8
	public void .ctor() { }
}

// Namespace: Newtonsoft.Json.Serialization
[NullableAttribute] // RVA: 0xE13F78 Offset: 0xE13F78 VA: 0xE13F78
[NullableContextAttribute] // RVA: 0xE13F78 Offset: 0xE13F78 VA: 0xE13F78
