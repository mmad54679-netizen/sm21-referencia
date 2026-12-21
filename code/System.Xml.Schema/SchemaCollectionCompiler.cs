// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 198382-198588

internal sealed class SchemaCollectionCompiler : BaseProcessor // TypeDefIndex: 2261
{
	// Fields
	private bool compileContentModel; // 0x40
	private XmlSchemaObjectTable examplars; // 0x48
	private Stack complexTypeStack; // 0x50
	private XmlSchema schema; // 0x58

	// Methods

	// RVA: 0x160E018 Offset: 0x160E018 VA: 0x160E018
	public void .ctor(XmlNameTable nameTable, ValidationEventHandler eventHandler) { }

	// RVA: 0x160E0BC Offset: 0x160E0BC VA: 0x160E0BC
	public bool Execute(XmlSchema schema, SchemaInfo schemaInfo, bool compileContentModel) { }

	// RVA: 0x160E12C Offset: 0x160E12C VA: 0x160E12C
	private void Prepare() { }

	// RVA: 0x160E504 Offset: 0x160E504 VA: 0x160E504
	private void Cleanup() { }

	// RVA: 0x1612370 Offset: 0x1612370 VA: 0x1612370
	internal static void Cleanup(XmlSchema schema) { }

	// RVA: 0x160F24C Offset: 0x160F24C VA: 0x160F24C
	private void Compile() { }

	// RVA: 0x1610FAC Offset: 0x1610FAC VA: 0x1610FAC
	private void Output(SchemaInfo schemaInfo) { }

	// RVA: 0x1612334 Offset: 0x1612334 VA: 0x1612334
	private static void CleanupAttribute(XmlSchemaAttribute attribute) { }

	// RVA: 0x1611E74 Offset: 0x1611E74 VA: 0x1611E74
	private static void CleanupAttributeGroup(XmlSchemaAttributeGroup attributeGroup) { }

	// RVA: 0x1611EBC Offset: 0x1611EBC VA: 0x1611EBC
	private static void CleanupComplexType(XmlSchemaComplexType complexType) { }

	// RVA: 0x16121AC Offset: 0x16121AC VA: 0x16121AC
	private static void CleanupSimpleType(XmlSchemaSimpleType simpleType) { }

	// RVA: 0x16121C8 Offset: 0x16121C8 VA: 0x16121C8
	private static void CleanupElement(XmlSchemaElement element) { }

	// RVA: 0x1616744 Offset: 0x1616744 VA: 0x1616744
	private static void CleanupAttributes(XmlSchemaObjectCollection attributes) { }

	// RVA: 0x1611E44 Offset: 0x1611E44 VA: 0x1611E44
	private static void CleanupGroup(XmlSchemaGroup group) { }

	// RVA: 0x1616818 Offset: 0x1616818 VA: 0x1616818
	private static void CleanupParticle(XmlSchemaParticle particle) { }

	// RVA: 0x1612938 Offset: 0x1612938 VA: 0x1612938
	private void CompileSubstitutionGroup(XmlSchemaSubstitutionGroupV1Compat substitutionGroup) { }

	// RVA: 0x161657C Offset: 0x161657C VA: 0x161657C
	private void CheckSubstitutionGroup(XmlSchemaSubstitutionGroup substitutionGroup) { }

	// RVA: 0x1612DA4 Offset: 0x1612DA4 VA: 0x1612DA4
	private void CompileGroup(XmlSchemaGroup group) { }

	// RVA: 0x16140DC Offset: 0x16140DC VA: 0x16140DC
	private void CompileSimpleType(XmlSchemaSimpleType simpleType) { }

	// RVA: 0x1616D24 Offset: 0x1616D24 VA: 0x1616D24
	private XmlSchemaSimpleType[] CompileBaseMemberTypes(XmlSchemaSimpleType simpleType) { }

	// RVA: 0x1617094 Offset: 0x1617094 VA: 0x1617094
	private void CheckUnionType(XmlSchemaSimpleType unionMember, ArrayList memberTypeDefinitions, XmlSchemaSimpleType parentType) { }

	// RVA: 0x1613538 Offset: 0x1613538 VA: 0x1613538
	private void CompileComplexType(XmlSchemaComplexType complexType) { }

	// RVA: 0x16171B4 Offset: 0x16171B4 VA: 0x16171B4
	private void CompileSimpleContentExtension(XmlSchemaComplexType complexType, XmlSchemaSimpleContentExtension simpleExtension) { }

	// RVA: 0x16173DC Offset: 0x16173DC VA: 0x16173DC
	private void CompileSimpleContentRestriction(XmlSchemaComplexType complexType, XmlSchemaSimpleContentRestriction simpleRestriction) { }

	// RVA: 0x16177E0 Offset: 0x16177E0 VA: 0x16177E0
	private void CompileComplexContentExtension(XmlSchemaComplexType complexType, XmlSchemaComplexContent complexContent, XmlSchemaComplexContentExtension complexExtension) { }

	// RVA: 0x1617B84 Offset: 0x1617B84 VA: 0x1617B84
	private void CompileComplexContentRestriction(XmlSchemaComplexType complexType, XmlSchemaComplexContent complexContent, XmlSchemaComplexContentRestriction complexRestriction) { }

	// RVA: 0x161642C Offset: 0x161642C VA: 0x161642C
	private void CheckParticleDerivation(XmlSchemaComplexType complexType) { }

	// RVA: 0x16191A8 Offset: 0x16191A8 VA: 0x16191A8
	private XmlSchemaParticle CompileContentTypeParticle(XmlSchemaParticle particle, bool substitution) { }

	// RVA: 0x1616978 Offset: 0x1616978 VA: 0x1616978
	private XmlSchemaParticle CannonicalizeParticle(XmlSchemaParticle particle, bool root, bool substitution) { }

	// RVA: 0x161A410 Offset: 0x161A410 VA: 0x161A410
	private XmlSchemaParticle CannonicalizeElement(XmlSchemaElement element, bool substitution) { }

	// RVA: 0x161A55C Offset: 0x161A55C VA: 0x161A55C
	private XmlSchemaParticle CannonicalizeGroupRef(XmlSchemaGroupRef groupRef, bool root, bool substitution) { }

	// RVA: 0x161AAB4 Offset: 0x161AAB4 VA: 0x161AAB4
	private XmlSchemaParticle CannonicalizeAll(XmlSchemaAll all, bool root, bool substitution) { }

	// RVA: 0x161AF5C Offset: 0x161AF5C VA: 0x161AF5C
	private XmlSchemaParticle CannonicalizeChoice(XmlSchemaChoice choice, bool root, bool substitution) { }

	// RVA: 0x161B4A4 Offset: 0x161B4A4 VA: 0x161B4A4
	private XmlSchemaParticle CannonicalizeSequence(XmlSchemaSequence sequence, bool root, bool substitution) { }

	// RVA: 0x1619E78 Offset: 0x1619E78 VA: 0x1619E78
	private bool IsValidRestriction(XmlSchemaParticle derivedParticle, XmlSchemaParticle baseParticle) { }

	// RVA: 0x161BA38 Offset: 0x161BA38 VA: 0x161BA38
	private bool IsElementFromElement(XmlSchemaElement derivedElement, XmlSchemaElement baseElement) { }

	// RVA: 0x161BB68 Offset: 0x161BB68 VA: 0x161BB68
	private bool IsElementFromAny(XmlSchemaElement derivedElement, XmlSchemaAny baseAny) { }

	// RVA: 0x161BBD4 Offset: 0x161BBD4 VA: 0x161BBD4
	private bool IsAnyFromAny(XmlSchemaAny derivedAny, XmlSchemaAny baseAny) { }

	// RVA: 0x161BC20 Offset: 0x161BC20 VA: 0x161BC20
	private bool IsGroupBaseFromAny(XmlSchemaGroupBase derivedGroupBase, XmlSchemaAny baseAny) { }

	// RVA: 0x161BE08 Offset: 0x161BE08 VA: 0x161BE08
	private bool IsElementFromGroupBase(XmlSchemaElement derivedElement, XmlSchemaGroupBase baseGroupBase, bool skipEmptableOnly) { }

	// RVA: 0x161C150 Offset: 0x161C150 VA: 0x161C150
	private bool IsGroupBaseFromGroupBase(XmlSchemaGroupBase derivedGroupBase, XmlSchemaGroupBase baseGroupBase, bool skipEmptableOnly) { }

	// RVA: 0x161C3CC Offset: 0x161C3CC VA: 0x161C3CC
	private bool IsSequenceFromAll(XmlSchemaSequence derivedSequence, XmlSchemaAll baseAll) { }

	// RVA: 0x161C6D4 Offset: 0x161C6D4 VA: 0x161C6D4
	private bool IsSequenceFromChoice(XmlSchemaSequence derivedSequence, XmlSchemaChoice baseChoice) { }

	// RVA: 0x161D2B8 Offset: 0x161D2B8 VA: 0x161D2B8
	private void CalculateSequenceRange(XmlSchemaSequence sequence, out Decimal minOccurs, out Decimal maxOccurs) { }

	// RVA: 0x161C8AC Offset: 0x161C8AC VA: 0x161C8AC
	private bool IsValidOccurrenceRangeRestriction(XmlSchemaParticle derivedParticle, XmlSchemaParticle baseParticle) { }

	// RVA: 0x161D0B4 Offset: 0x161D0B4 VA: 0x161D0B4
	private bool IsValidOccurrenceRangeRestriction(Decimal minOccurs, Decimal maxOccurs, Decimal baseMinOccurs, Decimal baseMaxOccurs) { }

	// RVA: 0x161D1B4 Offset: 0x161D1B4 VA: 0x161D1B4
	private int GetMappingParticle(XmlSchemaParticle particle, XmlSchemaObjectCollection collection) { }

	// RVA: 0x161B984 Offset: 0x161B984 VA: 0x161B984
	private bool IsParticleEmptiable(XmlSchemaParticle particle) { }

	// RVA: 0x161C8F4 Offset: 0x161C8F4 VA: 0x161C8F4
	private void CalculateEffectiveTotalRange(XmlSchemaParticle particle, out Decimal minOccurs, out Decimal maxOccurs) { }

	// RVA: 0x161D678 Offset: 0x161D678 VA: 0x161D678
	private void PushComplexType(XmlSchemaComplexType complexType) { }

	// RVA: 0x1619314 Offset: 0x1619314 VA: 0x1619314
	private XmlSchemaContentType GetSchemaContentType(XmlSchemaComplexType complexType, XmlSchemaComplexContent complexContent, XmlSchemaParticle particle) { }

	// RVA: 0x1612E7C Offset: 0x1612E7C VA: 0x1612E7C
	private void CompileAttributeGroup(XmlSchemaAttributeGroup attributeGroup) { }

	// RVA: 0x1617E30 Offset: 0x1617E30 VA: 0x1617E30
	private void CompileLocalAttributes(XmlSchemaComplexType baseType, XmlSchemaComplexType derivedType, XmlSchemaObjectCollection attributes, XmlSchemaAnyAttribute anyAttribute, XmlSchemaDerivationMethod derivedBy) { }

	// RVA: 0x161D738 Offset: 0x161D738 VA: 0x161D738
	private XmlSchemaAnyAttribute CompileAnyAttributeUnion(XmlSchemaAnyAttribute a, XmlSchemaAnyAttribute b) { }

	// RVA: 0x161D69C Offset: 0x161D69C VA: 0x161D69C
	private XmlSchemaAnyAttribute CompileAnyAttributeIntersection(XmlSchemaAnyAttribute a, XmlSchemaAnyAttribute b) { }

	// RVA: 0x16154F0 Offset: 0x16154F0 VA: 0x16154F0
	private void CompileAttribute(XmlSchemaAttribute xa) { }

	// RVA: 0x1615DD4 Offset: 0x1615DD4 VA: 0x1615DD4
	private void CompileIdentityConstraint(XmlSchemaIdentityConstraint xi) { }

	// RVA: 0x16148E4 Offset: 0x16148E4 VA: 0x16148E4
	private void CompileElement(XmlSchemaElement xe) { }

	// RVA: 0x1619390 Offset: 0x1619390 VA: 0x1619390
	private ContentValidator CompileComplexContent(XmlSchemaComplexType complexType) { }

	// RVA: 0x161D7D4 Offset: 0x161D7D4 VA: 0x161D7D4
	private void BuildParticleContentModel(ParticleContentValidator contentValidator, XmlSchemaParticle particle) { }

	// RVA: 0x161DCC0 Offset: 0x161DCC0 VA: 0x161DCC0
	private void CompileParticleElements(XmlSchemaComplexType complexType, XmlSchemaParticle particle) { }

	// RVA: 0x1616354 Offset: 0x1616354 VA: 0x1616354
	private void CompileCompexTypeElements(XmlSchemaComplexType complexType) { }

	// RVA: 0x1616BB4 Offset: 0x1616BB4 VA: 0x1616BB4
	private XmlSchemaSimpleType GetSimpleType(XmlQualifiedName name) { }

	// RVA: 0x1619DB4 Offset: 0x1619DB4 VA: 0x1619DB4
	private XmlSchemaComplexType GetComplexType(XmlQualifiedName name) { }

	// RVA: 0x1619C5C Offset: 0x1619C5C VA: 0x1619C5C
	private XmlSchemaType GetAnySchemaType(XmlQualifiedName name) { }
}

// Namespace: System.Xml.Schema
