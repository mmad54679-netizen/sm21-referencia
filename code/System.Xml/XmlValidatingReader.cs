// namespace: System.Xml
// kind: class
// source: dump.cs lines 182628-182723

public class XmlValidatingReader : XmlReader // TypeDefIndex: 1889
{
	// Fields
	private XmlValidatingReaderImpl impl; // 0x10

	// Properties
	public override XmlNodeType NodeType { get; }
	public override string LocalName { get; }
	public override string NamespaceURI { get; }
	public override string Prefix { get; }
	public override string Value { get; }
	public override int Depth { get; }
	public override string BaseURI { get; }
	public override bool IsEmptyElement { get; }
	public override int AttributeCount { get; }
	public override bool EOF { get; }
	public override ReadState ReadState { get; }
	public override XmlNameTable NameTable { get; }
	public bool Namespaces { get; }

	// Methods

	// RVA: 0x18C94C0 Offset: 0x18C94C0 VA: 0x18C94C0 Slot: 6
	public override XmlNodeType get_NodeType() { }

	// RVA: 0x18C94E0 Offset: 0x18C94E0 VA: 0x18C94E0 Slot: 8
	public override string get_LocalName() { }

	// RVA: 0x18C9500 Offset: 0x18C9500 VA: 0x18C9500 Slot: 9
	public override string get_NamespaceURI() { }

	// RVA: 0x18C9520 Offset: 0x18C9520 VA: 0x18C9520 Slot: 10
	public override string get_Prefix() { }

	// RVA: 0x18C9540 Offset: 0x18C9540 VA: 0x18C9540 Slot: 11
	public override string get_Value() { }

	// RVA: 0x18C9560 Offset: 0x18C9560 VA: 0x18C9560 Slot: 12
	public override int get_Depth() { }

	// RVA: 0x18C9580 Offset: 0x18C9580 VA: 0x18C9580 Slot: 13
	public override string get_BaseURI() { }

	// RVA: 0x18C95A4 Offset: 0x18C95A4 VA: 0x18C95A4 Slot: 14
	public override bool get_IsEmptyElement() { }

	// RVA: 0x18C95C8 Offset: 0x18C95C8 VA: 0x18C95C8 Slot: 21
	public override int get_AttributeCount() { }

	// RVA: 0x18C95EC Offset: 0x18C95EC VA: 0x18C95EC Slot: 22
	public override string GetAttribute(string name) { }

	// RVA: 0x18C9610 Offset: 0x18C9610 VA: 0x18C9610 Slot: 23
	public override string GetAttribute(string localName, string namespaceURI) { }

	// RVA: 0x18C9634 Offset: 0x18C9634 VA: 0x18C9634 Slot: 24
	public override string GetAttribute(int i) { }

	// RVA: 0x18C9658 Offset: 0x18C9658 VA: 0x18C9658 Slot: 25
	public override bool MoveToAttribute(string name) { }

	// RVA: 0x18C967C Offset: 0x18C967C VA: 0x18C967C Slot: 27
	public override bool MoveToFirstAttribute() { }

	// RVA: 0x18C96A0 Offset: 0x18C96A0 VA: 0x18C96A0 Slot: 28
	public override bool MoveToNextAttribute() { }

	// RVA: 0x18C96C4 Offset: 0x18C96C4 VA: 0x18C96C4 Slot: 29
	public override bool MoveToElement() { }

	// RVA: 0x18C96E8 Offset: 0x18C96E8 VA: 0x18C96E8 Slot: 30
	public override bool ReadAttributeValue() { }

	// RVA: 0x18C970C Offset: 0x18C970C VA: 0x18C970C Slot: 31
	public override bool Read() { }

	// RVA: 0x18C9730 Offset: 0x18C9730 VA: 0x18C9730 Slot: 32
	public override bool get_EOF() { }

	// RVA: 0x18C9754 Offset: 0x18C9754 VA: 0x18C9754 Slot: 34
	public override ReadState get_ReadState() { }

	// RVA: 0x18C9778 Offset: 0x18C9778 VA: 0x18C9778 Slot: 36
	public override XmlNameTable get_NameTable() { }

	// RVA: 0x18C979C Offset: 0x18C979C VA: 0x18C979C Slot: 37
	public override string LookupNamespace(string prefix) { }

	// RVA: 0x18C97D8 Offset: 0x18C97D8 VA: 0x18C97D8 Slot: 39
	public override void ResolveEntity() { }

	// RVA: 0x18C97FC Offset: 0x18C97FC VA: 0x18C97FC
	public bool get_Namespaces() { }
}

// Namespace: System.Xml
