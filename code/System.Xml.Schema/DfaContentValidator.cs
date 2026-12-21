// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 194811-194838

internal sealed class DfaContentValidator : ContentValidator // TypeDefIndex: 2158
{
	// Fields
	private int[][] transitionTable; // 0x18
	private SymbolsDictionary symbols; // 0x20

	// Methods

	// RVA: 0x206AFC8 Offset: 0x206AFC8 VA: 0x206AFC8
	internal void .ctor(int[][] transitionTable, SymbolsDictionary symbols, XmlSchemaContentType contentType, bool isOpen, bool isEmptiable) { }

	// RVA: 0x206B078 Offset: 0x206B078 VA: 0x206B078 Slot: 5
	public override void InitValidation(ValidationState context) { }

	// RVA: 0x206B0F4 Offset: 0x206B0F4 VA: 0x206B0F4 Slot: 6
	public override object ValidateElement(XmlQualifiedName name, ValidationState context, out int errorCode) { }

	// RVA: 0x206B230 Offset: 0x206B230 VA: 0x206B230 Slot: 7
	public override bool CompleteValidation(ValidationState context) { }

	// RVA: 0x206B248 Offset: 0x206B248 VA: 0x206B248 Slot: 8
	public override ArrayList ExpectedElements(ValidationState context, bool isRequiredOnly) { }

	// RVA: 0x206B428 Offset: 0x206B428 VA: 0x206B428 Slot: 9
	public override ArrayList ExpectedParticles(ValidationState context, bool isRequiredOnly, XmlSchemaSet schemaSet) { }
}

// Namespace: System.Xml.Schema
