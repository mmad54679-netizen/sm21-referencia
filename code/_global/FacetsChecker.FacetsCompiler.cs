// namespace: (global)
// kind: struct
// source: dump.cs lines 197316-197407

private struct FacetsChecker.FacetsCompiler // TypeDefIndex: 2235
{
	// Fields
	private DatatypeImplementation datatype; // 0x0
	private RestrictionFacets derivedRestriction; // 0x8
	private RestrictionFlags baseFlags; // 0x10
	private RestrictionFlags baseFixedFlags; // 0x14
	private RestrictionFlags validRestrictionFlags; // 0x18
	private XmlSchemaDatatype nonNegativeInt; // 0x20
	private XmlSchemaDatatype builtInType; // 0x28
	private XmlTypeCode builtInEnum; // 0x30
	private bool firstPattern; // 0x34
	private StringBuilder regStr; // 0x38
	private XmlSchemaPatternFacet pattern_facet; // 0x40
	private static readonly FacetsChecker.FacetsCompiler.Map[] c_map; // 0x0

	// Methods

	// RVA: 0xF4BA38 Offset: 0xF4BA38 VA: 0xF4BA38
	public void .ctor(DatatypeImplementation baseDatatype, RestrictionFacets restriction) { }

	// RVA: 0xF4BA40 Offset: 0xF4BA40 VA: 0xF4BA40
	internal void CompileLengthFacet(XmlSchemaFacet facet) { }

	// RVA: 0xF4BA48 Offset: 0xF4BA48 VA: 0xF4BA48
	internal void CompileMinLengthFacet(XmlSchemaFacet facet) { }

	// RVA: 0xF4BA50 Offset: 0xF4BA50 VA: 0xF4BA50
	internal void CompileMaxLengthFacet(XmlSchemaFacet facet) { }

	// RVA: 0xF4BA58 Offset: 0xF4BA58 VA: 0xF4BA58
	internal void CompilePatternFacet(XmlSchemaPatternFacet facet) { }

	// RVA: 0xF4BA60 Offset: 0xF4BA60 VA: 0xF4BA60
	internal void CompileEnumerationFacet(XmlSchemaFacet facet, IXmlNamespaceResolver nsmgr, XmlNameTable nameTable) { }

	// RVA: 0xF4BA68 Offset: 0xF4BA68 VA: 0xF4BA68
	internal void CompileWhitespaceFacet(XmlSchemaFacet facet) { }

	// RVA: 0xF4BA70 Offset: 0xF4BA70 VA: 0xF4BA70
	internal void CompileMaxInclusiveFacet(XmlSchemaFacet facet) { }

	// RVA: 0xF4BA78 Offset: 0xF4BA78 VA: 0xF4BA78
	internal void CompileMaxExclusiveFacet(XmlSchemaFacet facet) { }

	// RVA: 0xF4BA80 Offset: 0xF4BA80 VA: 0xF4BA80
	internal void CompileMinInclusiveFacet(XmlSchemaFacet facet) { }

	// RVA: 0xF4BA88 Offset: 0xF4BA88 VA: 0xF4BA88
	internal void CompileMinExclusiveFacet(XmlSchemaFacet facet) { }

	// RVA: 0xF4BA90 Offset: 0xF4BA90 VA: 0xF4BA90
	internal void CompileTotalDigitsFacet(XmlSchemaFacet facet) { }

	// RVA: 0xF4BA98 Offset: 0xF4BA98 VA: 0xF4BA98
	internal void CompileFractionDigitsFacet(XmlSchemaFacet facet) { }

	// RVA: 0xF4BAA0 Offset: 0xF4BAA0 VA: 0xF4BAA0
	internal void FinishFacetCompile() { }

	// RVA: 0xF4BAA8 Offset: 0xF4BAA8 VA: 0xF4BAA8
	private void CheckValue(object value, XmlSchemaFacet facet) { }

	// RVA: 0xF4BAB0 Offset: 0xF4BAB0 VA: 0xF4BAB0
	internal void CompileFacetCombinations() { }

	// RVA: 0xF4BAB8 Offset: 0xF4BAB8 VA: 0xF4BAB8
	private void CopyFacetsFromBaseType() { }

	// RVA: 0xF4BAC0 Offset: 0xF4BAC0 VA: 0xF4BAC0
	private object ParseFacetValue(XmlSchemaDatatype datatype, XmlSchemaFacet facet, string code, IXmlNamespaceResolver nsmgr, XmlNameTable nameTable) { }

	// RVA: 0x207124C Offset: 0x207124C VA: 0x207124C
	private static string Preprocess(string pattern) { }

	// RVA: 0xF4BAC4 Offset: 0xF4BAC4 VA: 0xF4BAC4
	private void CheckProhibitedFlag(XmlSchemaFacet facet, RestrictionFlags flag, string errorCode) { }

	// RVA: 0xF4BACC Offset: 0xF4BACC VA: 0xF4BACC
	private void CheckDupFlag(XmlSchemaFacet facet, RestrictionFlags flag, string errorCode) { }

	// RVA: 0xF4BAD4 Offset: 0xF4BAD4 VA: 0xF4BAD4
	private void SetFlag(XmlSchemaFacet facet, RestrictionFlags flag) { }

	// RVA: 0xF4BADC Offset: 0xF4BADC VA: 0xF4BADC
	private void SetFlag(RestrictionFlags flag) { }

	// RVA: 0x20717A4 Offset: 0x20717A4 VA: 0x20717A4
	private static void .cctor() { }
}

// Namespace: 
