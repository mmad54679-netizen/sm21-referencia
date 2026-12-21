// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 202260-202485

public class XmlSchemaElement : XmlSchemaParticle // TypeDefIndex: 2321
{
	// Fields
	private bool isAbstract; // 0x74
	private bool hasAbstractAttribute; // 0x75
	private bool isNillable; // 0x76
	private bool hasNillableAttribute; // 0x77
	private bool isLocalTypeDerivationChecked; // 0x78
	private XmlSchemaDerivationMethod block; // 0x7C
	private XmlSchemaDerivationMethod final; // 0x80
	private XmlSchemaForm form; // 0x84
	private string defaultValue; // 0x88
	private string fixedValue; // 0x90
	private string name; // 0x98
	private XmlQualifiedName refName; // 0xA0
	private XmlQualifiedName substitutionGroup; // 0xA8
	private XmlQualifiedName typeName; // 0xB0
	private XmlSchemaType type; // 0xB8
	private XmlQualifiedName qualifiedName; // 0xC0
	private XmlSchemaType elementType; // 0xC8
	private XmlSchemaDerivationMethod blockResolved; // 0xD0
	private XmlSchemaDerivationMethod finalResolved; // 0xD4
	private XmlSchemaObjectCollection constraints; // 0xD8
	private SchemaElementDecl elementDecl; // 0xE0

	// Properties
	[DefaultValueAttribute] // RVA: 0xDA05D8 Offset: 0xDA05D8 VA: 0xDA05D8
	[XmlAttributeAttribute] // RVA: 0xDA05D8 Offset: 0xDA05D8 VA: 0xDA05D8
	public bool IsAbstract { get; set; }
	[DefaultValueAttribute] // RVA: 0xDA0628 Offset: 0xDA0628 VA: 0xDA0628
	[XmlAttributeAttribute] // RVA: 0xDA0628 Offset: 0xDA0628 VA: 0xDA0628
	public XmlSchemaDerivationMethod Block { get; set; }
	[XmlAttributeAttribute] // RVA: 0xDA06C8 Offset: 0xDA06C8 VA: 0xDA06C8
	[DefaultValueAttribute] // RVA: 0xDA06C8 Offset: 0xDA06C8 VA: 0xDA06C8
	public string DefaultValue { get; set; }
	[DefaultValueAttribute] // RVA: 0xDA0718 Offset: 0xDA0718 VA: 0xDA0718
	[XmlAttributeAttribute] // RVA: 0xDA0718 Offset: 0xDA0718 VA: 0xDA0718
	public XmlSchemaDerivationMethod Final { get; set; }
	[XmlAttributeAttribute] // RVA: 0xDA07B8 Offset: 0xDA07B8 VA: 0xDA07B8
	[DefaultValueAttribute] // RVA: 0xDA07B8 Offset: 0xDA07B8 VA: 0xDA07B8
	public string FixedValue { get; set; }
	[XmlAttributeAttribute] // RVA: 0xDA0808 Offset: 0xDA0808 VA: 0xDA0808
	[DefaultValueAttribute] // RVA: 0xDA0808 Offset: 0xDA0808 VA: 0xDA0808
	public XmlSchemaForm Form { get; set; }
	[XmlAttributeAttribute] // RVA: 0xDA08A4 Offset: 0xDA08A4 VA: 0xDA08A4
	[DefaultValueAttribute] // RVA: 0xDA08A4 Offset: 0xDA08A4 VA: 0xDA08A4
	public string Name { get; set; }
	[DefaultValueAttribute] // RVA: 0xDA0904 Offset: 0xDA0904 VA: 0xDA0904
	[XmlAttributeAttribute] // RVA: 0xDA0904 Offset: 0xDA0904 VA: 0xDA0904
	public bool IsNillable { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xDA0954 Offset: 0xDA0954 VA: 0xDA0954
	internal bool HasNillableAttribute { get; }
	[XmlIgnoreAttribute] // RVA: 0xDA0964 Offset: 0xDA0964 VA: 0xDA0964
	internal bool HasAbstractAttribute { get; }
	[XmlAttributeAttribute] // RVA: 0xDA0974 Offset: 0xDA0974 VA: 0xDA0974
	public XmlQualifiedName RefName { get; set; }
	[XmlAttributeAttribute] // RVA: 0xDA09AC Offset: 0xDA09AC VA: 0xDA09AC
	public XmlQualifiedName SubstitutionGroup { get; set; }
	[XmlAttributeAttribute] // RVA: 0xDA09E4 Offset: 0xDA09E4 VA: 0xDA09E4
	public XmlQualifiedName SchemaTypeName { get; set; }
	[XmlElementAttribute] // RVA: 0xDA0A1C Offset: 0xDA0A1C VA: 0xDA0A1C
	[XmlElementAttribute] // RVA: 0xDA0A1C Offset: 0xDA0A1C VA: 0xDA0A1C
	public XmlSchemaType SchemaType { get; set; }
	[XmlElementAttribute] // RVA: 0xDA0AE0 Offset: 0xDA0AE0 VA: 0xDA0AE0
	[XmlElementAttribute] // RVA: 0xDA0AE0 Offset: 0xDA0AE0 VA: 0xDA0AE0
	[XmlElementAttribute] // RVA: 0xDA0AE0 Offset: 0xDA0AE0 VA: 0xDA0AE0
	public XmlSchemaObjectCollection Constraints { get; }
	[XmlIgnoreAttribute] // RVA: 0xDA0BE4 Offset: 0xDA0BE4 VA: 0xDA0BE4
	public XmlQualifiedName QualifiedName { get; }
	[XmlIgnoreAttribute] // RVA: 0xDA0BF4 Offset: 0xDA0BF4 VA: 0xDA0BF4
	public XmlSchemaType ElementSchemaType { get; }
	[XmlIgnoreAttribute] // RVA: 0xDA0C04 Offset: 0xDA0C04 VA: 0xDA0C04
	public XmlSchemaDerivationMethod BlockResolved { get; }
	[XmlIgnoreAttribute] // RVA: 0xDA0C14 Offset: 0xDA0C14 VA: 0xDA0C14
	public XmlSchemaDerivationMethod FinalResolved { get; }
	internal bool HasConstraints { get; }
	internal bool IsLocalTypeDerivationChecked { get; set; }
	internal SchemaElementDecl ElementDecl { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xDA0C24 Offset: 0xDA0C24 VA: 0xDA0C24
	internal override string NameAttribute { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xDA0C34 Offset: 0xDA0C34 VA: 0xDA0C34
	internal override string NameString { get; }

	// Methods

	// RVA: 0x1A78FF4 Offset: 0x1A78FF4 VA: 0x1A78FF4
	public bool get_IsAbstract() { }

	// RVA: 0x1A78FFC Offset: 0x1A78FFC VA: 0x1A78FFC
	public void set_IsAbstract(bool value) { }

	// RVA: 0x1A79010 Offset: 0x1A79010 VA: 0x1A79010
	public XmlSchemaDerivationMethod get_Block() { }

	// RVA: 0x1A79018 Offset: 0x1A79018 VA: 0x1A79018
	public void set_Block(XmlSchemaDerivationMethod value) { }

	// RVA: 0x1A79020 Offset: 0x1A79020 VA: 0x1A79020
	public string get_DefaultValue() { }

	// RVA: 0x1A79028 Offset: 0x1A79028 VA: 0x1A79028
	public void set_DefaultValue(string value) { }

	// RVA: 0x1A79030 Offset: 0x1A79030 VA: 0x1A79030
	public XmlSchemaDerivationMethod get_Final() { }

	// RVA: 0x1A79038 Offset: 0x1A79038 VA: 0x1A79038
	public void set_Final(XmlSchemaDerivationMethod value) { }

	// RVA: 0x1A79040 Offset: 0x1A79040 VA: 0x1A79040
	public string get_FixedValue() { }

	// RVA: 0x1A79048 Offset: 0x1A79048 VA: 0x1A79048
	public void set_FixedValue(string value) { }

	// RVA: 0x1A79050 Offset: 0x1A79050 VA: 0x1A79050
	public XmlSchemaForm get_Form() { }

	// RVA: 0x1A79058 Offset: 0x1A79058 VA: 0x1A79058
	public void set_Form(XmlSchemaForm value) { }

	// RVA: 0x1A79060 Offset: 0x1A79060 VA: 0x1A79060
	public string get_Name() { }

	// RVA: 0x1A79068 Offset: 0x1A79068 VA: 0x1A79068
	public void set_Name(string value) { }

	// RVA: 0x1A79070 Offset: 0x1A79070 VA: 0x1A79070
	public bool get_IsNillable() { }

	// RVA: 0x1A79078 Offset: 0x1A79078 VA: 0x1A79078
	public void set_IsNillable(bool value) { }

	// RVA: 0x1A7908C Offset: 0x1A7908C VA: 0x1A7908C
	internal bool get_HasNillableAttribute() { }

	// RVA: 0x1A79094 Offset: 0x1A79094 VA: 0x1A79094
	internal bool get_HasAbstractAttribute() { }

	// RVA: 0x1A7909C Offset: 0x1A7909C VA: 0x1A7909C
	public XmlQualifiedName get_RefName() { }

	// RVA: 0x1A790A4 Offset: 0x1A790A4 VA: 0x1A790A4
	public void set_RefName(XmlQualifiedName value) { }

	// RVA: 0x1A79154 Offset: 0x1A79154 VA: 0x1A79154
	public XmlQualifiedName get_SubstitutionGroup() { }

	// RVA: 0x1A7915C Offset: 0x1A7915C VA: 0x1A7915C
	public void set_SubstitutionGroup(XmlQualifiedName value) { }

	// RVA: 0x1A7920C Offset: 0x1A7920C VA: 0x1A7920C
	public XmlQualifiedName get_SchemaTypeName() { }

	// RVA: 0x1A79214 Offset: 0x1A79214 VA: 0x1A79214
	public void set_SchemaTypeName(XmlQualifiedName value) { }

	// RVA: 0x1A792C4 Offset: 0x1A792C4 VA: 0x1A792C4
	public XmlSchemaType get_SchemaType() { }

	// RVA: 0x1A792CC Offset: 0x1A792CC VA: 0x1A792CC
	public void set_SchemaType(XmlSchemaType value) { }

	// RVA: 0x1A792D4 Offset: 0x1A792D4 VA: 0x1A792D4
	public XmlSchemaObjectCollection get_Constraints() { }

	// RVA: 0x1A79340 Offset: 0x1A79340 VA: 0x1A79340
	public XmlQualifiedName get_QualifiedName() { }

	// RVA: 0x1A79348 Offset: 0x1A79348 VA: 0x1A79348
	public XmlSchemaType get_ElementSchemaType() { }

	// RVA: 0x1A79350 Offset: 0x1A79350 VA: 0x1A79350
	public XmlSchemaDerivationMethod get_BlockResolved() { }

	// RVA: 0x1A79358 Offset: 0x1A79358 VA: 0x1A79358
	public XmlSchemaDerivationMethod get_FinalResolved() { }

	// RVA: 0x1A79360 Offset: 0x1A79360 VA: 0x1A79360
	internal void SetQualifiedName(XmlQualifiedName value) { }

	// RVA: 0x1A79368 Offset: 0x1A79368 VA: 0x1A79368
	internal void SetElementType(XmlSchemaType value) { }

	// RVA: 0x1A79370 Offset: 0x1A79370 VA: 0x1A79370
	internal void SetBlockResolved(XmlSchemaDerivationMethod value) { }

	// RVA: 0x1A79378 Offset: 0x1A79378 VA: 0x1A79378
	internal void SetFinalResolved(XmlSchemaDerivationMethod value) { }

	// RVA: 0x1A79380 Offset: 0x1A79380 VA: 0x1A79380
	internal bool get_HasConstraints() { }

	// RVA: 0x1A793A8 Offset: 0x1A793A8 VA: 0x1A793A8
	internal bool get_IsLocalTypeDerivationChecked() { }

	// RVA: 0x1A793B0 Offset: 0x1A793B0 VA: 0x1A793B0
	internal void set_IsLocalTypeDerivationChecked(bool value) { }

	// RVA: 0x1A793BC Offset: 0x1A793BC VA: 0x1A793BC
	internal SchemaElementDecl get_ElementDecl() { }

	// RVA: 0x1A793C4 Offset: 0x1A793C4 VA: 0x1A793C4
	internal void set_ElementDecl(SchemaElementDecl value) { }

	// RVA: 0x1A793CC Offset: 0x1A793CC VA: 0x1A793CC Slot: 11
	internal override string get_NameAttribute() { }

	// RVA: 0x1A793D4 Offset: 0x1A793D4 VA: 0x1A793D4 Slot: 12
	internal override void set_NameAttribute(string value) { }

	// RVA: 0x1A793DC Offset: 0x1A793DC VA: 0x1A793DC Slot: 15
	internal override string get_NameString() { }

	// RVA: 0x1A793FC Offset: 0x1A793FC VA: 0x1A793FC Slot: 13
	internal override XmlSchemaObject Clone() { }

	// RVA: 0x1A77EA0 Offset: 0x1A77EA0 VA: 0x1A77EA0
	internal XmlSchemaObject Clone(XmlSchema parentSchema) { }

	// RVA: 0x1A79404 Offset: 0x1A79404 VA: 0x1A79404
	public void .ctor() { }
}

// Namespace: System.Xml.Schema
[Serializable]
