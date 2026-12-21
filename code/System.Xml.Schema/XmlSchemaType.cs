// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 204353-204495

public class XmlSchemaType : XmlSchemaAnnotated // TypeDefIndex: 2377
{
	// Fields
	private string name; // 0x50
	private XmlSchemaDerivationMethod final; // 0x58
	private XmlSchemaDerivationMethod derivedBy; // 0x5C
	private XmlSchemaType baseSchemaType; // 0x60
	private XmlSchemaDatatype datatype; // 0x68
	private XmlSchemaDerivationMethod finalResolved; // 0x70
	private SchemaElementDecl elementDecl; // 0x78
	private XmlQualifiedName qname; // 0x80
	private XmlSchemaType redefined; // 0x88
	private XmlSchemaContentType contentType; // 0x90

	// Properties
	[XmlAttributeAttribute] // RVA: 0xDA247C Offset: 0xDA247C VA: 0xDA247C
	public string Name { get; set; }
	[XmlAttributeAttribute] // RVA: 0xDA24B4 Offset: 0xDA24B4 VA: 0xDA24B4
	[DefaultValueAttribute] // RVA: 0xDA24B4 Offset: 0xDA24B4 VA: 0xDA24B4
	public XmlSchemaDerivationMethod Final { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xDA2554 Offset: 0xDA2554 VA: 0xDA2554
	public XmlQualifiedName QualifiedName { get; }
	[XmlIgnoreAttribute] // RVA: 0xDA2564 Offset: 0xDA2564 VA: 0xDA2564
	public XmlSchemaDerivationMethod FinalResolved { get; }
	[XmlIgnoreAttribute] // RVA: 0xDA2574 Offset: 0xDA2574 VA: 0xDA2574
	public XmlSchemaType BaseXmlSchemaType { get; }
	[XmlIgnoreAttribute] // RVA: 0xDA2584 Offset: 0xDA2584 VA: 0xDA2584
	public XmlSchemaDerivationMethod DerivedBy { get; }
	[XmlIgnoreAttribute] // RVA: 0xDA2594 Offset: 0xDA2594 VA: 0xDA2594
	public XmlSchemaDatatype Datatype { get; }
	[XmlIgnoreAttribute] // RVA: 0xDA25A4 Offset: 0xDA25A4 VA: 0xDA25A4
	public virtual bool IsMixed { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xDA25B4 Offset: 0xDA25B4 VA: 0xDA25B4
	public XmlTypeCode TypeCode { get; }
	[XmlIgnoreAttribute] // RVA: 0xDA25C4 Offset: 0xDA25C4 VA: 0xDA25C4
	internal XmlValueConverter ValueConverter { get; }
	internal XmlSchemaContentType SchemaContentType { get; }
	internal SchemaElementDecl ElementDecl { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xDA25D4 Offset: 0xDA25D4 VA: 0xDA25D4
	internal XmlSchemaType Redefined { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xDA25E4 Offset: 0xDA25E4 VA: 0xDA25E4
	internal override string NameAttribute { get; set; }

	// Methods

	// RVA: 0x17BE074 Offset: 0x17BE074 VA: 0x17BE074
	public static XmlSchemaSimpleType GetBuiltInSimpleType(XmlQualifiedName qualifiedName) { }

	// RVA: 0x17BE14C Offset: 0x17BE14C VA: 0x17BE14C
	public static XmlSchemaSimpleType GetBuiltInSimpleType(XmlTypeCode typeCode) { }

	// RVA: 0x17BE1B4 Offset: 0x17BE1B4 VA: 0x17BE1B4
	public static XmlSchemaComplexType GetBuiltInComplexType(XmlQualifiedName qualifiedName) { }

	// RVA: 0x17BE46C Offset: 0x17BE46C VA: 0x17BE46C
	public string get_Name() { }

	// RVA: 0x17BE474 Offset: 0x17BE474 VA: 0x17BE474
	public void set_Name(string value) { }

	// RVA: 0x17BE47C Offset: 0x17BE47C VA: 0x17BE47C
	public XmlSchemaDerivationMethod get_Final() { }

	// RVA: 0x17BE484 Offset: 0x17BE484 VA: 0x17BE484
	public void set_Final(XmlSchemaDerivationMethod value) { }

	// RVA: 0x17BE448 Offset: 0x17BE448 VA: 0x17BE448
	public XmlQualifiedName get_QualifiedName() { }

	// RVA: 0x17BE48C Offset: 0x17BE48C VA: 0x17BE48C
	public XmlSchemaDerivationMethod get_FinalResolved() { }

	// RVA: 0x17BE494 Offset: 0x17BE494 VA: 0x17BE494
	public XmlSchemaType get_BaseXmlSchemaType() { }

	// RVA: 0x17BE49C Offset: 0x17BE49C VA: 0x17BE49C
	public XmlSchemaDerivationMethod get_DerivedBy() { }

	// RVA: 0x17BE4A4 Offset: 0x17BE4A4 VA: 0x17BE4A4
	public XmlSchemaDatatype get_Datatype() { }

	// RVA: 0x17BE4AC Offset: 0x17BE4AC VA: 0x17BE4AC Slot: 14
	public virtual bool get_IsMixed() { }

	// RVA: 0x17BE4B4 Offset: 0x17BE4B4 VA: 0x17BE4B4 Slot: 15
	public virtual void set_IsMixed(bool value) { }

	// RVA: 0x17BE4B8 Offset: 0x17BE4B8 VA: 0x17BE4B8
	public XmlTypeCode get_TypeCode() { }

	// RVA: 0x17BE594 Offset: 0x17BE594 VA: 0x17BE594
	internal XmlValueConverter get_ValueConverter() { }

	// RVA: 0x17BE61C Offset: 0x17BE61C VA: 0x17BE61C
	internal XmlSchemaContentType get_SchemaContentType() { }

	// RVA: 0x17BE624 Offset: 0x17BE624 VA: 0x17BE624
	internal void SetQualifiedName(XmlQualifiedName value) { }

	// RVA: 0x17BE64C Offset: 0x17BE64C VA: 0x17BE64C
	internal void SetFinalResolved(XmlSchemaDerivationMethod value) { }

	// RVA: 0x17BE654 Offset: 0x17BE654 VA: 0x17BE654
	internal void SetBaseSchemaType(XmlSchemaType value) { }

	// RVA: 0x17BE65C Offset: 0x17BE65C VA: 0x17BE65C
	internal void SetDerivedBy(XmlSchemaDerivationMethod value) { }

	// RVA: 0x17BE664 Offset: 0x17BE664 VA: 0x17BE664
	internal void SetDatatype(XmlSchemaDatatype value) { }

	// RVA: 0x17BE66C Offset: 0x17BE66C VA: 0x17BE66C
	internal SchemaElementDecl get_ElementDecl() { }

	// RVA: 0x17BE690 Offset: 0x17BE690 VA: 0x17BE690
	internal void set_ElementDecl(SchemaElementDecl value) { }

	// RVA: 0x17BE6B8 Offset: 0x17BE6B8 VA: 0x17BE6B8
	internal XmlSchemaType get_Redefined() { }

	// RVA: 0x17BE6C0 Offset: 0x17BE6C0 VA: 0x17BE6C0
	internal void set_Redefined(XmlSchemaType value) { }

	// RVA: 0x17BE6C8 Offset: 0x17BE6C8 VA: 0x17BE6C8
	internal void SetContentType(XmlSchemaContentType value) { }

	// RVA: 0x17BE6D0 Offset: 0x17BE6D0 VA: 0x17BE6D0
	public static bool IsDerivedFrom(XmlSchemaType derivedType, XmlSchemaType baseType, XmlSchemaDerivationMethod except) { }

	// RVA: 0x17BE8E0 Offset: 0x17BE8E0 VA: 0x17BE8E0
	internal static bool IsDerivedFromDatatype(XmlSchemaDatatype derivedDataType, XmlSchemaDatatype baseDataType, XmlSchemaDerivationMethod except) { }

	// RVA: 0x17BE9D0 Offset: 0x17BE9D0 VA: 0x17BE9D0 Slot: 11
	internal override string get_NameAttribute() { }

	// RVA: 0x17BE9D8 Offset: 0x17BE9D8 VA: 0x17BE9D8 Slot: 12
	internal override void set_NameAttribute(string value) { }

	// RVA: 0x17BD778 Offset: 0x17BD778 VA: 0x17BD778
	public void .ctor() { }
}

// Namespace: System.Xml.Schema
