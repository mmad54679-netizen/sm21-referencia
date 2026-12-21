// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 197253-197315

internal abstract class FacetsChecker // TypeDefIndex: 2234
{
	// Methods

	// RVA: 0x206E2E8 Offset: 0x206E2E8 VA: 0x206E2E8 Slot: 4
	internal virtual Exception CheckLexicalFacets(ref string parseString, XmlSchemaDatatype datatype) { }

	// RVA: 0x206E564 Offset: 0x206E564 VA: 0x206E564 Slot: 5
	internal virtual Exception CheckValueFacets(object value, XmlSchemaDatatype datatype) { }

	// RVA: 0x206E56C Offset: 0x206E56C VA: 0x206E56C Slot: 6
	internal virtual Exception CheckValueFacets(Decimal value, XmlSchemaDatatype datatype) { }

	// RVA: 0x206E574 Offset: 0x206E574 VA: 0x206E574 Slot: 7
	internal virtual Exception CheckValueFacets(long value, XmlSchemaDatatype datatype) { }

	// RVA: 0x206E57C Offset: 0x206E57C VA: 0x206E57C Slot: 8
	internal virtual Exception CheckValueFacets(int value, XmlSchemaDatatype datatype) { }

	// RVA: 0x206E584 Offset: 0x206E584 VA: 0x206E584 Slot: 9
	internal virtual Exception CheckValueFacets(short value, XmlSchemaDatatype datatype) { }

	// RVA: 0x206E58C Offset: 0x206E58C VA: 0x206E58C Slot: 10
	internal virtual Exception CheckValueFacets(DateTime value, XmlSchemaDatatype datatype) { }

	// RVA: 0x206E594 Offset: 0x206E594 VA: 0x206E594 Slot: 11
	internal virtual Exception CheckValueFacets(double value, XmlSchemaDatatype datatype) { }

	// RVA: 0x206E59C Offset: 0x206E59C VA: 0x206E59C Slot: 12
	internal virtual Exception CheckValueFacets(float value, XmlSchemaDatatype datatype) { }

	// RVA: 0x206E5A4 Offset: 0x206E5A4 VA: 0x206E5A4 Slot: 13
	internal virtual Exception CheckValueFacets(string value, XmlSchemaDatatype datatype) { }

	// RVA: 0x206E5AC Offset: 0x206E5AC VA: 0x206E5AC Slot: 14
	internal virtual Exception CheckValueFacets(byte[] value, XmlSchemaDatatype datatype) { }

	// RVA: 0x206E5B4 Offset: 0x206E5B4 VA: 0x206E5B4 Slot: 15
	internal virtual Exception CheckValueFacets(TimeSpan value, XmlSchemaDatatype datatype) { }

	// RVA: 0x206E5BC Offset: 0x206E5BC VA: 0x206E5BC Slot: 16
	internal virtual Exception CheckValueFacets(XmlQualifiedName value, XmlSchemaDatatype datatype) { }

	// RVA: 0x206E330 Offset: 0x206E330 VA: 0x206E330
	internal void CheckWhitespaceFacets(ref string s, XmlSchemaDatatype datatype) { }

	// RVA: 0x206E424 Offset: 0x206E424 VA: 0x206E424
	internal Exception CheckPatternFacets(RestrictionFacets restriction, string value) { }

	// RVA: 0x206E5C4 Offset: 0x206E5C4 VA: 0x206E5C4 Slot: 17
	internal virtual bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype) { }

	// RVA: 0x206E5CC Offset: 0x206E5CC VA: 0x206E5CC Slot: 18
	internal virtual RestrictionFacets ConstructRestriction(DatatypeImplementation datatype, XmlSchemaObjectCollection facets, XmlNameTable nameTable) { }

	// RVA: 0x207094C Offset: 0x207094C VA: 0x207094C
	internal static Decimal Power(int x, int y) { }

	// RVA: 0x206AFC0 Offset: 0x206AFC0 VA: 0x206AFC0
	protected void .ctor() { }
}

// Namespace: 
