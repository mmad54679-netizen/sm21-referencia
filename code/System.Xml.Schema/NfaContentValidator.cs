// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 194839-194869

internal sealed class NfaContentValidator : ContentValidator // TypeDefIndex: 2159
{
	// Fields
	private BitSet firstpos; // 0x18
	private BitSet[] followpos; // 0x20
	private SymbolsDictionary symbols; // 0x28
	private Positions positions; // 0x30
	private int endMarkerPos; // 0x38

	// Methods

	// RVA: 0x15FE8A0 Offset: 0x15FE8A0 VA: 0x15FE8A0
	internal void .ctor(BitSet firstpos, BitSet[] followpos, SymbolsDictionary symbols, Positions positions, int endMarkerPos, XmlSchemaContentType contentType, bool isOpen, bool isEmptiable) { }

	// RVA: 0x15FE964 Offset: 0x15FE964 VA: 0x15FE964 Slot: 5
	public override void InitValidation(ValidationState context) { }

	// RVA: 0x15FEA70 Offset: 0x15FEA70 VA: 0x15FEA70 Slot: 6
	public override object ValidateElement(XmlQualifiedName name, ValidationState context, out int errorCode) { }

	// RVA: 0x15FECC4 Offset: 0x15FECC4 VA: 0x15FECC4 Slot: 7
	public override bool CompleteValidation(ValidationState context) { }

	// RVA: 0x15FED18 Offset: 0x15FED18 VA: 0x15FED18 Slot: 8
	public override ArrayList ExpectedElements(ValidationState context, bool isRequiredOnly) { }

	// RVA: 0x15FEF00 Offset: 0x15FEF00 VA: 0x15FEF00 Slot: 9
	public override ArrayList ExpectedParticles(ValidationState context, bool isRequiredOnly, XmlSchemaSet schemaSet) { }
}

// Namespace: System.Xml.Schema
