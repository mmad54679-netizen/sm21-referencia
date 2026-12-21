// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 197486-197506

internal class DurationFacetsChecker : FacetsChecker // TypeDefIndex: 2239
{
	// Methods

	// RVA: 0x206DCEC Offset: 0x206DCEC VA: 0x206DCEC Slot: 5
	internal override Exception CheckValueFacets(object value, XmlSchemaDatatype datatype) { }

	// RVA: 0x206DE00 Offset: 0x206DE00 VA: 0x206DE00 Slot: 15
	internal override Exception CheckValueFacets(TimeSpan value, XmlSchemaDatatype datatype) { }

	// RVA: 0x206E260 Offset: 0x206E260 VA: 0x206E260 Slot: 17
	internal override bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype) { }

	// RVA: 0x206E13C Offset: 0x206E13C VA: 0x206E13C
	private bool MatchEnumeration(TimeSpan value, ArrayList enumeration) { }

	// RVA: 0x205DAF8 Offset: 0x205DAF8 VA: 0x205DAF8
	public void .ctor() { }
}

// Namespace: System.Xml.Schema
