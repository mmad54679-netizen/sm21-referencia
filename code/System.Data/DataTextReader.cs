// namespace: System.Data
// kind: class
// source: dump.cs lines 328807-328948

internal sealed class DataTextReader : XmlReader // TypeDefIndex: 5440
{
	// Fields
	private XmlReader _xmlreader; // 0x10

	// Properties
	public override XmlReaderSettings Settings { get; }
	public override XmlNodeType NodeType { get; }
	public override string Name { get; }
	public override string LocalName { get; }
	public override string NamespaceURI { get; }
	public override string Prefix { get; }
	public override string Value { get; }
	public override int Depth { get; }
	public override string BaseURI { get; }
	public override bool IsEmptyElement { get; }
	public override bool IsDefault { get; }
	public override char QuoteChar { get; }
	public override XmlSpace XmlSpace { get; }
	public override string XmlLang { get; }
	public override int AttributeCount { get; }
	public override bool EOF { get; }
	public override ReadState ReadState { get; }
	public override XmlNameTable NameTable { get; }
	public override bool CanResolveEntity { get; }
	public override bool CanReadValueChunk { get; }

	// Methods

	// RVA: 0x1F79358 Offset: 0x1F79358 VA: 0x1F79358
	internal static XmlReader CreateReader(XmlReader xr) { }

	// RVA: 0x1F793B8 Offset: 0x1F793B8 VA: 0x1F793B8
	private void .ctor(XmlReader input) { }

	// RVA: 0x1F79434 Offset: 0x1F79434 VA: 0x1F79434 Slot: 5
	public override XmlReaderSettings get_Settings() { }

	// RVA: 0x1F79454 Offset: 0x1F79454 VA: 0x1F79454 Slot: 6
	public override XmlNodeType get_NodeType() { }

	// RVA: 0x1F79474 Offset: 0x1F79474 VA: 0x1F79474 Slot: 7
	public override string get_Name() { }

	// RVA: 0x1F79494 Offset: 0x1F79494 VA: 0x1F79494 Slot: 8
	public override string get_LocalName() { }

	// RVA: 0x1F794B4 Offset: 0x1F794B4 VA: 0x1F794B4 Slot: 9
	public override string get_NamespaceURI() { }

	// RVA: 0x1F794D4 Offset: 0x1F794D4 VA: 0x1F794D4 Slot: 10
	public override string get_Prefix() { }

	// RVA: 0x1F794F4 Offset: 0x1F794F4 VA: 0x1F794F4 Slot: 11
	public override string get_Value() { }

	// RVA: 0x1F79514 Offset: 0x1F79514 VA: 0x1F79514 Slot: 12
	public override int get_Depth() { }

	// RVA: 0x1F79534 Offset: 0x1F79534 VA: 0x1F79534 Slot: 13
	public override string get_BaseURI() { }

	// RVA: 0x1F79558 Offset: 0x1F79558 VA: 0x1F79558 Slot: 14
	public override bool get_IsEmptyElement() { }

	// RVA: 0x1F7957C Offset: 0x1F7957C VA: 0x1F7957C Slot: 15
	public override bool get_IsDefault() { }

	// RVA: 0x1F795A0 Offset: 0x1F795A0 VA: 0x1F795A0 Slot: 16
	public override char get_QuoteChar() { }

	// RVA: 0x1F795C4 Offset: 0x1F795C4 VA: 0x1F795C4 Slot: 17
	public override XmlSpace get_XmlSpace() { }

	// RVA: 0x1F795E8 Offset: 0x1F795E8 VA: 0x1F795E8 Slot: 18
	public override string get_XmlLang() { }

	// RVA: 0x1F7960C Offset: 0x1F7960C VA: 0x1F7960C Slot: 21
	public override int get_AttributeCount() { }

	// RVA: 0x1F79630 Offset: 0x1F79630 VA: 0x1F79630 Slot: 22
	public override string GetAttribute(string name) { }

	// RVA: 0x1F79654 Offset: 0x1F79654 VA: 0x1F79654 Slot: 23
	public override string GetAttribute(string localName, string namespaceURI) { }

	// RVA: 0x1F79678 Offset: 0x1F79678 VA: 0x1F79678 Slot: 24
	public override string GetAttribute(int i) { }

	// RVA: 0x1F7969C Offset: 0x1F7969C VA: 0x1F7969C Slot: 25
	public override bool MoveToAttribute(string name) { }

	// RVA: 0x1F796C0 Offset: 0x1F796C0 VA: 0x1F796C0 Slot: 26
	public override void MoveToAttribute(int i) { }

	// RVA: 0x1F796E4 Offset: 0x1F796E4 VA: 0x1F796E4 Slot: 27
	public override bool MoveToFirstAttribute() { }

	// RVA: 0x1F79708 Offset: 0x1F79708 VA: 0x1F79708 Slot: 28
	public override bool MoveToNextAttribute() { }

	// RVA: 0x1F7972C Offset: 0x1F7972C VA: 0x1F7972C Slot: 29
	public override bool MoveToElement() { }

	// RVA: 0x1F79750 Offset: 0x1F79750 VA: 0x1F79750 Slot: 30
	public override bool ReadAttributeValue() { }

	// RVA: 0x1F79774 Offset: 0x1F79774 VA: 0x1F79774 Slot: 31
	public override bool Read() { }

	// RVA: 0x1F79798 Offset: 0x1F79798 VA: 0x1F79798 Slot: 32
	public override bool get_EOF() { }

	// RVA: 0x1F797BC Offset: 0x1F797BC VA: 0x1F797BC Slot: 33
	public override void Close() { }

	// RVA: 0x1F797E0 Offset: 0x1F797E0 VA: 0x1F797E0 Slot: 34
	public override ReadState get_ReadState() { }

	// RVA: 0x1F79804 Offset: 0x1F79804 VA: 0x1F79804 Slot: 35
	public override void Skip() { }

	// RVA: 0x1F79828 Offset: 0x1F79828 VA: 0x1F79828 Slot: 36
	public override XmlNameTable get_NameTable() { }

	// RVA: 0x1F7984C Offset: 0x1F7984C VA: 0x1F7984C Slot: 37
	public override string LookupNamespace(string prefix) { }

	// RVA: 0x1F79870 Offset: 0x1F79870 VA: 0x1F79870 Slot: 38
	public override bool get_CanResolveEntity() { }

	// RVA: 0x1F79894 Offset: 0x1F79894 VA: 0x1F79894 Slot: 39
	public override void ResolveEntity() { }

	// RVA: 0x1F798B8 Offset: 0x1F798B8 VA: 0x1F798B8 Slot: 40
	public override bool get_CanReadValueChunk() { }

	// RVA: 0x1F798DC Offset: 0x1F798DC VA: 0x1F798DC Slot: 42
	public override string ReadString() { }
}

// Namespace: System.Data.SqlTypes
