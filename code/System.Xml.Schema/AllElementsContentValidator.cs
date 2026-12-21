// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 194911-194949

internal sealed class AllElementsContentValidator : ContentValidator // TypeDefIndex: 2162
{
	// Fields
	private Hashtable elements; // 0x18
	private object[] particles; // 0x20
	private BitSet isRequired; // 0x28
	private int countRequired; // 0x30

	// Properties
	public override bool IsEmptiable { get; }

	// Methods

	// RVA: 0x194DD9C Offset: 0x194DD9C VA: 0x194DD9C
	public void .ctor(XmlSchemaContentType contentType, int size, bool isEmptiable) { }

	// RVA: 0x194DF04 Offset: 0x194DF04 VA: 0x194DF04
	public bool AddElement(XmlQualifiedName name, object particle, bool isEmptiable) { }

	// RVA: 0x194E0D0 Offset: 0x194E0D0 VA: 0x194E0D0 Slot: 4
	public override bool get_IsEmptiable() { }

	// RVA: 0x194E0F0 Offset: 0x194E0F0 VA: 0x194E0F0 Slot: 5
	public override void InitValidation(ValidationState context) { }

	// RVA: 0x194E18C Offset: 0x194E18C VA: 0x194E18C Slot: 6
	public override object ValidateElement(XmlQualifiedName name, ValidationState context, out int errorCode) { }

	// RVA: 0x194E2E4 Offset: 0x194E2E4 VA: 0x194E2E4 Slot: 7
	public override bool CompleteValidation(ValidationState context) { }

	// RVA: 0x194E340 Offset: 0x194E340 VA: 0x194E340 Slot: 8
	public override ArrayList ExpectedElements(ValidationState context, bool isRequiredOnly) { }

	// RVA: 0x194E6C0 Offset: 0x194E6C0 VA: 0x194E6C0 Slot: 9
	public override ArrayList ExpectedParticles(ValidationState context, bool isRequiredOnly, XmlSchemaSet schemaSet) { }
}

// Namespace: System.Xml.Schema
