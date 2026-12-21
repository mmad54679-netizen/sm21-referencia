// namespace: Newtonsoft.Json.Converters
// kind: interface
// source: dump.cs lines 388867-388885

internal interface IXmlElement : IXmlNode // TypeDefIndex: 7003
{
	// Properties
	public abstract bool IsEmpty { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void SetAttributeNode(IXmlNode attribute);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract string GetPrefixOfNamespace(string namespaceUri);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract bool get_IsEmpty();
}

// Namespace: Newtonsoft.Json.Converters
[NullableContextAttribute] // RVA: 0xE154C8 Offset: 0xE154C8 VA: 0xE154C8
