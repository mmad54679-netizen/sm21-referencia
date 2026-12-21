// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 201853-202036

public class XmlSchemaComplexType : XmlSchemaType // TypeDefIndex: 2313
{
	// Fields
	private XmlSchemaDerivationMethod block; // 0x94
	private XmlSchemaContentModel contentModel; // 0x98
	private XmlSchemaParticle particle; // 0xA0
	private XmlSchemaObjectCollection attributes; // 0xA8
	private XmlSchemaAnyAttribute anyAttribute; // 0xB0
	private XmlSchemaParticle contentTypeParticle; // 0xB8
	private XmlSchemaDerivationMethod blockResolved; // 0xC0
	private XmlSchemaObjectTable localElements; // 0xC8
	private XmlSchemaObjectTable attributeUses; // 0xD0
	private XmlSchemaAnyAttribute attributeWildcard; // 0xD8
	private static XmlSchemaComplexType anyTypeLax; // 0x0
	private static XmlSchemaComplexType anyTypeSkip; // 0x8
	private static XmlSchemaComplexType untypedAnyType; // 0x10
	private byte pvFlags; // 0xE0

	// Properties
	[XmlIgnoreAttribute] // RVA: 0xDA0048 Offset: 0xDA0048 VA: 0xDA0048
	internal static XmlSchemaComplexType AnyType { get; }
	[XmlIgnoreAttribute] // RVA: 0xDA0058 Offset: 0xDA0058 VA: 0xDA0058
	internal static XmlSchemaComplexType UntypedAnyType { get; }
	internal static ContentValidator AnyTypeContentValidator { get; }
	[DefaultValueAttribute] // RVA: 0xDA0068 Offset: 0xDA0068 VA: 0xDA0068
	[XmlAttributeAttribute] // RVA: 0xDA0068 Offset: 0xDA0068 VA: 0xDA0068
	public bool IsAbstract { get; set; }
	[XmlAttributeAttribute] // RVA: 0xDA00B8 Offset: 0xDA00B8 VA: 0xDA00B8
	[DefaultValueAttribute] // RVA: 0xDA00B8 Offset: 0xDA00B8 VA: 0xDA00B8
	public XmlSchemaDerivationMethod Block { get; set; }
	[DefaultValueAttribute] // RVA: 0xDA0158 Offset: 0xDA0158 VA: 0xDA0158
	[XmlAttributeAttribute] // RVA: 0xDA0158 Offset: 0xDA0158 VA: 0xDA0158
	public override bool IsMixed { get; set; }
	[XmlElementAttribute] // RVA: 0xDA01A8 Offset: 0xDA01A8 VA: 0xDA01A8
	[XmlElementAttribute] // RVA: 0xDA01A8 Offset: 0xDA01A8 VA: 0xDA01A8
	public XmlSchemaContentModel ContentModel { get; set; }
	[XmlElementAttribute] // RVA: 0xDA026C Offset: 0xDA026C VA: 0xDA026C
	[XmlElementAttribute] // RVA: 0xDA026C Offset: 0xDA026C VA: 0xDA026C
	[XmlElementAttribute] // RVA: 0xDA026C Offset: 0xDA026C VA: 0xDA026C
	[XmlElementAttribute] // RVA: 0xDA026C Offset: 0xDA026C VA: 0xDA026C
	public XmlSchemaParticle Particle { get; set; }
	[XmlElementAttribute] // RVA: 0xDA03B0 Offset: 0xDA03B0 VA: 0xDA03B0
	[XmlElementAttribute] // RVA: 0xDA03B0 Offset: 0xDA03B0 VA: 0xDA03B0
	public XmlSchemaObjectCollection Attributes { get; }
	[XmlElementAttribute] // RVA: 0xDA0474 Offset: 0xDA0474 VA: 0xDA0474
	public XmlSchemaAnyAttribute AnyAttribute { get; set; }
	[XmlIgnoreAttribute] // RVA: 0xDA04AC Offset: 0xDA04AC VA: 0xDA04AC
	public XmlSchemaContentType ContentType { get; }
	[XmlIgnoreAttribute] // RVA: 0xDA04BC Offset: 0xDA04BC VA: 0xDA04BC
	public XmlSchemaParticle ContentTypeParticle { get; }
	[XmlIgnoreAttribute] // RVA: 0xDA04CC Offset: 0xDA04CC VA: 0xDA04CC
	public XmlSchemaDerivationMethod BlockResolved { get; }
	[XmlIgnoreAttribute] // RVA: 0xDA04DC Offset: 0xDA04DC VA: 0xDA04DC
	public XmlSchemaObjectTable AttributeUses { get; }
	[XmlIgnoreAttribute] // RVA: 0xDA04EC Offset: 0xDA04EC VA: 0xDA04EC
	public XmlSchemaAnyAttribute AttributeWildcard { get; }
	[XmlIgnoreAttribute] // RVA: 0xDA04FC Offset: 0xDA04FC VA: 0xDA04FC
	internal XmlSchemaObjectTable LocalElements { get; }
	internal bool HasWildCard { set; }

	// Methods

	// RVA: 0x1A7600C Offset: 0x1A7600C VA: 0x1A7600C
	private static void .cctor() { }

	// RVA: 0x1A761DC Offset: 0x1A761DC VA: 0x1A761DC
	private static XmlSchemaComplexType CreateAnyType(XmlSchemaContentProcessing processContents) { }

	// RVA: 0x1A76484 Offset: 0x1A76484 VA: 0x1A76484
	public void .ctor() { }

	// RVA: 0x1A76960 Offset: 0x1A76960 VA: 0x1A76960
	internal static XmlSchemaComplexType get_AnyType() { }

	// RVA: 0x1A769C8 Offset: 0x1A769C8 VA: 0x1A769C8
	internal static XmlSchemaComplexType get_UntypedAnyType() { }

	// RVA: 0x1A76504 Offset: 0x1A76504 VA: 0x1A76504
	internal static ContentValidator get_AnyTypeContentValidator() { }

	// RVA: 0x1A76A30 Offset: 0x1A76A30 VA: 0x1A76A30
	public bool get_IsAbstract() { }

	// RVA: 0x1A76A3C Offset: 0x1A76A3C VA: 0x1A76A3C
	public void set_IsAbstract(bool value) { }

	// RVA: 0x1A76A58 Offset: 0x1A76A58 VA: 0x1A76A58
	public XmlSchemaDerivationMethod get_Block() { }

	// RVA: 0x1A76A60 Offset: 0x1A76A60 VA: 0x1A76A60
	public void set_Block(XmlSchemaDerivationMethod value) { }

	// RVA: 0x1A76A68 Offset: 0x1A76A68 VA: 0x1A76A68 Slot: 14
	public override bool get_IsMixed() { }

	// RVA: 0x1A76A74 Offset: 0x1A76A74 VA: 0x1A76A74 Slot: 15
	public override void set_IsMixed(bool value) { }

	// RVA: 0x1A76A90 Offset: 0x1A76A90 VA: 0x1A76A90
	public XmlSchemaContentModel get_ContentModel() { }

	// RVA: 0x1A76A98 Offset: 0x1A76A98 VA: 0x1A76A98
	public void set_ContentModel(XmlSchemaContentModel value) { }

	// RVA: 0x1A76AA0 Offset: 0x1A76AA0 VA: 0x1A76AA0
	public XmlSchemaParticle get_Particle() { }

	// RVA: 0x1A76AA8 Offset: 0x1A76AA8 VA: 0x1A76AA8
	public void set_Particle(XmlSchemaParticle value) { }

	// RVA: 0x1A76AB0 Offset: 0x1A76AB0 VA: 0x1A76AB0
	public XmlSchemaObjectCollection get_Attributes() { }

	// RVA: 0x1A76B1C Offset: 0x1A76B1C VA: 0x1A76B1C
	public XmlSchemaAnyAttribute get_AnyAttribute() { }

	// RVA: 0x1A76B24 Offset: 0x1A76B24 VA: 0x1A76B24
	public void set_AnyAttribute(XmlSchemaAnyAttribute value) { }

	// RVA: 0x1A76B2C Offset: 0x1A76B2C VA: 0x1A76B2C
	public XmlSchemaContentType get_ContentType() { }

	// RVA: 0x1A76B34 Offset: 0x1A76B34 VA: 0x1A76B34
	public XmlSchemaParticle get_ContentTypeParticle() { }

	// RVA: 0x1A76B3C Offset: 0x1A76B3C VA: 0x1A76B3C
	public XmlSchemaDerivationMethod get_BlockResolved() { }

	// RVA: 0x1A76B44 Offset: 0x1A76B44 VA: 0x1A76B44
	public XmlSchemaObjectTable get_AttributeUses() { }

	// RVA: 0x1A76BAC Offset: 0x1A76BAC VA: 0x1A76BAC
	public XmlSchemaAnyAttribute get_AttributeWildcard() { }

	// RVA: 0x1A76BB4 Offset: 0x1A76BB4 VA: 0x1A76BB4
	internal XmlSchemaObjectTable get_LocalElements() { }

	// RVA: 0x1A76C1C Offset: 0x1A76C1C VA: 0x1A76C1C
	internal void SetContentTypeParticle(XmlSchemaParticle value) { }

	// RVA: 0x1A76C24 Offset: 0x1A76C24 VA: 0x1A76C24
	internal void SetBlockResolved(XmlSchemaDerivationMethod value) { }

	// RVA: 0x1A76C2C Offset: 0x1A76C2C VA: 0x1A76C2C
	internal void SetAttributeWildcard(XmlSchemaAnyAttribute value) { }

	// RVA: 0x1A76C34 Offset: 0x1A76C34 VA: 0x1A76C34
	internal void set_HasWildCard(bool value) { }

	// RVA: 0x1A76C50 Offset: 0x1A76C50 VA: 0x1A76C50
	internal void SetAttributes(XmlSchemaObjectCollection newAttributes) { }

	// RVA: 0x1A76C58 Offset: 0x1A76C58 VA: 0x1A76C58
	internal bool ContainsIdAttribute(bool findAll) { }

	// RVA: 0x1A77000 Offset: 0x1A77000 VA: 0x1A77000 Slot: 13
	internal override XmlSchemaObject Clone() { }

	// RVA: 0x1A77008 Offset: 0x1A77008 VA: 0x1A77008
	internal XmlSchemaObject Clone(XmlSchema parentSchema) { }

	// RVA: 0x1A77B88 Offset: 0x1A77B88 VA: 0x1A77B88
	private void ClearCompiledState() { }

	// RVA: 0x1A74C0C Offset: 0x1A74C0C VA: 0x1A74C0C
	internal static XmlSchemaObjectCollection CloneAttributes(XmlSchemaObjectCollection attributes) { }

	// RVA: 0x1A77C7C Offset: 0x1A77C7C VA: 0x1A77C7C
	private static XmlSchemaObjectCollection CloneGroupBaseParticles(XmlSchemaObjectCollection groupBaseParticles, XmlSchema parentSchema) { }

	// RVA: 0x1A778E8 Offset: 0x1A778E8 VA: 0x1A778E8
	internal static XmlSchemaParticle CloneParticle(XmlSchemaParticle particle, XmlSchema parentSchema) { }

	// RVA: 0x1A77E78 Offset: 0x1A77E78 VA: 0x1A77E78
	private static XmlSchemaForm GetResolvedElementForm(XmlSchema parentSchema, XmlSchemaElement element) { }

	// RVA: 0x1A7767C Offset: 0x1A7767C VA: 0x1A7767C
	internal static bool HasParticleRef(XmlSchemaParticle particle, XmlSchema parentSchema) { }

	// RVA: 0x1A74AAC Offset: 0x1A74AAC VA: 0x1A74AAC
	internal static bool HasAttributeQNameRef(XmlSchemaObjectCollection attributes) { }
}

// Namespace: System.Xml.Schema
