// namespace: System.Xml
// kind: class
// source: dump.cs lines 185841-185917

public class XmlDocumentType : XmlLinkedNode // TypeDefIndex: 1940
{
	// Fields
	private string name; // 0x20
	private string publicId; // 0x28
	private string systemId; // 0x30
	private string internalSubset; // 0x38
	private bool namespaces; // 0x40
	private XmlNamedNodeMap entities; // 0x48
	private XmlNamedNodeMap notations; // 0x50
	private SchemaInfo schemaInfo; // 0x58

	// Properties
	public override string Name { get; }
	public override string LocalName { get; }
	public override XmlNodeType NodeType { get; }
	public override bool IsReadOnly { get; }
	public XmlNamedNodeMap Entities { get; }
	public XmlNamedNodeMap Notations { get; }
	public string PublicId { get; }
	public string SystemId { get; }
	public string InternalSubset { get; }
	internal bool ParseWithNamespaces { get; }
	internal SchemaInfo DtdSchemaInfo { get; set; }

	// Methods

	// RVA: 0x1C372E4 Offset: 0x1C372E4 VA: 0x1C372E4
	protected internal void .ctor(string name, string publicId, string systemId, string internalSubset, XmlDocument doc) { }

	// RVA: 0x1C3B03C Offset: 0x1C3B03C VA: 0x1C3B03C Slot: 8
	public override string get_Name() { }

	// RVA: 0x1C3B044 Offset: 0x1C3B044 VA: 0x1C3B044 Slot: 38
	public override string get_LocalName() { }

	// RVA: 0x1C3B04C Offset: 0x1C3B04C VA: 0x1C3B04C Slot: 11
	public override XmlNodeType get_NodeType() { }

	// RVA: 0x1C3B054 Offset: 0x1C3B054 VA: 0x1C3B054 Slot: 33
	public override XmlNode CloneNode(bool deep) { }

	// RVA: 0x1C3B09C Offset: 0x1C3B09C VA: 0x1C3B09C Slot: 39
	public override bool get_IsReadOnly() { }

	// RVA: 0x1C3A294 Offset: 0x1C3A294 VA: 0x1C3A294
	public XmlNamedNodeMap get_Entities() { }

	// RVA: 0x1C3B0A4 Offset: 0x1C3B0A4 VA: 0x1C3B0A4
	public XmlNamedNodeMap get_Notations() { }

	// RVA: 0x1C3B114 Offset: 0x1C3B114 VA: 0x1C3B114
	public string get_PublicId() { }

	// RVA: 0x1C3B11C Offset: 0x1C3B11C VA: 0x1C3B11C
	public string get_SystemId() { }

	// RVA: 0x1C3B124 Offset: 0x1C3B124 VA: 0x1C3B124
	public string get_InternalSubset() { }

	// RVA: 0x1C3B12C Offset: 0x1C3B12C VA: 0x1C3B12C
	internal bool get_ParseWithNamespaces() { }

	// RVA: 0x1C3B134 Offset: 0x1C3B134 VA: 0x1C3B134 Slot: 45
	public override void WriteTo(XmlWriter w) { }

	// RVA: 0x1C3B160 Offset: 0x1C3B160 VA: 0x1C3B160 Slot: 46
	public override void WriteContentTo(XmlWriter w) { }

	// RVA: 0x1C3B164 Offset: 0x1C3B164 VA: 0x1C3B164
	internal SchemaInfo get_DtdSchemaInfo() { }

	// RVA: 0x1C3B16C Offset: 0x1C3B16C VA: 0x1C3B16C
	internal void set_DtdSchemaInfo(SchemaInfo value) { }
}

// Namespace: System.Xml
