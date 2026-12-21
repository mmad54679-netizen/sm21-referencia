// namespace: Newtonsoft.Json.Converters
// kind: class
// source: dump.cs lines 388974-389011

internal class XDocumentTypeWrapper : XObjectWrapper, IXmlDocumentType, IXmlNode // TypeDefIndex: 7006
{
	// Fields
	private readonly XDocumentType _documentType; // 0x18

	// Properties
	public string Name { get; }
	public string System { get; }
	public string Public { get; }
	public string InternalSubset { get; }
	[NullableAttribute] // RVA: 0xE225F8 Offset: 0xE225F8 VA: 0xE225F8
	public override string LocalName { get; }

	// Methods

	// RVA: 0x1A49358 Offset: 0x1A49358 VA: 0x1A49358
	public void .ctor(XDocumentType documentType) { }

	// RVA: 0x1A494FC Offset: 0x1A494FC VA: 0x1A494FC Slot: 21
	public string get_Name() { }

	// RVA: 0x1A49518 Offset: 0x1A49518 VA: 0x1A49518 Slot: 22
	public string get_System() { }

	// RVA: 0x1A49534 Offset: 0x1A49534 VA: 0x1A49534 Slot: 23
	public string get_Public() { }

	// RVA: 0x1A49550 Offset: 0x1A49550 VA: 0x1A49550 Slot: 24
	public string get_InternalSubset() { }

	[NullableContextAttribute] // RVA: 0xE1D708 Offset: 0xE1D708 VA: 0xE1D708
	// RVA: 0x1A4956C Offset: 0x1A4956C VA: 0x1A4956C Slot: 14
	public override string get_LocalName() { }
}

// Namespace: Newtonsoft.Json.Converters
[NullableContextAttribute] // RVA: 0xE1555C Offset: 0xE1555C VA: 0xE1555C
[NullableAttribute] // RVA: 0xE1555C Offset: 0xE1555C VA: 0xE1555C
