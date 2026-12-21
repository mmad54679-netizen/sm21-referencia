// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 201265-201395

public class XmlSchemaAttribute : XmlSchemaAnnotated // TypeDefIndex: 2302
{
	// Fields
	private string defaultValue; // 0x50
	private string fixedValue; // 0x58
	private string name; // 0x60
	private XmlSchemaForm form; // 0x68
	private XmlSchemaUse use; // 0x6C
	private XmlQualifiedName refName; // 0x70
	private XmlQualifiedName typeName; // 0x78
	private XmlQualifiedName qualifiedName; // 0x80
	private XmlSchemaSimpleType type; // 0x88
	private XmlSchemaSimpleType attributeType; // 0x90
	private SchemaAttDef attDef; // 0x98

	// Properties
	[XmlAttributeAttribute] // RVA: 0xD9F3F4 Offset: 0xD9F3F4 VA: 0xD9F3F4
	[DefaultValueAttribute] // RVA: 0xD9F3F4 Offset: 0xD9F3F4 VA: 0xD9F3F4
	public string DefaultValue { get; set; }
	[XmlAttributeAttribute] // RVA: 0xD9F444 Offset: 0xD9F444 VA: 0xD9F444
	[DefaultValueAttribute] // RVA: 0xD9F444 Offset: 0xD9F444 VA: 0xD9F444
	public string FixedValue { get; set; }
	[XmlAttributeAttribute] // RVA: 0xD9F494 Offset: 0xD9F494 VA: 0xD9F494
	[DefaultValueAttribute] // RVA: 0xD9F494 Offset: 0xD9F494 VA: 0xD9F494
	public XmlSchemaForm Form { get; set; }
	[XmlAttributeAttribute] // RVA: 0xD9F530 Offset: 0xD9F530 VA: 0xD9F530
	public string Name { get; set; }
	[XmlAttributeAttribute] // RVA: 0xD9F568 Offset: 0xD9F568 VA: 0xD9F568
	public XmlQualifiedName RefName { get; set; }
	[XmlAttributeAttribute] // RVA: 0xD9F5A0 Offset: 0xD9F5A0 VA: 0xD9F5A0
	public XmlQualifiedName SchemaTypeName { get; set; }
	[XmlElementAttribute] // RVA: 0xD9F5D8 Offset: 0xD9F5D8 VA: 0xD9F5D8
	public XmlSchemaSimpleType SchemaType { get; set; }
	[DefaultValueAttribute] // RVA: 0xD9F610 Offset: 0xD9F610 VA: 0xD9F610
	[XmlAttributeAttribute] // RVA: 0xD9F610 Offset: 0xD9F610 VA: 0xD9F610
	public XmlSchemaUse Use { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xD9F6AC Offset: 0xD9F6AC VA: 0xD9F6AC
	public XmlQualifiedName QualifiedName { get; }
	[XmlIgnoreAttribute] // RVA: 0xD9F6BC Offset: 0xD9F6BC VA: 0xD9F6BC
	public XmlSchemaSimpleType AttributeSchemaType { get; }
	[XmlIgnoreAttribute] // RVA: 0xD9F6CC Offset: 0xD9F6CC VA: 0xD9F6CC
	internal XmlSchemaDatatype Datatype { get; }
	internal SchemaAttDef AttDef { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xD9F6DC Offset: 0xD9F6DC VA: 0xD9F6DC
	internal override string NameAttribute { get; set; }

	// Methods

	// RVA: 0x1A7449C Offset: 0x1A7449C VA: 0x1A7449C
	public string get_DefaultValue() { }

	// RVA: 0x1A744A4 Offset: 0x1A744A4 VA: 0x1A744A4
	public void set_DefaultValue(string value) { }

	// RVA: 0x1A744AC Offset: 0x1A744AC VA: 0x1A744AC
	public string get_FixedValue() { }

	// RVA: 0x1A744B4 Offset: 0x1A744B4 VA: 0x1A744B4
	public void set_FixedValue(string value) { }

	// RVA: 0x1A744BC Offset: 0x1A744BC VA: 0x1A744BC
	public XmlSchemaForm get_Form() { }

	// RVA: 0x1A744C4 Offset: 0x1A744C4 VA: 0x1A744C4
	public void set_Form(XmlSchemaForm value) { }

	// RVA: 0x1A744CC Offset: 0x1A744CC VA: 0x1A744CC
	public string get_Name() { }

	// RVA: 0x1A744D4 Offset: 0x1A744D4 VA: 0x1A744D4
	public void set_Name(string value) { }

	// RVA: 0x1A744DC Offset: 0x1A744DC VA: 0x1A744DC
	public XmlQualifiedName get_RefName() { }

	// RVA: 0x1A744E4 Offset: 0x1A744E4 VA: 0x1A744E4
	public void set_RefName(XmlQualifiedName value) { }

	// RVA: 0x1A74594 Offset: 0x1A74594 VA: 0x1A74594
	public XmlQualifiedName get_SchemaTypeName() { }

	// RVA: 0x1A7459C Offset: 0x1A7459C VA: 0x1A7459C
	public void set_SchemaTypeName(XmlQualifiedName value) { }

	// RVA: 0x1A7464C Offset: 0x1A7464C VA: 0x1A7464C
	public XmlSchemaSimpleType get_SchemaType() { }

	// RVA: 0x1A74654 Offset: 0x1A74654 VA: 0x1A74654
	public void set_SchemaType(XmlSchemaSimpleType value) { }

	// RVA: 0x1A7465C Offset: 0x1A7465C VA: 0x1A7465C
	public XmlSchemaUse get_Use() { }

	// RVA: 0x1A74664 Offset: 0x1A74664 VA: 0x1A74664
	public void set_Use(XmlSchemaUse value) { }

	// RVA: 0x1A7466C Offset: 0x1A7466C VA: 0x1A7466C
	public XmlQualifiedName get_QualifiedName() { }

	// RVA: 0x1A74674 Offset: 0x1A74674 VA: 0x1A74674
	public XmlSchemaSimpleType get_AttributeSchemaType() { }

	// RVA: 0x1A7467C Offset: 0x1A7467C VA: 0x1A7467C
	internal XmlSchemaDatatype get_Datatype() { }

	// RVA: 0x1A74694 Offset: 0x1A74694 VA: 0x1A74694
	internal void SetQualifiedName(XmlQualifiedName value) { }

	// RVA: 0x1A7469C Offset: 0x1A7469C VA: 0x1A7469C
	internal void SetAttributeType(XmlSchemaSimpleType value) { }

	// RVA: 0x1A746A4 Offset: 0x1A746A4 VA: 0x1A746A4
	internal SchemaAttDef get_AttDef() { }

	// RVA: 0x1A746AC Offset: 0x1A746AC VA: 0x1A746AC
	internal void set_AttDef(SchemaAttDef value) { }

	// RVA: 0x1A746B4 Offset: 0x1A746B4 VA: 0x1A746B4 Slot: 11
	internal override string get_NameAttribute() { }

	// RVA: 0x1A746BC Offset: 0x1A746BC VA: 0x1A746BC Slot: 12
	internal override void set_NameAttribute(string value) { }

	// RVA: 0x1A746C4 Offset: 0x1A746C4 VA: 0x1A746C4 Slot: 13
	internal override XmlSchemaObject Clone() { }

	// RVA: 0x1A7479C Offset: 0x1A7479C VA: 0x1A7479C
	public void .ctor() { }
}

// Namespace: System.Xml.Schema
