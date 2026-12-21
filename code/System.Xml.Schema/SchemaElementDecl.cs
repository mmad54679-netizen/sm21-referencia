// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 198848-198999

internal sealed class SchemaElementDecl : SchemaDeclBase, IDtdAttributeListInfo // TypeDefIndex: 2266
{
	// Fields
	private Dictionary<XmlQualifiedName, SchemaAttDef> attdefs; // 0x60
	private List<IDtdDefaultAttributeInfo> defaultAttdefs; // 0x68
	private bool isIdDeclared; // 0x70
	private bool hasNonCDataAttribute; // 0x71
	private bool isAbstract; // 0x72
	private bool isNillable; // 0x73
	private bool hasRequiredAttribute; // 0x74
	private bool isNotationDeclared; // 0x75
	private Dictionary<XmlQualifiedName, XmlQualifiedName> prohibitedAttributes; // 0x78
	private ContentValidator contentValidator; // 0x80
	private XmlSchemaAnyAttribute anyAttribute; // 0x88
	private XmlSchemaDerivationMethod block; // 0x90
	private CompiledIdentityConstraint[] constraints; // 0x98
	private XmlSchemaElement schemaElement; // 0xA0
	internal static readonly SchemaElementDecl Empty; // 0x0

	// Properties
	private bool System.Xml.IDtdAttributeListInfo.HasNonCDataAttributes { get; }
	internal bool IsIdDeclared { get; set; }
	internal bool HasNonCDataAttribute { get; set; }
	internal bool IsAbstract { get; set; }
	internal bool IsNillable { get; set; }
	internal XmlSchemaDerivationMethod Block { get; set; }
	internal bool IsNotationDeclared { get; set; }
	internal bool HasDefaultAttribute { get; }
	internal bool HasRequiredAttribute { get; }
	internal ContentValidator ContentValidator { get; set; }
	internal XmlSchemaAnyAttribute AnyAttribute { get; set; }
	internal CompiledIdentityConstraint[] Constraints { get; set; }
	internal XmlSchemaElement SchemaElement { get; set; }
	internal IList<IDtdDefaultAttributeInfo> DefaultAttDefs { get; }
	internal Dictionary<XmlQualifiedName, SchemaAttDef> AttDefs { get; }
	internal Dictionary<XmlQualifiedName, XmlQualifiedName> ProhibitedAttributes { get; }

	// Methods

	// RVA: 0x190AE3C Offset: 0x190AE3C VA: 0x190AE3C
	internal void .ctor() { }

	// RVA: 0x190AED0 Offset: 0x190AED0 VA: 0x190AED0
	internal void .ctor(XmlSchemaDatatype dtype) { }

	// RVA: 0x190AFA8 Offset: 0x190AFA8 VA: 0x190AFA8
	internal void .ctor(XmlQualifiedName name, string prefix) { }

	// RVA: 0x190B054 Offset: 0x190B054 VA: 0x190B054
	internal static SchemaElementDecl CreateAnyTypeElementDecl() { }

	// RVA: 0x190B130 Offset: 0x190B130 VA: 0x190B130 Slot: 4
	private bool System.Xml.IDtdAttributeListInfo.get_HasNonCDataAttributes() { }

	// RVA: 0x190B138 Offset: 0x190B138 VA: 0x190B138 Slot: 5
	private IDtdAttributeInfo System.Xml.IDtdAttributeListInfo.LookupAttribute(string prefix, string localName) { }

	// RVA: 0x190B1E8 Offset: 0x190B1E8 VA: 0x190B1E8 Slot: 6
	private IEnumerable<IDtdDefaultAttributeInfo> System.Xml.IDtdAttributeListInfo.LookupDefaultAttributes() { }

	// RVA: 0x190B1F0 Offset: 0x190B1F0 VA: 0x190B1F0
	internal bool get_IsIdDeclared() { }

	// RVA: 0x190B1F8 Offset: 0x190B1F8 VA: 0x190B1F8
	internal void set_IsIdDeclared(bool value) { }

	// RVA: 0x190B204 Offset: 0x190B204 VA: 0x190B204
	internal bool get_HasNonCDataAttribute() { }

	// RVA: 0x190B20C Offset: 0x190B20C VA: 0x190B20C
	internal void set_HasNonCDataAttribute(bool value) { }

	// RVA: 0x190B218 Offset: 0x190B218 VA: 0x190B218
	internal SchemaElementDecl Clone() { }

	// RVA: 0x190B284 Offset: 0x190B284 VA: 0x190B284
	internal bool get_IsAbstract() { }

	// RVA: 0x190B28C Offset: 0x190B28C VA: 0x190B28C
	internal void set_IsAbstract(bool value) { }

	// RVA: 0x190B298 Offset: 0x190B298 VA: 0x190B298
	internal bool get_IsNillable() { }

	// RVA: 0x190B2A0 Offset: 0x190B2A0 VA: 0x190B2A0
	internal void set_IsNillable(bool value) { }

	// RVA: 0x190B2AC Offset: 0x190B2AC VA: 0x190B2AC
	internal XmlSchemaDerivationMethod get_Block() { }

	// RVA: 0x190B2B4 Offset: 0x190B2B4 VA: 0x190B2B4
	internal void set_Block(XmlSchemaDerivationMethod value) { }

	// RVA: 0x190B2BC Offset: 0x190B2BC VA: 0x190B2BC
	internal bool get_IsNotationDeclared() { }

	// RVA: 0x190B2C4 Offset: 0x190B2C4 VA: 0x190B2C4
	internal void set_IsNotationDeclared(bool value) { }

	// RVA: 0x190B2D0 Offset: 0x190B2D0 VA: 0x190B2D0
	internal bool get_HasDefaultAttribute() { }

	// RVA: 0x190B2E0 Offset: 0x190B2E0 VA: 0x190B2E0
	internal bool get_HasRequiredAttribute() { }

	// RVA: 0x190B2E8 Offset: 0x190B2E8 VA: 0x190B2E8
	internal ContentValidator get_ContentValidator() { }

	// RVA: 0x190B2F0 Offset: 0x190B2F0 VA: 0x190B2F0
	internal void set_ContentValidator(ContentValidator value) { }

	// RVA: 0x190B2F8 Offset: 0x190B2F8 VA: 0x190B2F8
	internal XmlSchemaAnyAttribute get_AnyAttribute() { }

	// RVA: 0x190B300 Offset: 0x190B300 VA: 0x190B300
	internal void set_AnyAttribute(XmlSchemaAnyAttribute value) { }

	// RVA: 0x190B308 Offset: 0x190B308 VA: 0x190B308
	internal CompiledIdentityConstraint[] get_Constraints() { }

	// RVA: 0x190B310 Offset: 0x190B310 VA: 0x190B310
	internal void set_Constraints(CompiledIdentityConstraint[] value) { }

	// RVA: 0x190B318 Offset: 0x190B318 VA: 0x190B318
	internal XmlSchemaElement get_SchemaElement() { }

	// RVA: 0x190B320 Offset: 0x190B320 VA: 0x190B320
	internal void set_SchemaElement(XmlSchemaElement value) { }

	// RVA: 0x190B328 Offset: 0x190B328 VA: 0x190B328
	internal void AddAttDef(SchemaAttDef attdef) { }

	// RVA: 0x190B420 Offset: 0x190B420 VA: 0x190B420
	internal SchemaAttDef GetAttDef(XmlQualifiedName qname) { }

	// RVA: 0x190B4A0 Offset: 0x190B4A0 VA: 0x190B4A0
	internal IList<IDtdDefaultAttributeInfo> get_DefaultAttDefs() { }

	// RVA: 0x190B4A8 Offset: 0x190B4A8 VA: 0x190B4A8
	internal Dictionary<XmlQualifiedName, SchemaAttDef> get_AttDefs() { }

	// RVA: 0x190B4B0 Offset: 0x190B4B0 VA: 0x190B4B0
	internal Dictionary<XmlQualifiedName, XmlQualifiedName> get_ProhibitedAttributes() { }

	// RVA: 0x190B4B8 Offset: 0x190B4B8 VA: 0x190B4B8
	internal void CheckAttributes(Hashtable presence, bool standalone) { }

	// RVA: 0x190B6E4 Offset: 0x190B6E4 VA: 0x190B6E4
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
