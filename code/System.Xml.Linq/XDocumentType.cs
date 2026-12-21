// namespace: System.Xml.Linq
// kind: class
// source: dump.cs lines 337937-337987

public class XDocumentType : XNode // TypeDefIndex: 5635
{
	// Fields
	private string name; // 0x28
	private string publicId; // 0x30
	private string systemId; // 0x38
	private string internalSubset; // 0x40
	private IDtdInfo dtdInfo; // 0x48

	// Properties
	public string InternalSubset { get; }
	public string Name { get; }
	public override XmlNodeType NodeType { get; }
	public string PublicId { get; }
	public string SystemId { get; }

	// Methods

	// RVA: 0x2B2982C Offset: 0x2B2982C VA: 0x2B2982C
	public void .ctor(string name, string publicId, string systemId, string internalSubset) { }

	// RVA: 0x2B298CC Offset: 0x2B298CC VA: 0x2B298CC
	public void .ctor(XDocumentType other) { }

	// RVA: 0x2B279A4 Offset: 0x2B279A4 VA: 0x2B279A4
	internal void .ctor(string name, string publicId, string systemId, string internalSubset, IDtdInfo dtdInfo) { }

	// RVA: 0x2B2998C Offset: 0x2B2998C VA: 0x2B2998C
	public string get_InternalSubset() { }

	// RVA: 0x2B29994 Offset: 0x2B29994 VA: 0x2B29994
	public string get_Name() { }

	// RVA: 0x2B2999C Offset: 0x2B2999C VA: 0x2B2999C Slot: 7
	public override XmlNodeType get_NodeType() { }

	// RVA: 0x2B299A4 Offset: 0x2B299A4 VA: 0x2B299A4
	public string get_PublicId() { }

	// RVA: 0x2B299AC Offset: 0x2B299AC VA: 0x2B299AC
	public string get_SystemId() { }

	// RVA: 0x2B299B4 Offset: 0x2B299B4 VA: 0x2B299B4 Slot: 8
	public override void WriteTo(XmlWriter writer) { }

	// RVA: 0x2B29A54 Offset: 0x2B29A54 VA: 0x2B29A54 Slot: 10
	internal override XNode CloneNode() { }
}

// Namespace: System.Xml.Linq
[TypeDescriptionProviderAttribute] // RVA: 0xDFB930 Offset: 0xDFB930 VA: 0xDFB930
