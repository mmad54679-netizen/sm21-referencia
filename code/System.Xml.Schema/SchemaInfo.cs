// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 199175-199310

internal class SchemaInfo : IDtdInfo // TypeDefIndex: 2269
{
	// Fields
	private Dictionary<XmlQualifiedName, SchemaElementDecl> elementDecls; // 0x10
	private Dictionary<XmlQualifiedName, SchemaElementDecl> undeclaredElementDecls; // 0x18
	private Dictionary<XmlQualifiedName, SchemaEntity> generalEntities; // 0x20
	private Dictionary<XmlQualifiedName, SchemaEntity> parameterEntities; // 0x28
	private XmlQualifiedName docTypeName; // 0x30
	private string internalDtdSubset; // 0x38
	private bool hasNonCDataAttributes; // 0x40
	private bool hasDefaultAttributes; // 0x41
	private Dictionary<string, bool> targetNamespaces; // 0x48
	private Dictionary<XmlQualifiedName, SchemaAttDef> attributeDecls; // 0x50
	private int errorCount; // 0x58
	private SchemaType schemaType; // 0x5C
	private Dictionary<XmlQualifiedName, SchemaElementDecl> elementDeclsByType; // 0x60
	private Dictionary<string, SchemaNotation> notations; // 0x68

	// Properties
	public XmlQualifiedName DocTypeName { get; set; }
	internal string InternalDtdSubset { set; }
	internal Dictionary<XmlQualifiedName, SchemaElementDecl> ElementDecls { get; }
	internal Dictionary<XmlQualifiedName, SchemaElementDecl> UndeclaredElementDecls { get; }
	internal Dictionary<XmlQualifiedName, SchemaEntity> GeneralEntities { get; }
	internal Dictionary<XmlQualifiedName, SchemaEntity> ParameterEntities { get; }
	internal SchemaType SchemaType { get; set; }
	internal Dictionary<string, bool> TargetNamespaces { get; }
	internal Dictionary<XmlQualifiedName, SchemaElementDecl> ElementDeclsByType { get; }
	internal Dictionary<XmlQualifiedName, SchemaAttDef> AttributeDecls { get; }
	internal Dictionary<string, SchemaNotation> Notations { get; }
	internal int ErrorCount { get; set; }
	private bool System.Xml.IDtdInfo.HasDefaultAttributes { get; }
	private bool System.Xml.IDtdInfo.HasNonCDataAttributes { get; }
	private XmlQualifiedName System.Xml.IDtdInfo.Name { get; }
	private string System.Xml.IDtdInfo.InternalDtdSubset { get; }

	// Methods

	// RVA: 0x190BB68 Offset: 0x190BB68 VA: 0x190BB68
	internal void .ctor() { }

	// RVA: 0x190BCB0 Offset: 0x190BCB0 VA: 0x190BCB0
	public XmlQualifiedName get_DocTypeName() { }

	// RVA: 0x190BCB8 Offset: 0x190BCB8 VA: 0x190BCB8
	public void set_DocTypeName(XmlQualifiedName value) { }

	// RVA: 0x190BCC0 Offset: 0x190BCC0 VA: 0x190BCC0
	internal void set_InternalDtdSubset(string value) { }

	// RVA: 0x190BCC8 Offset: 0x190BCC8 VA: 0x190BCC8
	internal Dictionary<XmlQualifiedName, SchemaElementDecl> get_ElementDecls() { }

	// RVA: 0x190BCD0 Offset: 0x190BCD0 VA: 0x190BCD0
	internal Dictionary<XmlQualifiedName, SchemaElementDecl> get_UndeclaredElementDecls() { }

	// RVA: 0x190BCD8 Offset: 0x190BCD8 VA: 0x190BCD8
	internal Dictionary<XmlQualifiedName, SchemaEntity> get_GeneralEntities() { }

	// RVA: 0x190BD4C Offset: 0x190BD4C VA: 0x190BD4C
	internal Dictionary<XmlQualifiedName, SchemaEntity> get_ParameterEntities() { }

	// RVA: 0x190BDC0 Offset: 0x190BDC0 VA: 0x190BDC0
	internal SchemaType get_SchemaType() { }

	// RVA: 0x190BDC8 Offset: 0x190BDC8 VA: 0x190BDC8
	internal void set_SchemaType(SchemaType value) { }

	// RVA: 0x190BDD0 Offset: 0x190BDD0 VA: 0x190BDD0
	internal Dictionary<string, bool> get_TargetNamespaces() { }

	// RVA: 0x190BDD8 Offset: 0x190BDD8 VA: 0x190BDD8
	internal Dictionary<XmlQualifiedName, SchemaElementDecl> get_ElementDeclsByType() { }

	// RVA: 0x190BDE0 Offset: 0x190BDE0 VA: 0x190BDE0
	internal Dictionary<XmlQualifiedName, SchemaAttDef> get_AttributeDecls() { }

	// RVA: 0x190BDE8 Offset: 0x190BDE8 VA: 0x190BDE8
	internal Dictionary<string, SchemaNotation> get_Notations() { }

	// RVA: 0x190BE5C Offset: 0x190BE5C VA: 0x190BE5C
	internal int get_ErrorCount() { }

	// RVA: 0x190BE64 Offset: 0x190BE64 VA: 0x190BE64
	internal void set_ErrorCount(int value) { }

	// RVA: 0x190BE6C Offset: 0x190BE6C VA: 0x190BE6C
	internal SchemaElementDecl GetElementDecl(XmlQualifiedName qname) { }

	// RVA: 0x190BEEC Offset: 0x190BEEC VA: 0x190BEEC
	internal SchemaElementDecl GetTypeDecl(XmlQualifiedName qname) { }

	// RVA: 0x190BF6C Offset: 0x190BF6C VA: 0x190BF6C
	internal XmlSchemaElement GetElement(XmlQualifiedName qname) { }

	// RVA: 0x190BF88 Offset: 0x190BF88 VA: 0x190BF88
	internal bool HasSchema(string ns) { }

	// RVA: 0x190BFF0 Offset: 0x190BFF0 VA: 0x190BFF0
	internal bool Contains(string ns) { }

	// RVA: 0x190C058 Offset: 0x190C058 VA: 0x190C058
	internal SchemaAttDef GetAttributeXdr(SchemaElementDecl ed, XmlQualifiedName qname) { }

	// RVA: 0x190C1A0 Offset: 0x190C1A0 VA: 0x190C1A0
	internal SchemaAttDef GetAttributeXsd(SchemaElementDecl ed, XmlQualifiedName qname, XmlSchemaObject partialValidationType, out AttributeMatchState attributeMatchState) { }

	// RVA: 0x190C3B8 Offset: 0x190C3B8 VA: 0x190C3B8
	internal SchemaAttDef GetAttributeXsd(SchemaElementDecl ed, XmlQualifiedName qname, ref bool skip) { }

	// RVA: 0x190C4F4 Offset: 0x190C4F4 VA: 0x190C4F4
	internal void Add(SchemaInfo sinfo, ValidationEventHandler eventhandler) { }

	// RVA: 0x190D064 Offset: 0x190D064 VA: 0x190D064
	internal void Finish() { }

	// RVA: 0x190D1EC Offset: 0x190D1EC VA: 0x190D1EC Slot: 6
	private bool System.Xml.IDtdInfo.get_HasDefaultAttributes() { }

	// RVA: 0x190D1F4 Offset: 0x190D1F4 VA: 0x190D1F4 Slot: 7
	private bool System.Xml.IDtdInfo.get_HasNonCDataAttributes() { }

	// RVA: 0x190D1FC Offset: 0x190D1FC VA: 0x190D1FC Slot: 8
	private IDtdAttributeListInfo System.Xml.IDtdInfo.LookupAttributeList(string prefix, string localName) { }

	// RVA: 0x190D2C0 Offset: 0x190D2C0 VA: 0x190D2C0 Slot: 9
	private IDtdEntityInfo System.Xml.IDtdInfo.LookupEntity(string name) { }

	// RVA: 0x190D370 Offset: 0x190D370 VA: 0x190D370 Slot: 4
	private XmlQualifiedName System.Xml.IDtdInfo.get_Name() { }

	// RVA: 0x190D378 Offset: 0x190D378 VA: 0x190D378 Slot: 5
	private string System.Xml.IDtdInfo.get_InternalDtdSubset() { }
}

// Namespace: System.Xml.Schema
