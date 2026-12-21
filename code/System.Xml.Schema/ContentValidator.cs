// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 194652-194717

internal class ContentValidator // TypeDefIndex: 2156
{
	// Fields
	private XmlSchemaContentType contentType; // 0x10
	private bool isOpen; // 0x14
	private bool isEmptiable; // 0x15
	public static readonly ContentValidator Empty; // 0x0
	public static readonly ContentValidator TextOnly; // 0x8
	public static readonly ContentValidator Mixed; // 0x10
	public static readonly ContentValidator Any; // 0x18

	// Properties
	public XmlSchemaContentType ContentType { get; }
	public bool PreserveWhitespace { get; }
	public virtual bool IsEmptiable { get; }
	public bool IsOpen { get; set; }

	// Methods

	// RVA: 0x205A6D8 Offset: 0x205A6D8 VA: 0x205A6D8
	public void .ctor(XmlSchemaContentType contentType) { }

	// RVA: 0x205A70C Offset: 0x205A70C VA: 0x205A70C
	protected void .ctor(XmlSchemaContentType contentType, bool isOpen, bool isEmptiable) { }

	// RVA: 0x205A758 Offset: 0x205A758 VA: 0x205A758
	public XmlSchemaContentType get_ContentType() { }

	// RVA: 0x205A760 Offset: 0x205A760 VA: 0x205A760
	public bool get_PreserveWhitespace() { }

	// RVA: 0x205A77C Offset: 0x205A77C VA: 0x205A77C Slot: 4
	public virtual bool get_IsEmptiable() { }

	// RVA: 0x205A784 Offset: 0x205A784 VA: 0x205A784
	public bool get_IsOpen() { }

	// RVA: 0x205A7A8 Offset: 0x205A7A8 VA: 0x205A7A8
	public void set_IsOpen(bool value) { }

	// RVA: 0x205A7B4 Offset: 0x205A7B4 VA: 0x205A7B4 Slot: 5
	public virtual void InitValidation(ValidationState context) { }

	// RVA: 0x205A7B8 Offset: 0x205A7B8 VA: 0x205A7B8 Slot: 6
	public virtual object ValidateElement(XmlQualifiedName name, ValidationState context, out int errorCode) { }

	// RVA: 0x205A7E8 Offset: 0x205A7E8 VA: 0x205A7E8 Slot: 7
	public virtual bool CompleteValidation(ValidationState context) { }

	// RVA: 0x205A7F0 Offset: 0x205A7F0 VA: 0x205A7F0 Slot: 8
	public virtual ArrayList ExpectedElements(ValidationState context, bool isRequiredOnly) { }

	// RVA: 0x205A7F8 Offset: 0x205A7F8 VA: 0x205A7F8 Slot: 9
	public virtual ArrayList ExpectedParticles(ValidationState context, bool isRequiredOnly, XmlSchemaSet schemaSet) { }

	// RVA: 0x205A800 Offset: 0x205A800 VA: 0x205A800
	public static void AddParticleToExpected(XmlSchemaParticle p, XmlSchemaSet schemaSet, ArrayList particles) { }

	// RVA: 0x205A880 Offset: 0x205A880 VA: 0x205A880
	public static void AddParticleToExpected(XmlSchemaParticle p, XmlSchemaSet schemaSet, ArrayList particles, bool global) { }

	// RVA: 0x205AAB0 Offset: 0x205AAB0 VA: 0x205AAB0
	private static void .cctor() { }
}

// Namespace: System.Xml.Schema
