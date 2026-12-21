// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 197421-197461

internal class Numeric10FacetsChecker : FacetsChecker // TypeDefIndex: 2237
{
	// Fields
	private static readonly char[] signs; // 0x0
	private Decimal maxValue; // 0x10
	private Decimal minValue; // 0x20

	// Methods

	// RVA: 0x15FF078 Offset: 0x15FF078 VA: 0x15FF078
	internal void .ctor(Decimal minVal, Decimal maxVal) { }

	// RVA: 0x15FF0C4 Offset: 0x15FF0C4 VA: 0x15FF0C4 Slot: 5
	internal override Exception CheckValueFacets(object value, XmlSchemaDatatype datatype) { }

	// RVA: 0x15FF140 Offset: 0x15FF140 VA: 0x15FF140 Slot: 6
	internal override Exception CheckValueFacets(Decimal value, XmlSchemaDatatype datatype) { }

	// RVA: 0x15FFA24 Offset: 0x15FFA24 VA: 0x15FFA24 Slot: 7
	internal override Exception CheckValueFacets(long value, XmlSchemaDatatype datatype) { }

	// RVA: 0x15FFAC0 Offset: 0x15FFAC0 VA: 0x15FFAC0 Slot: 8
	internal override Exception CheckValueFacets(int value, XmlSchemaDatatype datatype) { }

	// RVA: 0x15FFB5C Offset: 0x15FFB5C VA: 0x15FFB5C Slot: 9
	internal override Exception CheckValueFacets(short value, XmlSchemaDatatype datatype) { }

	// RVA: 0x15FFBF8 Offset: 0x15FFBF8 VA: 0x15FFBF8 Slot: 17
	internal override bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype) { }

	// RVA: 0x15FF678 Offset: 0x15FF678 VA: 0x15FF678
	internal bool MatchEnumeration(Decimal value, ArrayList enumeration, XmlValueConverter valueConverter) { }

	// RVA: 0x15FF7A8 Offset: 0x15FF7A8 VA: 0x15FF7A8
	internal Exception CheckTotalAndFractionDigits(Decimal value, int totalDigits, int fractionDigits, bool checkTotal, bool checkFraction) { }

	// RVA: 0x15FFC80 Offset: 0x15FFC80 VA: 0x15FFC80
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
