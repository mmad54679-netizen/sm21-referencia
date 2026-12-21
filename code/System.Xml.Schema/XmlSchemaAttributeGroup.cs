// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 201396-201491

public class XmlSchemaAttributeGroup : XmlSchemaAnnotated // TypeDefIndex: 2303
{
	// Fields
	private string name; // 0x50
	private XmlSchemaObjectCollection attributes; // 0x58
	private XmlSchemaAnyAttribute anyAttribute; // 0x60
	private XmlQualifiedName qname; // 0x68
	private XmlSchemaAttributeGroup redefined; // 0x70
	private XmlSchemaObjectTable attributeUses; // 0x78
	private XmlSchemaAnyAttribute attributeWildcard; // 0x80
	private int selfReferenceCount; // 0x88

	// Properties
	[XmlAttributeAttribute] // RVA: 0xD9F6EC Offset: 0xD9F6EC VA: 0xD9F6EC
	public string Name { get; set; }
	[XmlElementAttribute] // RVA: 0xD9F724 Offset: 0xD9F724 VA: 0xD9F724
	[XmlElementAttribute] // RVA: 0xD9F724 Offset: 0xD9F724 VA: 0xD9F724
	public XmlSchemaObjectCollection Attributes { get; }
	[XmlElementAttribute] // RVA: 0xD9F7E8 Offset: 0xD9F7E8 VA: 0xD9F7E8
	public XmlSchemaAnyAttribute AnyAttribute { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xD9F820 Offset: 0xD9F820 VA: 0xD9F820
	public XmlQualifiedName QualifiedName { get; }
	[XmlIgnoreAttribute] // RVA: 0xD9F830 Offset: 0xD9F830 VA: 0xD9F830
	internal XmlSchemaObjectTable AttributeUses { get; }
	[XmlIgnoreAttribute] // RVA: 0xD9F840 Offset: 0xD9F840 VA: 0xD9F840
	internal XmlSchemaAnyAttribute AttributeWildcard { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xD9F850 Offset: 0xD9F850 VA: 0xD9F850
	public XmlSchemaAttributeGroup RedefinedAttributeGroup { get; }
	[XmlIgnoreAttribute] // RVA: 0xD9F860 Offset: 0xD9F860 VA: 0xD9F860
	internal XmlSchemaAttributeGroup Redefined { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xD9F870 Offset: 0xD9F870 VA: 0xD9F870
	internal int SelfReferenceCount { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xD9F880 Offset: 0xD9F880 VA: 0xD9F880
	internal override string NameAttribute { get; set; }

	// Methods

	// RVA: 0x1A7482C Offset: 0x1A7482C VA: 0x1A7482C
	public string get_Name() { }

	// RVA: 0x1A74834 Offset: 0x1A74834 VA: 0x1A74834
	public void set_Name(string value) { }

	// RVA: 0x1A7483C Offset: 0x1A7483C VA: 0x1A7483C
	public XmlSchemaObjectCollection get_Attributes() { }

	// RVA: 0x1A74844 Offset: 0x1A74844 VA: 0x1A74844
	public XmlSchemaAnyAttribute get_AnyAttribute() { }

	// RVA: 0x1A7484C Offset: 0x1A7484C VA: 0x1A7484C
	public void set_AnyAttribute(XmlSchemaAnyAttribute value) { }

	// RVA: 0x1A74854 Offset: 0x1A74854 VA: 0x1A74854
	public XmlQualifiedName get_QualifiedName() { }

	// RVA: 0x1A7485C Offset: 0x1A7485C VA: 0x1A7485C
	internal XmlSchemaObjectTable get_AttributeUses() { }

	// RVA: 0x1A7495C Offset: 0x1A7495C VA: 0x1A7495C
	internal XmlSchemaAnyAttribute get_AttributeWildcard() { }

	// RVA: 0x1A74964 Offset: 0x1A74964 VA: 0x1A74964
	internal void set_AttributeWildcard(XmlSchemaAnyAttribute value) { }

	// RVA: 0x1A7496C Offset: 0x1A7496C VA: 0x1A7496C
	public XmlSchemaAttributeGroup get_RedefinedAttributeGroup() { }

	// RVA: 0x1A74974 Offset: 0x1A74974 VA: 0x1A74974
	internal XmlSchemaAttributeGroup get_Redefined() { }

	// RVA: 0x1A7497C Offset: 0x1A7497C VA: 0x1A7497C
	internal void set_Redefined(XmlSchemaAttributeGroup value) { }

	// RVA: 0x1A74984 Offset: 0x1A74984 VA: 0x1A74984
	internal int get_SelfReferenceCount() { }

	// RVA: 0x1A7498C Offset: 0x1A7498C VA: 0x1A7498C
	internal void set_SelfReferenceCount(int value) { }

	// RVA: 0x1A74994 Offset: 0x1A74994 VA: 0x1A74994 Slot: 11
	internal override string get_NameAttribute() { }

	// RVA: 0x1A7499C Offset: 0x1A7499C VA: 0x1A7499C Slot: 12
	internal override void set_NameAttribute(string value) { }

	// RVA: 0x1A749A4 Offset: 0x1A749A4 VA: 0x1A749A4
	internal void SetQualifiedName(XmlQualifiedName value) { }

	// RVA: 0x1A749AC Offset: 0x1A749AC VA: 0x1A749AC Slot: 13
	internal override XmlSchemaObject Clone() { }

	// RVA: 0x1A74E3C Offset: 0x1A74E3C VA: 0x1A74E3C
	public void .ctor() { }
}

// Namespace: System.Xml.Schema
