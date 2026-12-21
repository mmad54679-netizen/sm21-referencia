// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 197681-197812

public sealed class XmlSchemaInference // TypeDefIndex: 2248
{
	// Fields
	internal static XmlQualifiedName ST_boolean; // 0x0
	internal static XmlQualifiedName ST_byte; // 0x8
	internal static XmlQualifiedName ST_unsignedByte; // 0x10
	internal static XmlQualifiedName ST_short; // 0x18
	internal static XmlQualifiedName ST_unsignedShort; // 0x20
	internal static XmlQualifiedName ST_int; // 0x28
	internal static XmlQualifiedName ST_unsignedInt; // 0x30
	internal static XmlQualifiedName ST_long; // 0x38
	internal static XmlQualifiedName ST_unsignedLong; // 0x40
	internal static XmlQualifiedName ST_integer; // 0x48
	internal static XmlQualifiedName ST_decimal; // 0x50
	internal static XmlQualifiedName ST_float; // 0x58
	internal static XmlQualifiedName ST_double; // 0x60
	internal static XmlQualifiedName ST_duration; // 0x68
	internal static XmlQualifiedName ST_dateTime; // 0x70
	internal static XmlQualifiedName ST_time; // 0x78
	internal static XmlQualifiedName ST_date; // 0x80
	internal static XmlQualifiedName ST_gYearMonth; // 0x88
	internal static XmlQualifiedName ST_string; // 0x90
	internal static XmlQualifiedName ST_anySimpleType; // 0x98
	internal static XmlQualifiedName[] SimpleTypes; // 0xA0
	private XmlSchema rootSchema; // 0x10
	private XmlSchemaSet schemaSet; // 0x18
	private XmlReader xtr; // 0x20
	private NameTable nametable; // 0x28
	private string TargetNamespace; // 0x30
	private XmlNamespaceManager NamespaceManager; // 0x38
	private ArrayList schemaList; // 0x40
	private XmlSchemaInference.InferenceOption occurrence; // 0x48
	private XmlSchemaInference.InferenceOption typeInference; // 0x4C

	// Properties
	public XmlSchemaInference.InferenceOption Occurrence { get; set; }
	public XmlSchemaInference.InferenceOption TypeInference { set; }

	// Methods

	// RVA: 0x1A7A708 Offset: 0x1A7A708 VA: 0x1A7A708
	public void set_Occurrence(XmlSchemaInference.InferenceOption value) { }

	// RVA: 0x1A7A710 Offset: 0x1A7A710 VA: 0x1A7A710
	public XmlSchemaInference.InferenceOption get_Occurrence() { }

	// RVA: 0x1A7A718 Offset: 0x1A7A718 VA: 0x1A7A718
	public void set_TypeInference(XmlSchemaInference.InferenceOption value) { }

	// RVA: 0x1A7A720 Offset: 0x1A7A720 VA: 0x1A7A720
	public void .ctor() { }

	// RVA: 0x1A7A808 Offset: 0x1A7A808 VA: 0x1A7A808
	public XmlSchemaSet InferSchema(XmlReader instanceDocument) { }

	// RVA: 0x1A7AA9C Offset: 0x1A7AA9C VA: 0x1A7AA9C
	internal XmlSchemaSet InferSchema1(XmlReader instanceDocument, XmlSchemaSet schemas) { }

	// RVA: 0x1A7DA84 Offset: 0x1A7DA84 VA: 0x1A7DA84
	private XmlSchemaAttribute AddAttribute(string localName, string prefix, string childURI, string attrValue, bool bCreatingNewType, XmlSchema parentSchema, XmlSchemaObjectCollection addLocation, XmlSchemaObjectTable compiledAttributes) { }

	// RVA: 0x1A80718 Offset: 0x1A80718 VA: 0x1A80718
	private XmlSchema CreateXmlSchema(string targetNS) { }

	// RVA: 0x1A7B9A0 Offset: 0x1A7B9A0 VA: 0x1A7B9A0
	private XmlSchemaElement AddElement(string localName, string prefix, string childURI, XmlSchema parentSchema, XmlSchemaObjectCollection addLocation, int positionWithinCollection) { }

	// RVA: 0x1A7BF08 Offset: 0x1A7BF08 VA: 0x1A7BF08
	internal void InferElement(XmlSchemaElement xse, bool bCreatingNewType, XmlSchema parentSchema) { }

	// RVA: 0x1A8140C Offset: 0x1A8140C VA: 0x1A8140C
	private XmlSchemaSimpleContentExtension CheckSimpleContentExtension(XmlSchemaComplexType ct) { }

	// RVA: 0x1A80BBC Offset: 0x1A80BBC VA: 0x1A80BBC
	private XmlSchemaType GetEffectiveSchemaType(XmlSchemaElement elem, bool bCreatingNewType) { }

	// RVA: 0x1A818F0 Offset: 0x1A818F0 VA: 0x1A818F0
	internal XmlSchemaElement FindMatchingElement(bool bCreatingNewType, XmlReader xtr, XmlSchemaComplexType ct, ref int lastUsedSeqItem, ref bool bParticleChanged, XmlSchema parentSchema, bool setMaxoccurs) { }

	// RVA: 0x1A80CE4 Offset: 0x1A80CE4 VA: 0x1A80CE4
	internal void ProcessAttributes(ref XmlSchemaElement xse, XmlSchemaType effectiveSchemaType, bool bCreatingNewType, XmlSchema parentSchema) { }

	// RVA: 0x1A81858 Offset: 0x1A81858 VA: 0x1A81858
	private void MoveAttributes(XmlSchemaSimpleContentExtension scExtension, XmlSchemaComplexType ct) { }

	// RVA: 0x1A81530 Offset: 0x1A81530 VA: 0x1A81530
	private void MoveAttributes(XmlSchemaComplexType ct, XmlSchemaSimpleContentExtension simpleContentExtension, bool bCreatingNewType) { }

	// RVA: 0x1A7E8F4 Offset: 0x1A7E8F4 VA: 0x1A7E8F4
	internal XmlSchemaAttribute FindAttribute(ICollection attributes, string attrName) { }

	// RVA: 0x1A807AC Offset: 0x1A807AC VA: 0x1A807AC
	internal XmlSchemaElement FindGlobalElement(string namespaceURI, string localName, out XmlSchema parentSchema) { }

	// RVA: 0x1A82A9C Offset: 0x1A82A9C VA: 0x1A82A9C
	internal XmlSchemaElement FindElement(XmlSchemaObjectCollection elements, string elementName) { }

	// RVA: 0x1A7E230 Offset: 0x1A7E230 VA: 0x1A7E230
	internal XmlSchemaAttribute FindAttributeRef(ICollection attributes, string attributeName, string nsURI) { }

	// RVA: 0x1A82BD8 Offset: 0x1A82BD8 VA: 0x1A82BD8
	internal XmlSchemaElement FindElementRef(XmlSchemaObjectCollection elements, string elementName, string nsURI) { }

	// RVA: 0x1A8134C Offset: 0x1A8134C VA: 0x1A8134C
	internal void MakeExistingAttributesOptional(XmlSchemaComplexType ct, XmlSchemaObjectCollection attributesInInstance) { }

	// RVA: 0x1A82FE8 Offset: 0x1A82FE8 VA: 0x1A82FE8
	private void SwitchUseToOptional(XmlSchemaObjectCollection attributes, XmlSchemaObjectCollection attributesInInstance) { }

	// RVA: 0x1A7EC28 Offset: 0x1A7EC28 VA: 0x1A7EC28
	internal XmlQualifiedName RefineSimpleType(string s, ref int iTypeFlags) { }

	// RVA: 0x1A83114 Offset: 0x1A83114 VA: 0x1A83114
	internal static int InferSimpleType(string s, ref bool bNeedsRangeCheck) { }

	// RVA: 0x1A84690 Offset: 0x1A84690 VA: 0x1A84690
	internal static int DateTime(string s, bool bDate, bool bTime) { }

	// RVA: 0x1A82D3C Offset: 0x1A82D3C VA: 0x1A82D3C
	private XmlSchemaElement CreateNewElementforChoice(XmlSchemaElement copyElement) { }

	// RVA: 0x1A7FE18 Offset: 0x1A7FE18 VA: 0x1A7FE18
	private static int GetSchemaType(XmlQualifiedName qname) { }

	// RVA: 0x1A828F8 Offset: 0x1A828F8 VA: 0x1A828F8
	internal void SetMinMaxOccurs(XmlSchemaElement el, bool setMaxOccurs) { }

	// RVA: 0x1A847B0 Offset: 0x1A847B0 VA: 0x1A847B0
	private static void .cctor() { }
}

// Namespace: 
