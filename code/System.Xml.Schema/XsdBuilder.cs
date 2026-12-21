// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 206223-206760

internal sealed class XsdBuilder : SchemaBuilder // TypeDefIndex: 2401
{
	// Fields
	private static readonly XsdBuilder.State[] SchemaElement; // 0x0
	private static readonly XsdBuilder.State[] SchemaSubelements; // 0x8
	private static readonly XsdBuilder.State[] AttributeSubelements; // 0x10
	private static readonly XsdBuilder.State[] ElementSubelements; // 0x18
	private static readonly XsdBuilder.State[] ComplexTypeSubelements; // 0x20
	private static readonly XsdBuilder.State[] SimpleContentSubelements; // 0x28
	private static readonly XsdBuilder.State[] SimpleContentExtensionSubelements; // 0x30
	private static readonly XsdBuilder.State[] SimpleContentRestrictionSubelements; // 0x38
	private static readonly XsdBuilder.State[] ComplexContentSubelements; // 0x40
	private static readonly XsdBuilder.State[] ComplexContentExtensionSubelements; // 0x48
	private static readonly XsdBuilder.State[] ComplexContentRestrictionSubelements; // 0x50
	private static readonly XsdBuilder.State[] SimpleTypeSubelements; // 0x58
	private static readonly XsdBuilder.State[] SimpleTypeRestrictionSubelements; // 0x60
	private static readonly XsdBuilder.State[] SimpleTypeListSubelements; // 0x68
	private static readonly XsdBuilder.State[] SimpleTypeUnionSubelements; // 0x70
	private static readonly XsdBuilder.State[] RedefineSubelements; // 0x78
	private static readonly XsdBuilder.State[] AttributeGroupSubelements; // 0x80
	private static readonly XsdBuilder.State[] GroupSubelements; // 0x88
	private static readonly XsdBuilder.State[] AllSubelements; // 0x90
	private static readonly XsdBuilder.State[] ChoiceSequenceSubelements; // 0x98
	private static readonly XsdBuilder.State[] IdentityConstraintSubelements; // 0xA0
	private static readonly XsdBuilder.State[] AnnotationSubelements; // 0xA8
	private static readonly XsdBuilder.State[] AnnotatedSubelements; // 0xB0
	private static readonly XsdBuilder.XsdAttributeEntry[] SchemaAttributes; // 0xB8
	private static readonly XsdBuilder.XsdAttributeEntry[] AttributeAttributes; // 0xC0
	private static readonly XsdBuilder.XsdAttributeEntry[] ElementAttributes; // 0xC8
	private static readonly XsdBuilder.XsdAttributeEntry[] ComplexTypeAttributes; // 0xD0
	private static readonly XsdBuilder.XsdAttributeEntry[] SimpleContentAttributes; // 0xD8
	private static readonly XsdBuilder.XsdAttributeEntry[] SimpleContentExtensionAttributes; // 0xE0
	private static readonly XsdBuilder.XsdAttributeEntry[] SimpleContentRestrictionAttributes; // 0xE8
	private static readonly XsdBuilder.XsdAttributeEntry[] ComplexContentAttributes; // 0xF0
	private static readonly XsdBuilder.XsdAttributeEntry[] ComplexContentExtensionAttributes; // 0xF8
	private static readonly XsdBuilder.XsdAttributeEntry[] ComplexContentRestrictionAttributes; // 0x100
	private static readonly XsdBuilder.XsdAttributeEntry[] SimpleTypeAttributes; // 0x108
	private static readonly XsdBuilder.XsdAttributeEntry[] SimpleTypeRestrictionAttributes; // 0x110
	private static readonly XsdBuilder.XsdAttributeEntry[] SimpleTypeUnionAttributes; // 0x118
	private static readonly XsdBuilder.XsdAttributeEntry[] SimpleTypeListAttributes; // 0x120
	private static readonly XsdBuilder.XsdAttributeEntry[] AttributeGroupAttributes; // 0x128
	private static readonly XsdBuilder.XsdAttributeEntry[] AttributeGroupRefAttributes; // 0x130
	private static readonly XsdBuilder.XsdAttributeEntry[] GroupAttributes; // 0x138
	private static readonly XsdBuilder.XsdAttributeEntry[] GroupRefAttributes; // 0x140
	private static readonly XsdBuilder.XsdAttributeEntry[] ParticleAttributes; // 0x148
	private static readonly XsdBuilder.XsdAttributeEntry[] AnyAttributes; // 0x150
	private static readonly XsdBuilder.XsdAttributeEntry[] IdentityConstraintAttributes; // 0x158
	private static readonly XsdBuilder.XsdAttributeEntry[] SelectorAttributes; // 0x160
	private static readonly XsdBuilder.XsdAttributeEntry[] FieldAttributes; // 0x168
	private static readonly XsdBuilder.XsdAttributeEntry[] NotationAttributes; // 0x170
	private static readonly XsdBuilder.XsdAttributeEntry[] IncludeAttributes; // 0x178
	private static readonly XsdBuilder.XsdAttributeEntry[] ImportAttributes; // 0x180
	private static readonly XsdBuilder.XsdAttributeEntry[] FacetAttributes; // 0x188
	private static readonly XsdBuilder.XsdAttributeEntry[] AnyAttributeAttributes; // 0x190
	private static readonly XsdBuilder.XsdAttributeEntry[] DocumentationAttributes; // 0x198
	private static readonly XsdBuilder.XsdAttributeEntry[] AppinfoAttributes; // 0x1A0
	private static readonly XsdBuilder.XsdAttributeEntry[] RedefineAttributes; // 0x1A8
	private static readonly XsdBuilder.XsdAttributeEntry[] AnnotationAttributes; // 0x1B0
	private static readonly XsdBuilder.XsdEntry[] SchemaEntries; // 0x1B8
	private static readonly int[] DerivationMethodValues; // 0x1C0
	private static readonly string[] DerivationMethodStrings; // 0x1C8
	private static readonly string[] FormStringValues; // 0x1D0
	private static readonly string[] UseStringValues; // 0x1D8
	private static readonly string[] ProcessContentsStringValues; // 0x1E0
	private XmlReader reader; // 0x10
	private PositionInfo positionInfo; // 0x18
	private XsdBuilder.XsdEntry currentEntry; // 0x20
	private XsdBuilder.XsdEntry nextEntry; // 0x28
	private bool hasChild; // 0x30
	private HWStack stateHistory; // 0x38
	private Stack containerStack; // 0x40
	private XmlNameTable nameTable; // 0x48
	private SchemaNames schemaNames; // 0x50
	private XmlNamespaceManager namespaceManager; // 0x58
	private bool canIncludeImport; // 0x60
	private XmlSchema schema; // 0x68
	private XmlSchemaObject xso; // 0x70
	private XmlSchemaElement element; // 0x78
	private XmlSchemaAny anyElement; // 0x80
	private XmlSchemaAttribute attribute; // 0x88
	private XmlSchemaAnyAttribute anyAttribute; // 0x90
	private XmlSchemaComplexType complexType; // 0x98
	private XmlSchemaSimpleType simpleType; // 0xA0
	private XmlSchemaComplexContent complexContent; // 0xA8
	private XmlSchemaComplexContentExtension complexContentExtension; // 0xB0
	private XmlSchemaComplexContentRestriction complexContentRestriction; // 0xB8
	private XmlSchemaSimpleContent simpleContent; // 0xC0
	private XmlSchemaSimpleContentExtension simpleContentExtension; // 0xC8
	private XmlSchemaSimpleContentRestriction simpleContentRestriction; // 0xD0
	private XmlSchemaSimpleTypeUnion simpleTypeUnion; // 0xD8
	private XmlSchemaSimpleTypeList simpleTypeList; // 0xE0
	private XmlSchemaSimpleTypeRestriction simpleTypeRestriction; // 0xE8
	private XmlSchemaGroup group; // 0xF0
	private XmlSchemaGroupRef groupRef; // 0xF8
	private XmlSchemaAll all; // 0x100
	private XmlSchemaChoice choice; // 0x108
	private XmlSchemaSequence sequence; // 0x110
	private XmlSchemaParticle particle; // 0x118
	private XmlSchemaAttributeGroup attributeGroup; // 0x120
	private XmlSchemaAttributeGroupRef attributeGroupRef; // 0x128
	private XmlSchemaNotation notation; // 0x130
	private XmlSchemaIdentityConstraint identityConstraint; // 0x138
	private XmlSchemaXPath xpath; // 0x140
	private XmlSchemaInclude include; // 0x148
	private XmlSchemaImport import; // 0x150
	private XmlSchemaAnnotation annotation; // 0x158
	private XmlSchemaAppInfo appInfo; // 0x160
	private XmlSchemaDocumentation documentation; // 0x168
	private XmlSchemaFacet facet; // 0x170
	private XmlNode[] markup; // 0x178
	private XmlSchemaRedefine redefine; // 0x180
	private ValidationEventHandler validationEventHandler; // 0x188
	private ArrayList unhandledAttributes; // 0x190
	private Hashtable namespaces; // 0x198

	// Properties
	private SchemaNames.Token CurrentElement { get; }
	private SchemaNames.Token ParentElement { get; }
	private XmlSchemaObject ParentContainer { get; }

	// Methods

	// RVA: 0x17D1268 Offset: 0x17D1268 VA: 0x17D1268
	internal void .ctor(XmlReader reader, XmlNamespaceManager curmgr, XmlSchema schema, XmlNameTable nameTable, SchemaNames schemaNames, ValidationEventHandler eventhandler) { }

	// RVA: 0x17D1404 Offset: 0x17D1404 VA: 0x17D1404 Slot: 4
	internal override bool ProcessElement(string prefix, string name, string ns) { }

	// RVA: 0x17D18E8 Offset: 0x17D18E8 VA: 0x17D18E8 Slot: 5
	internal override void ProcessAttribute(string prefix, string name, string ns, string value) { }

	// RVA: 0x17D1E54 Offset: 0x17D1E54 VA: 0x17D1E54 Slot: 6
	internal override bool IsContentParsed() { }

	// RVA: 0x17D1E70 Offset: 0x17D1E70 VA: 0x17D1E70 Slot: 7
	internal override void ProcessMarkup(XmlNode[] markup) { }

	// RVA: 0x17D1E78 Offset: 0x17D1E78 VA: 0x17D1E78 Slot: 8
	internal override void ProcessCData(string value) { }

	// RVA: 0x17D1ED8 Offset: 0x17D1ED8 VA: 0x17D1ED8 Slot: 9
	internal override void StartChildren() { }

	// RVA: 0x17D2054 Offset: 0x17D2054 VA: 0x17D2054 Slot: 10
	internal override void EndChildren() { }

	// RVA: 0x17D168C Offset: 0x17D168C VA: 0x17D168C
	private void Push() { }

	// RVA: 0x17D2094 Offset: 0x17D2094 VA: 0x17D2094
	private void Pop() { }

	// RVA: 0x17D2AF8 Offset: 0x17D2AF8 VA: 0x17D2AF8
	private SchemaNames.Token get_CurrentElement() { }

	// RVA: 0x17D2B14 Offset: 0x17D2B14 VA: 0x17D2B14
	private SchemaNames.Token get_ParentElement() { }

	// RVA: 0x17D2B94 Offset: 0x17D2B94 VA: 0x17D2B94
	private XmlSchemaObject get_ParentContainer() { }

	// RVA: 0x17D214C Offset: 0x17D214C VA: 0x17D214C
	private XmlSchemaObject GetContainer(XsdBuilder.State state) { }

	// RVA: 0x17D2280 Offset: 0x17D2280 VA: 0x17D2280
	private void SetContainer(XsdBuilder.State state, object container) { }

	// RVA: 0x17D2C2C Offset: 0x17D2C2C VA: 0x17D2C2C
	private static void BuildAnnotated_Id(XsdBuilder builder, string value) { }

	// RVA: 0x17D2C54 Offset: 0x17D2C54 VA: 0x17D2C54
	private static void BuildSchema_AttributeFormDefault(XsdBuilder builder, string value) { }

	// RVA: 0x17D2DDC Offset: 0x17D2DDC VA: 0x17D2DDC
	private static void BuildSchema_ElementFormDefault(XsdBuilder builder, string value) { }

	// RVA: 0x17D2E80 Offset: 0x17D2E80 VA: 0x17D2E80
	private static void BuildSchema_TargetNamespace(XsdBuilder builder, string value) { }

	// RVA: 0x17D2EA4 Offset: 0x17D2EA4 VA: 0x17D2EA4
	private static void BuildSchema_Version(XsdBuilder builder, string value) { }

	// RVA: 0x17D2EC8 Offset: 0x17D2EC8 VA: 0x17D2EC8
	private static void BuildSchema_FinalDefault(XsdBuilder builder, string value) { }

	// RVA: 0x17D31BC Offset: 0x17D31BC VA: 0x17D31BC
	private static void BuildSchema_BlockDefault(XsdBuilder builder, string value) { }

	// RVA: 0x17D3234 Offset: 0x17D3234 VA: 0x17D3234
	private static void InitSchema(XsdBuilder builder, string value) { }

	// RVA: 0x17D3258 Offset: 0x17D3258 VA: 0x17D3258
	private static void InitInclude(XsdBuilder builder, string value) { }

	// RVA: 0x17D32FC Offset: 0x17D32FC VA: 0x17D32FC
	private static void BuildInclude_SchemaLocation(XsdBuilder builder, string value) { }

	// RVA: 0x17D3320 Offset: 0x17D3320 VA: 0x17D3320
	private static void InitImport(XsdBuilder builder, string value) { }

	// RVA: 0x17D33C4 Offset: 0x17D33C4 VA: 0x17D33C4
	private static void BuildImport_Namespace(XsdBuilder builder, string value) { }

	// RVA: 0x17D33E8 Offset: 0x17D33E8 VA: 0x17D33E8
	private static void BuildImport_SchemaLocation(XsdBuilder builder, string value) { }

	// RVA: 0x17D340C Offset: 0x17D340C VA: 0x17D340C
	private static void InitRedefine(XsdBuilder builder, string value) { }

	// RVA: 0x17D34B0 Offset: 0x17D34B0 VA: 0x17D34B0
	private static void BuildRedefine_SchemaLocation(XsdBuilder builder, string value) { }

	// RVA: 0x17D34D4 Offset: 0x17D34D4 VA: 0x17D34D4
	private static void EndRedefine(XsdBuilder builder) { }

	// RVA: 0x17D34F0 Offset: 0x17D34F0 VA: 0x17D34F0
	private static void InitAttribute(XsdBuilder builder, string value) { }

	// RVA: 0x17D37C4 Offset: 0x17D37C4 VA: 0x17D37C4
	private static void BuildAttribute_Default(XsdBuilder builder, string value) { }

	// RVA: 0x17D37E8 Offset: 0x17D37E8 VA: 0x17D37E8
	private static void BuildAttribute_Fixed(XsdBuilder builder, string value) { }

	// RVA: 0x17D380C Offset: 0x17D380C VA: 0x17D380C
	private static void BuildAttribute_Form(XsdBuilder builder, string value) { }

	// RVA: 0x17D38B0 Offset: 0x17D38B0 VA: 0x17D38B0
	private static void BuildAttribute_Use(XsdBuilder builder, string value) { }

	// RVA: 0x17D3954 Offset: 0x17D3954 VA: 0x17D3954
	private static void BuildAttribute_Ref(XsdBuilder builder, string value) { }

	// RVA: 0x17D3B44 Offset: 0x17D3B44 VA: 0x17D3B44
	private static void BuildAttribute_Name(XsdBuilder builder, string value) { }

	// RVA: 0x17D3B68 Offset: 0x17D3B68 VA: 0x17D3B68
	private static void BuildAttribute_Type(XsdBuilder builder, string value) { }

	// RVA: 0x17D3BE8 Offset: 0x17D3BE8 VA: 0x17D3BE8
	private static void InitElement(XsdBuilder builder, string value) { }

	// RVA: 0x17D3CE0 Offset: 0x17D3CE0 VA: 0x17D3CE0
	private static void BuildElement_Abstract(XsdBuilder builder, string value) { }

	// RVA: 0x17D3E78 Offset: 0x17D3E78 VA: 0x17D3E78
	private static void BuildElement_Block(XsdBuilder builder, string value) { }

	// RVA: 0x17D3EF0 Offset: 0x17D3EF0 VA: 0x17D3EF0
	private static void BuildElement_Default(XsdBuilder builder, string value) { }

	// RVA: 0x17D3F14 Offset: 0x17D3F14 VA: 0x17D3F14
	private static void BuildElement_Form(XsdBuilder builder, string value) { }

	// RVA: 0x17D3FB8 Offset: 0x17D3FB8 VA: 0x17D3FB8
	private static void BuildElement_SubstitutionGroup(XsdBuilder builder, string value) { }

	// RVA: 0x17D4038 Offset: 0x17D4038 VA: 0x17D4038
	private static void BuildElement_Final(XsdBuilder builder, string value) { }

	// RVA: 0x17D40B0 Offset: 0x17D40B0 VA: 0x17D40B0
	private static void BuildElement_Fixed(XsdBuilder builder, string value) { }

	// RVA: 0x17D40D4 Offset: 0x17D40D4 VA: 0x17D40D4
	private static void BuildElement_MaxOccurs(XsdBuilder builder, string value) { }

	// RVA: 0x17D41E8 Offset: 0x17D41E8 VA: 0x17D41E8
	private static void BuildElement_MinOccurs(XsdBuilder builder, string value) { }

	// RVA: 0x17D42FC Offset: 0x17D42FC VA: 0x17D42FC
	private static void BuildElement_Name(XsdBuilder builder, string value) { }

	// RVA: 0x17D4320 Offset: 0x17D4320 VA: 0x17D4320
	private static void BuildElement_Nillable(XsdBuilder builder, string value) { }

	// RVA: 0x17D43A0 Offset: 0x17D43A0 VA: 0x17D43A0
	private static void BuildElement_Ref(XsdBuilder builder, string value) { }

	// RVA: 0x17D4420 Offset: 0x17D4420 VA: 0x17D4420
	private static void BuildElement_Type(XsdBuilder builder, string value) { }

	// RVA: 0x17D44A0 Offset: 0x17D44A0 VA: 0x17D44A0
	private static void InitSimpleType(XsdBuilder builder, string value) { }

	// RVA: 0x17D4770 Offset: 0x17D4770 VA: 0x17D4770
	private static void BuildSimpleType_Name(XsdBuilder builder, string value) { }

	// RVA: 0x17D4794 Offset: 0x17D4794 VA: 0x17D4794
	private static void BuildSimpleType_Final(XsdBuilder builder, string value) { }

	// RVA: 0x17D480C Offset: 0x17D480C VA: 0x17D480C
	private static void InitSimpleTypeUnion(XsdBuilder builder, string value) { }

	// RVA: 0x17D48A8 Offset: 0x17D48A8 VA: 0x17D48A8
	private static void BuildSimpleTypeUnion_MemberTypes(XsdBuilder builder, string value) { }

	// RVA: 0x17D4A90 Offset: 0x17D4A90 VA: 0x17D4A90
	private static void InitSimpleTypeList(XsdBuilder builder, string value) { }

	// RVA: 0x17D4B2C Offset: 0x17D4B2C VA: 0x17D4B2C
	private static void BuildSimpleTypeList_ItemType(XsdBuilder builder, string value) { }

	// RVA: 0x17D4BA8 Offset: 0x17D4BA8 VA: 0x17D4BA8
	private static void InitSimpleTypeRestriction(XsdBuilder builder, string value) { }

	// RVA: 0x17D4C44 Offset: 0x17D4C44 VA: 0x17D4C44
	private static void BuildSimpleTypeRestriction_Base(XsdBuilder builder, string value) { }

	// RVA: 0x17D4CC0 Offset: 0x17D4CC0 VA: 0x17D4CC0
	private static void InitComplexType(XsdBuilder builder, string value) { }

	// RVA: 0x17D4E00 Offset: 0x17D4E00 VA: 0x17D4E00
	private static void BuildComplexType_Abstract(XsdBuilder builder, string value) { }

	// RVA: 0x17D4E80 Offset: 0x17D4E80 VA: 0x17D4E80
	private static void BuildComplexType_Block(XsdBuilder builder, string value) { }

	// RVA: 0x17D4EF8 Offset: 0x17D4EF8 VA: 0x17D4EF8
	private static void BuildComplexType_Final(XsdBuilder builder, string value) { }

	// RVA: 0x17D4F70 Offset: 0x17D4F70 VA: 0x17D4F70
	private static void BuildComplexType_Mixed(XsdBuilder builder, string value) { }

	// RVA: 0x17D4FF8 Offset: 0x17D4FF8 VA: 0x17D4FF8
	private static void BuildComplexType_Name(XsdBuilder builder, string value) { }

	// RVA: 0x17D501C Offset: 0x17D501C VA: 0x17D501C
	private static void InitComplexContent(XsdBuilder builder, string value) { }

	// RVA: 0x17D50F4 Offset: 0x17D50F4 VA: 0x17D50F4
	private static void BuildComplexContent_Mixed(XsdBuilder builder, string value) { }

	// RVA: 0x17D5174 Offset: 0x17D5174 VA: 0x17D5174
	private static void InitComplexContentExtension(XsdBuilder builder, string value) { }

	// RVA: 0x17D5234 Offset: 0x17D5234 VA: 0x17D5234
	private static void BuildComplexContentExtension_Base(XsdBuilder builder, string value) { }

	// RVA: 0x17D52B4 Offset: 0x17D52B4 VA: 0x17D52B4
	private static void InitComplexContentRestriction(XsdBuilder builder, string value) { }

	// RVA: 0x17D5338 Offset: 0x17D5338 VA: 0x17D5338
	private static void BuildComplexContentRestriction_Base(XsdBuilder builder, string value) { }

	// RVA: 0x17D53B8 Offset: 0x17D53B8 VA: 0x17D53B8
	private static void InitSimpleContent(XsdBuilder builder, string value) { }

	// RVA: 0x17D5490 Offset: 0x17D5490 VA: 0x17D5490
	private static void InitSimpleContentExtension(XsdBuilder builder, string value) { }

	// RVA: 0x17D554C Offset: 0x17D554C VA: 0x17D554C
	private static void BuildSimpleContentExtension_Base(XsdBuilder builder, string value) { }

	// RVA: 0x17D55C8 Offset: 0x17D55C8 VA: 0x17D55C8
	private static void InitSimpleContentRestriction(XsdBuilder builder, string value) { }

	// RVA: 0x17D5684 Offset: 0x17D5684 VA: 0x17D5684
	private static void BuildSimpleContentRestriction_Base(XsdBuilder builder, string value) { }

	// RVA: 0x17D5700 Offset: 0x17D5700 VA: 0x17D5700
	private static void InitAttributeGroup(XsdBuilder builder, string value) { }

	// RVA: 0x17D57C0 Offset: 0x17D57C0 VA: 0x17D57C0
	private static void BuildAttributeGroup_Name(XsdBuilder builder, string value) { }

	// RVA: 0x17D57E4 Offset: 0x17D57E4 VA: 0x17D57E4
	private static void InitAttributeGroupRef(XsdBuilder builder, string value) { }

	// RVA: 0x17D5858 Offset: 0x17D5858 VA: 0x17D5858
	private static void BuildAttributeGroupRef_Ref(XsdBuilder builder, string value) { }

	// RVA: 0x17D58D8 Offset: 0x17D58D8 VA: 0x17D58D8
	private static void InitAnyAttribute(XsdBuilder builder, string value) { }

	// RVA: 0x17D5B28 Offset: 0x17D5B28 VA: 0x17D5B28
	private static void BuildAnyAttribute_Namespace(XsdBuilder builder, string value) { }

	// RVA: 0x17D5B4C Offset: 0x17D5B4C VA: 0x17D5B4C
	private static void BuildAnyAttribute_ProcessContents(XsdBuilder builder, string value) { }

	// RVA: 0x17D5BF0 Offset: 0x17D5BF0 VA: 0x17D5BF0
	private static void InitGroup(XsdBuilder builder, string value) { }

	// RVA: 0x17D5CB0 Offset: 0x17D5CB0 VA: 0x17D5CB0
	private static void BuildGroup_Name(XsdBuilder builder, string value) { }

	// RVA: 0x17D5CD4 Offset: 0x17D5CD4 VA: 0x17D5CD4
	private static void InitGroupRef(XsdBuilder builder, string value) { }

	// RVA: 0x17D6018 Offset: 0x17D6018 VA: 0x17D6018
	private static void BuildParticle_MaxOccurs(XsdBuilder builder, string value) { }

	// RVA: 0x17D6034 Offset: 0x17D6034 VA: 0x17D6034
	private static void BuildParticle_MinOccurs(XsdBuilder builder, string value) { }

	// RVA: 0x17D6050 Offset: 0x17D6050 VA: 0x17D6050
	private static void BuildGroupRef_Ref(XsdBuilder builder, string value) { }

	// RVA: 0x17D60D0 Offset: 0x17D60D0 VA: 0x17D60D0
	private static void InitAll(XsdBuilder builder, string value) { }

	// RVA: 0x17D6148 Offset: 0x17D6148 VA: 0x17D6148
	private static void InitChoice(XsdBuilder builder, string value) { }

	// RVA: 0x17D61C0 Offset: 0x17D61C0 VA: 0x17D61C0
	private static void InitSequence(XsdBuilder builder, string value) { }

	// RVA: 0x17D6234 Offset: 0x17D6234 VA: 0x17D6234
	private static void InitAny(XsdBuilder builder, string value) { }

	// RVA: 0x17D62AC Offset: 0x17D62AC VA: 0x17D62AC
	private static void BuildAny_Namespace(XsdBuilder builder, string value) { }

	// RVA: 0x17D62D0 Offset: 0x17D62D0 VA: 0x17D62D0
	private static void BuildAny_ProcessContents(XsdBuilder builder, string value) { }

	// RVA: 0x17D6374 Offset: 0x17D6374 VA: 0x17D6374
	private static void InitNotation(XsdBuilder builder, string value) { }

	// RVA: 0x17D63FC Offset: 0x17D63FC VA: 0x17D63FC
	private static void BuildNotation_Name(XsdBuilder builder, string value) { }

	// RVA: 0x17D6420 Offset: 0x17D6420 VA: 0x17D6420
	private static void BuildNotation_Public(XsdBuilder builder, string value) { }

	// RVA: 0x17D6444 Offset: 0x17D6444 VA: 0x17D6444
	private static void BuildNotation_System(XsdBuilder builder, string value) { }

	// RVA: 0x17D6468 Offset: 0x17D6468 VA: 0x17D6468
	private static void InitFacet(XsdBuilder builder, string value) { }

	// RVA: 0x17D6700 Offset: 0x17D6700 VA: 0x17D6700
	private static void BuildFacet_Fixed(XsdBuilder builder, string value) { }

	// RVA: 0x17D6788 Offset: 0x17D6788 VA: 0x17D6788
	private static void BuildFacet_Value(XsdBuilder builder, string value) { }

	// RVA: 0x17D67AC Offset: 0x17D67AC VA: 0x17D67AC
	private static void InitIdentityConstraint(XsdBuilder builder, string value) { }

	// RVA: 0x17D68CC Offset: 0x17D68CC VA: 0x17D68CC
	private static void BuildIdentityConstraint_Name(XsdBuilder builder, string value) { }

	// RVA: 0x17D68F0 Offset: 0x17D68F0 VA: 0x17D68F0
	private static void BuildIdentityConstraint_Refer(XsdBuilder builder, string value) { }

	// RVA: 0x17D6A08 Offset: 0x17D6A08 VA: 0x17D6A08
	private static void InitSelector(XsdBuilder builder, string value) { }

	// RVA: 0x17D6AA8 Offset: 0x17D6AA8 VA: 0x17D6AA8
	private static void BuildSelector_XPath(XsdBuilder builder, string value) { }

	// RVA: 0x17D6ACC Offset: 0x17D6ACC VA: 0x17D6ACC
	private static void InitField(XsdBuilder builder, string value) { }

	// RVA: 0x17D6B78 Offset: 0x17D6B78 VA: 0x17D6B78
	private static void BuildField_XPath(XsdBuilder builder, string value) { }

	// RVA: 0x17D6B9C Offset: 0x17D6B9C VA: 0x17D6B9C
	private static void InitAnnotation(XsdBuilder builder, string value) { }

	// RVA: 0x17D6C60 Offset: 0x17D6C60 VA: 0x17D6C60
	private static void InitAppinfo(XsdBuilder builder, string value) { }

	// RVA: 0x17D6D00 Offset: 0x17D6D00 VA: 0x17D6D00
	private static void BuildAppinfo_Source(XsdBuilder builder, string value) { }

	// RVA: 0x17D6D84 Offset: 0x17D6D84 VA: 0x17D6D84
	private static void EndAppinfo(XsdBuilder builder) { }

	// RVA: 0x17D6DAC Offset: 0x17D6DAC VA: 0x17D6DAC
	private static void InitDocumentation(XsdBuilder builder, string value) { }

	// RVA: 0x17D6E4C Offset: 0x17D6E4C VA: 0x17D6E4C
	private static void BuildDocumentation_Source(XsdBuilder builder, string value) { }

	// RVA: 0x17D6ECC Offset: 0x17D6ECC VA: 0x17D6ECC
	private static void BuildDocumentation_XmlLang(XsdBuilder builder, string value) { }

	// RVA: 0x17D7038 Offset: 0x17D7038 VA: 0x17D7038
	private static void EndDocumentation(XsdBuilder builder) { }

	// RVA: 0x17D359C Offset: 0x17D359C VA: 0x17D359C
	private void AddAttribute(XmlSchemaObject value) { }

	// RVA: 0x17D5D4C Offset: 0x17D5D4C VA: 0x17D5D4C
	private void AddParticle(XmlSchemaParticle particle) { }

	// RVA: 0x17D1510 Offset: 0x17D1510 VA: 0x17D1510
	private bool GetNextState(XmlQualifiedName qname) { }

	// RVA: 0x17D17C8 Offset: 0x17D17C8 VA: 0x17D17C8
	private bool IsSkipableElement(XmlQualifiedName qname) { }

	// RVA: 0x17D4204 Offset: 0x17D4204 VA: 0x17D4204
	private void SetMinOccurs(XmlSchemaParticle particle, string value) { }

	// RVA: 0x17D40F0 Offset: 0x17D40F0 VA: 0x17D40F0
	private void SetMaxOccurs(XmlSchemaParticle particle, string value) { }

	// RVA: 0x17D3D60 Offset: 0x17D3D60 VA: 0x17D3D60
	private bool ParseBoolean(string value, string attributeName) { }

	// RVA: 0x17D2CF8 Offset: 0x17D2CF8 VA: 0x17D2CF8
	private int ParseEnum(string value, string attributeName, string[] values) { }

	// RVA: 0x17D39D4 Offset: 0x17D39D4 VA: 0x17D39D4
	private XmlQualifiedName ParseQName(string value, string attributeName) { }

	// RVA: 0x17D2F40 Offset: 0x17D2F40 VA: 0x17D2F40
	private int ParseBlockFinalEnum(string value, string attributeName) { }

	// RVA: 0x17D6D80 Offset: 0x17D6D80 VA: 0x17D6D80
	private static string ParseUriReference(string s) { }

	// RVA: 0x17D7060 Offset: 0x17D7060 VA: 0x17D7060
	private void SendValidationEvent(string code, string arg0, string arg1, string arg2) { }

	// RVA: 0x17D17F0 Offset: 0x17D17F0 VA: 0x17D17F0
	private void SendValidationEvent(string code, string msg) { }

	// RVA: 0x17D1D58 Offset: 0x17D1D58 VA: 0x17D1D58
	private void SendValidationEvent(string code, string[] args, XmlSeverityType severity) { }

	// RVA: 0x17D7208 Offset: 0x17D7208 VA: 0x17D7208
	private void SendValidationEvent(XmlSchemaException e, XmlSeverityType severity) { }

	// RVA: 0x17D4A88 Offset: 0x17D4A88 VA: 0x17D4A88
	private void SendValidationEvent(XmlSchemaException e) { }

	// RVA: 0x17D1728 Offset: 0x17D1728 VA: 0x17D1728
	private void RecordPosition() { }

	// RVA: 0x17D72E0 Offset: 0x17D72E0 VA: 0x17D72E0
	private static void .cctor() { }
}

// Namespace: 
