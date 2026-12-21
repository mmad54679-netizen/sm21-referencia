// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 197528-197563

internal class StringFacetsChecker : FacetsChecker // TypeDefIndex: 2241
{
	// Fields
	private static Regex languagePattern; // 0x0

	// Properties
	private static Regex LanguagePattern { get; }

	// Methods

	// RVA: 0x1912118 Offset: 0x1912118 VA: 0x1912118
	private static Regex get_LanguagePattern() { }

	// RVA: 0x19121B8 Offset: 0x19121B8 VA: 0x19121B8 Slot: 5
	internal override Exception CheckValueFacets(object value, XmlSchemaDatatype datatype) { }

	// RVA: 0x1912414 Offset: 0x1912414 VA: 0x1912414 Slot: 13
	internal override Exception CheckValueFacets(string value, XmlSchemaDatatype datatype) { }

	// RVA: 0x1912224 Offset: 0x1912224 VA: 0x1912224
	internal Exception CheckValueFacets(string value, XmlSchemaDatatype datatype, bool verifyUri) { }

	// RVA: 0x1912840 Offset: 0x1912840 VA: 0x1912840 Slot: 17
	internal override bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype) { }

	// RVA: 0x1912670 Offset: 0x1912670 VA: 0x1912670
	private bool MatchEnumeration(string value, ArrayList enumeration, XmlSchemaDatatype datatype) { }

	// RVA: 0x191241C Offset: 0x191241C VA: 0x191241C
	private Exception CheckBuiltInFacets(string s, XmlTypeCode typeCode, bool verifyUri) { }

	// RVA: 0x19128A8 Offset: 0x19128A8 VA: 0x19128A8
	public void .ctor() { }
}

// Namespace: System.Xml.Schema
