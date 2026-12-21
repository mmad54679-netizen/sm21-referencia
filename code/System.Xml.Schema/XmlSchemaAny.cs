// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 201120-201177

public class XmlSchemaAny : XmlSchemaParticle // TypeDefIndex: 2299
{
	// Fields
	private string ns; // 0x78
	private XmlSchemaContentProcessing processContents; // 0x80
	private NamespaceList namespaceList; // 0x88

	// Properties
	[XmlAttributeAttribute] // RVA: 0xD9F178 Offset: 0xD9F178 VA: 0xD9F178
	public string Namespace { get; set; }
	[XmlAttributeAttribute] // RVA: 0xD9F1B0 Offset: 0xD9F1B0 VA: 0xD9F1B0
	[DefaultValueAttribute] // RVA: 0xD9F1B0 Offset: 0xD9F1B0 VA: 0xD9F1B0
	public XmlSchemaContentProcessing ProcessContents { set; }
	[XmlIgnoreAttribute] // RVA: 0xD9F24C Offset: 0xD9F24C VA: 0xD9F24C
	internal NamespaceList NamespaceList { get; }
	[XmlIgnoreAttribute] // RVA: 0xD9F25C Offset: 0xD9F25C VA: 0xD9F25C
	internal string ResolvedNamespace { get; }
	[XmlIgnoreAttribute] // RVA: 0xD9F26C Offset: 0xD9F26C VA: 0xD9F26C
	internal XmlSchemaContentProcessing ProcessContentsCorrect { get; }
	internal override string NameString { get; }

	// Methods

	// RVA: 0x1A73A64 Offset: 0x1A73A64 VA: 0x1A73A64
	public string get_Namespace() { }

	// RVA: 0x1A73A6C Offset: 0x1A73A6C VA: 0x1A73A6C
	public void set_Namespace(string value) { }

	// RVA: 0x1A73A74 Offset: 0x1A73A74 VA: 0x1A73A74
	public void set_ProcessContents(XmlSchemaContentProcessing value) { }

	// RVA: 0x1A73A7C Offset: 0x1A73A7C VA: 0x1A73A7C
	internal NamespaceList get_NamespaceList() { }

	// RVA: 0x1A73A84 Offset: 0x1A73A84 VA: 0x1A73A84
	internal string get_ResolvedNamespace() { }

	// RVA: 0x1A73AE0 Offset: 0x1A73AE0 VA: 0x1A73AE0
	internal XmlSchemaContentProcessing get_ProcessContentsCorrect() { }

	// RVA: 0x1A73AF4 Offset: 0x1A73AF4 VA: 0x1A73AF4 Slot: 15
	internal override string get_NameString() { }

	// RVA: 0x1A73F20 Offset: 0x1A73F20 VA: 0x1A73F20
	internal void BuildNamespaceList(string targetNamespace) { }

	// RVA: 0x1A73FA8 Offset: 0x1A73FA8 VA: 0x1A73FA8
	internal void BuildNamespaceListV1Compat(string targetNamespace) { }

	// RVA: 0x1A74044 Offset: 0x1A74044 VA: 0x1A74044
	internal bool Allows(XmlQualifiedName qname) { }

	// RVA: 0x1A74070 Offset: 0x1A74070 VA: 0x1A74070
	public void .ctor() { }
}

// Namespace: System.Xml.Schema
