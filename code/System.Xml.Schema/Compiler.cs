// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 199657-199902

internal sealed class Compiler : BaseProcessor // TypeDefIndex: 2274
{
	// Fields
	private string restrictionErrorMsg; // 0x40
	private XmlSchemaObjectTable attributes; // 0x48
	private XmlSchemaObjectTable attributeGroups; // 0x50
	private XmlSchemaObjectTable elements; // 0x58
	private XmlSchemaObjectTable schemaTypes; // 0x60
	private XmlSchemaObjectTable groups; // 0x68
	private XmlSchemaObjectTable notations; // 0x70
	private XmlSchemaObjectTable examplars; // 0x78
	private XmlSchemaObjectTable identityConstraints; // 0x80
	private Stack complexTypeStack; // 0x88
	private Hashtable schemasToCompile; // 0x90
	private Hashtable importedSchemas; // 0x98
	private XmlSchema schemaForSchema; // 0xA0

	// Methods

	// RVA: 0x1953578 Offset: 0x1953578 VA: 0x1953578
	public void .ctor(XmlNameTable nameTable, ValidationEventHandler eventHandler, XmlSchema schemaForSchema, XmlSchemaCompilationSettings compilationSettings) { }

	// RVA: 0x195371C Offset: 0x195371C VA: 0x195371C
	public bool Execute(XmlSchemaSet schemaSet, SchemaInfo schemaCompiledInfo) { }

	// RVA: 0x19563F0 Offset: 0x19563F0 VA: 0x19563F0
	internal void Prepare(XmlSchema schema, bool cleanup) { }

	// RVA: 0x1957FA4 Offset: 0x1957FA4 VA: 0x1957FA4
	private void UpdateSForSSimpleTypes() { }

	// RVA: 0x19554A8 Offset: 0x19554A8 VA: 0x19554A8
	private void Output(SchemaInfo schemaInfo) { }

	// RVA: 0x1958110 Offset: 0x1958110 VA: 0x1958110
	internal void ImportAllCompiledSchemas(XmlSchemaSet schemaSet) { }

	// RVA: 0x1953794 Offset: 0x1953794 VA: 0x1953794
	internal bool Compile() { }

	// RVA: 0x1957A14 Offset: 0x1957A14 VA: 0x1957A14
	private void CleanupAttribute(XmlSchemaAttribute attribute) { }

	// RVA: 0x1957A88 Offset: 0x1957A88 VA: 0x1957A88
	private void CleanupAttributeGroup(XmlSchemaAttributeGroup attributeGroup) { }

	// RVA: 0x1957AE0 Offset: 0x1957AE0 VA: 0x1957AE0
	private void CleanupComplexType(XmlSchemaComplexType complexType) { }

	// RVA: 0x1957ED8 Offset: 0x1957ED8 VA: 0x1957ED8
	private void CleanupSimpleType(XmlSchemaSimpleType simpleType) { }

	// RVA: 0x1957898 Offset: 0x1957898 VA: 0x1957898
	private void CleanupElement(XmlSchemaElement element) { }

	// RVA: 0x195C5E4 Offset: 0x195C5E4 VA: 0x195C5E4
	private void CleanupAttributes(XmlSchemaObjectCollection attributes) { }

	// RVA: 0x1957A48 Offset: 0x1957A48 VA: 0x1957A48
	private void CleanupGroup(XmlSchemaGroup group) { }

	// RVA: 0x195C6C4 Offset: 0x195C6C4 VA: 0x195C6C4
	private void CleanupParticle(XmlSchemaParticle particle) { }

	// RVA: 0x195B79C Offset: 0x195B79C VA: 0x195B79C
	private void ProcessSubstitutionGroups() { }

	// RVA: 0x195C85C Offset: 0x195C85C VA: 0x195C85C
	private void CompileSubstitutionGroup(XmlSchemaSubstitutionGroup substitutionGroup) { }

	// RVA: 0x195C49C Offset: 0x195C49C VA: 0x195C49C
	private void RecursivelyCheckRedefinedGroups(XmlSchemaGroup redefinedGroup, XmlSchemaGroup baseGroup) { }

	// RVA: 0x195C55C Offset: 0x195C55C VA: 0x195C55C
	private void RecursivelyCheckRedefinedAttributeGroups(XmlSchemaAttributeGroup attributeGroup, XmlSchemaAttributeGroup baseAttributeGroup) { }

	// RVA: 0x1958220 Offset: 0x1958220 VA: 0x1958220
	private void CompileGroup(XmlSchemaGroup group) { }

	// RVA: 0x1959490 Offset: 0x1959490 VA: 0x1959490
	private void CompileSimpleType(XmlSchemaSimpleType simpleType) { }

	// RVA: 0x195DAA8 Offset: 0x195DAA8 VA: 0x195DAA8
	private XmlSchemaSimpleType[] CompileBaseMemberTypes(XmlSchemaSimpleType simpleType) { }

	// RVA: 0x195DE14 Offset: 0x195DE14 VA: 0x195DE14
	private void CheckUnionType(XmlSchemaSimpleType unionMember, ArrayList memberTypeDefinitions, XmlSchemaSimpleType parentType) { }

	// RVA: 0x1958AD4 Offset: 0x1958AD4 VA: 0x1958AD4
	private void CompileComplexType(XmlSchemaComplexType complexType) { }

	// RVA: 0x195DF30 Offset: 0x195DF30 VA: 0x195DF30
	private void CompileSimpleContentExtension(XmlSchemaComplexType complexType, XmlSchemaSimpleContentExtension simpleExtension) { }

	// RVA: 0x195E14C Offset: 0x195E14C VA: 0x195E14C
	private void CompileSimpleContentRestriction(XmlSchemaComplexType complexType, XmlSchemaSimpleContentRestriction simpleRestriction) { }

	// RVA: 0x195E540 Offset: 0x195E540 VA: 0x195E540
	private void CompileComplexContentExtension(XmlSchemaComplexType complexType, XmlSchemaComplexContent complexContent, XmlSchemaComplexContentExtension complexExtension) { }

	// RVA: 0x195E890 Offset: 0x195E890 VA: 0x195E890
	private void CompileComplexContentRestriction(XmlSchemaComplexType complexType, XmlSchemaComplexContent complexContent, XmlSchemaComplexContentRestriction complexRestriction) { }

	// RVA: 0x195BF3C Offset: 0x195BF3C VA: 0x195BF3C
	private void CheckParticleDerivation(XmlSchemaComplexType complexType) { }

	// RVA: 0x195D080 Offset: 0x195D080 VA: 0x195D080
	private void CheckParticleDerivation(XmlSchemaParticle derivedParticle, XmlSchemaParticle baseParticle) { }

	// RVA: 0x195FEB4 Offset: 0x195FEB4 VA: 0x195FEB4
	private XmlSchemaParticle CompileContentTypeParticle(XmlSchemaParticle particle) { }

	// RVA: 0x195CD18 Offset: 0x195CD18 VA: 0x195CD18
	private XmlSchemaParticle CannonicalizeParticle(XmlSchemaParticle particle, bool root) { }

	// RVA: 0x19629BC Offset: 0x19629BC VA: 0x19629BC
	private XmlSchemaParticle CannonicalizeElement(XmlSchemaElement element) { }

	// RVA: 0x19617F8 Offset: 0x19617F8 VA: 0x19617F8
	private XmlSchemaParticle CannonicalizeGroupRef(XmlSchemaGroupRef groupRef, bool root) { }

	// RVA: 0x1961D0C Offset: 0x1961D0C VA: 0x1961D0C
	private XmlSchemaParticle CannonicalizeAll(XmlSchemaAll all, bool root) { }

	// RVA: 0x1961F88 Offset: 0x1961F88 VA: 0x1961F88
	private XmlSchemaParticle CannonicalizeChoice(XmlSchemaChoice choice, bool root) { }

	// RVA: 0x19624C8 Offset: 0x19624C8 VA: 0x19624C8
	private XmlSchemaParticle CannonicalizeSequence(XmlSchemaSequence sequence, bool root) { }

	// RVA: 0x1960B6C Offset: 0x1960B6C VA: 0x1960B6C
	private XmlSchemaParticle CannonicalizePointlessRoot(XmlSchemaParticle particle) { }

	// RVA: 0x1960E48 Offset: 0x1960E48 VA: 0x1960E48
	private bool IsValidRestriction(XmlSchemaParticle derivedParticle, XmlSchemaParticle baseParticle) { }

	// RVA: 0x1962CD4 Offset: 0x1962CD4 VA: 0x1962CD4
	private bool IsElementFromElement(XmlSchemaElement derivedElement, XmlSchemaElement baseElement) { }

	// RVA: 0x1962EDC Offset: 0x1962EDC VA: 0x1962EDC
	private bool IsElementFromAny(XmlSchemaElement derivedElement, XmlSchemaAny baseAny) { }

	// RVA: 0x1963064 Offset: 0x1963064 VA: 0x1963064
	private bool IsAnyFromAny(XmlSchemaAny derivedAny, XmlSchemaAny baseAny) { }

	// RVA: 0x1963140 Offset: 0x1963140 VA: 0x1963140
	private bool IsGroupBaseFromAny(XmlSchemaGroupBase derivedGroupBase, XmlSchemaAny baseAny) { }

	// RVA: 0x19634C8 Offset: 0x19634C8 VA: 0x19634C8
	private bool IsElementFromGroupBase(XmlSchemaElement derivedElement, XmlSchemaGroupBase baseGroupBase) { }

	// RVA: 0x1964250 Offset: 0x1964250 VA: 0x1964250
	private bool IsChoiceFromChoiceSubstGroup(XmlSchemaChoice derivedChoice, XmlSchemaChoice baseChoice) { }

	// RVA: 0x1963CA8 Offset: 0x1963CA8 VA: 0x1963CA8
	private bool IsGroupBaseFromGroupBase(XmlSchemaGroupBase derivedGroupBase, XmlSchemaGroupBase baseGroupBase, bool skipEmptableOnly) { }

	// RVA: 0x1963F58 Offset: 0x1963F58 VA: 0x1963F58
	private bool IsSequenceFromAll(XmlSchemaSequence derivedSequence, XmlSchemaAll baseAll) { }

	// RVA: 0x19643CC Offset: 0x19643CC VA: 0x19643CC
	private bool IsSequenceFromChoice(XmlSchemaSequence derivedSequence, XmlSchemaChoice baseChoice) { }

	// RVA: 0x19646E8 Offset: 0x19646E8 VA: 0x19646E8
	private bool IsValidOccurrenceRangeRestriction(XmlSchemaParticle derivedParticle, XmlSchemaParticle baseParticle) { }

	// RVA: 0x1964F6C Offset: 0x1964F6C VA: 0x1964F6C
	private bool IsValidOccurrenceRangeRestriction(Decimal minOccurs, Decimal maxOccurs, Decimal baseMinOccurs, Decimal baseMaxOccurs) { }

	// RVA: 0x196506C Offset: 0x196506C VA: 0x196506C
	private int GetMappingParticle(XmlSchemaParticle particle, XmlSchemaObjectCollection collection) { }

	// RVA: 0x1962C20 Offset: 0x1962C20 VA: 0x1962C20
	private bool IsParticleEmptiable(XmlSchemaParticle particle) { }

	// RVA: 0x1964894 Offset: 0x1964894 VA: 0x1964894
	private void CalculateEffectiveTotalRange(XmlSchemaParticle particle, out Decimal minOccurs, out Decimal maxOccurs) { }

	// RVA: 0x1965170 Offset: 0x1965170 VA: 0x1965170
	private void PushComplexType(XmlSchemaComplexType complexType) { }

	// RVA: 0x1960014 Offset: 0x1960014 VA: 0x1960014
	private XmlSchemaContentType GetSchemaContentType(XmlSchemaComplexType complexType, XmlSchemaComplexContent complexContent, XmlSchemaParticle particle) { }

	// RVA: 0x19582F0 Offset: 0x19582F0 VA: 0x19582F0
	private void CompileAttributeGroup(XmlSchemaAttributeGroup attributeGroup) { }

	// RVA: 0x195EAF0 Offset: 0x195EAF0 VA: 0x195EAF0
	private void CompileLocalAttributes(XmlSchemaComplexType baseType, XmlSchemaComplexType derivedType, XmlSchemaObjectCollection attributes, XmlSchemaAnyAttribute anyAttribute, XmlSchemaDerivationMethod derivedBy) { }

	// RVA: 0x195D14C Offset: 0x195D14C VA: 0x195D14C
	private void CheckAtrributeGroupRestriction(XmlSchemaAttributeGroup baseAttributeGroup, XmlSchemaAttributeGroup derivedAttributeGroup) { }

	// RVA: 0x19652C4 Offset: 0x19652C4 VA: 0x19652C4
	private bool IsProcessContentsRestricted(XmlSchemaComplexType baseType, XmlSchemaAnyAttribute derivedAttributeWildcard, XmlSchemaAnyAttribute baseAttributeWildcard) { }

	// RVA: 0x196522C Offset: 0x196522C VA: 0x196522C
	private XmlSchemaAnyAttribute CompileAnyAttributeUnion(XmlSchemaAnyAttribute a, XmlSchemaAnyAttribute b) { }

	// RVA: 0x1965194 Offset: 0x1965194 VA: 0x1965194
	private XmlSchemaAnyAttribute CompileAnyAttributeIntersection(XmlSchemaAnyAttribute a, XmlSchemaAnyAttribute b) { }

	// RVA: 0x195A9B8 Offset: 0x195A9B8 VA: 0x195A9B8
	private void CompileAttribute(XmlSchemaAttribute xa) { }

	// RVA: 0x19653C4 Offset: 0x19653C4 VA: 0x19653C4
	private void SetDefaultFixed(XmlSchemaAttribute xa, SchemaAttDef decl) { }

	// RVA: 0x195B130 Offset: 0x195B130 VA: 0x195B130
	private void CompileIdentityConstraint(XmlSchemaIdentityConstraint xi) { }

	// RVA: 0x1959CC4 Offset: 0x1959CC4 VA: 0x1959CC4
	private void CompileElement(XmlSchemaElement xe) { }

	// RVA: 0x1960090 Offset: 0x1960090 VA: 0x1960090
	private ContentValidator CompileComplexContent(XmlSchemaComplexType complexType) { }

	// RVA: 0x1965544 Offset: 0x1965544 VA: 0x1965544
	private bool BuildParticleContentModel(ParticleContentValidator contentValidator, XmlSchemaParticle particle) { }

	// RVA: 0x1965A34 Offset: 0x1965A34 VA: 0x1965A34
	private void CompileParticleElements(XmlSchemaComplexType complexType, XmlSchemaParticle particle) { }

	// RVA: 0x195CF08 Offset: 0x195CF08 VA: 0x195CF08
	private void CompileParticleElements(XmlSchemaParticle particle) { }

	// RVA: 0x195B698 Offset: 0x195B698 VA: 0x195B698
	private void CompileComplexTypeElements(XmlSchemaComplexType complexType) { }

	// RVA: 0x195D9C0 Offset: 0x195D9C0 VA: 0x195D9C0
	private XmlSchemaSimpleType GetSimpleType(XmlQualifiedName name) { }

	// RVA: 0x1960AB4 Offset: 0x1960AB4 VA: 0x1960AB4
	private XmlSchemaComplexType GetComplexType(XmlQualifiedName name) { }

	// RVA: 0x1960968 Offset: 0x1960968 VA: 0x1960968
	private XmlSchemaType GetAnySchemaType(XmlQualifiedName name) { }

	// RVA: 0x1962BB0 Offset: 0x1962BB0 VA: 0x1962BB0
	private void CopyPosition(XmlSchemaAnnotated to, XmlSchemaAnnotated from, bool copyParent) { }

	// RVA: 0x1964730 Offset: 0x1964730 VA: 0x1964730
	private bool IsFixedEqual(SchemaDeclBase baseDecl, SchemaDeclBase derivedDecl) { }
}

// Namespace: System.Xml.Schema
