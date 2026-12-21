// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 194878-194910

internal sealed class RangeContentValidator : ContentValidator // TypeDefIndex: 2161
{
	// Fields
	private BitSet firstpos; // 0x18
	private BitSet[] followpos; // 0x20
	private BitSet positionsWithRangeTerminals; // 0x28
	private SymbolsDictionary symbols; // 0x30
	private Positions positions; // 0x38
	private int minMaxNodesCount; // 0x40
	private int endMarkerPos; // 0x44

	// Methods

	// RVA: 0x1602FD0 Offset: 0x1602FD0 VA: 0x1602FD0
	internal void .ctor(BitSet firstpos, BitSet[] followpos, SymbolsDictionary symbols, Positions positions, int endMarkerPos, XmlSchemaContentType contentType, bool isEmptiable, BitSet positionsWithRangeTerminals, int minmaxNodesCount) { }

	// RVA: 0x160CD18 Offset: 0x160CD18 VA: 0x160CD18 Slot: 5
	public override void InitValidation(ValidationState context) { }

	// RVA: 0x160CE44 Offset: 0x160CE44 VA: 0x160CE44 Slot: 6
	public override object ValidateElement(XmlQualifiedName name, ValidationState context, out int errorCode) { }

	// RVA: 0x160D668 Offset: 0x160D668 VA: 0x160D668 Slot: 7
	public override bool CompleteValidation(ValidationState context) { }

	// RVA: 0x160D680 Offset: 0x160D680 VA: 0x160D680 Slot: 8
	public override ArrayList ExpectedElements(ValidationState context, bool isRequiredOnly) { }

	// RVA: 0x160D8EC Offset: 0x160D8EC VA: 0x160D8EC Slot: 9
	public override ArrayList ExpectedParticles(ValidationState context, bool isRequiredOnly, XmlSchemaSet schemaSet) { }
}

// Namespace: System.Xml.Schema
