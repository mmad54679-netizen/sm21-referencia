// namespace: System.Xml
// kind: class
// source: dump.cs lines 186088-186169

public class XmlEntity : XmlNode // TypeDefIndex: 1942
{
	// Fields
	private string publicId; // 0x18
	private string systemId; // 0x20
	private string notationName; // 0x28
	private string name; // 0x30
	private string unparsedReplacementStr; // 0x38
	private string baseURI; // 0x40
	private XmlLinkedNode lastChild; // 0x48
	private bool childrenFoliating; // 0x50

	// Properties
	public override bool IsReadOnly { get; }
	public override string Name { get; }
	public override string LocalName { get; }
	public override string InnerText { get; set; }
	internal override bool IsContainer { get; }
	internal override XmlLinkedNode LastNode { get; set; }
	public override XmlNodeType NodeType { get; }
	public string SystemId { get; }
	public override string InnerXml { set; }
	public override string BaseURI { get; }

	// Methods

	// RVA: 0x1C41CB0 Offset: 0x1C41CB0 VA: 0x1C41CB0
	internal void .ctor(string name, string strdata, string publicId, string systemId, string notationName, XmlDocument doc) { }

	// RVA: 0x1C41D40 Offset: 0x1C41D40 VA: 0x1C41D40 Slot: 33
	public override XmlNode CloneNode(bool deep) { }

	// RVA: 0x1C41DC0 Offset: 0x1C41DC0 VA: 0x1C41DC0 Slot: 39
	public override bool get_IsReadOnly() { }

	// RVA: 0x1C41DC8 Offset: 0x1C41DC8 VA: 0x1C41DC8 Slot: 8
	public override string get_Name() { }

	// RVA: 0x1C41DD0 Offset: 0x1C41DD0 VA: 0x1C41DD0 Slot: 38
	public override string get_LocalName() { }

	// RVA: 0x1C41DD8 Offset: 0x1C41DD8 VA: 0x1C41DD8 Slot: 40
	public override string get_InnerText() { }

	// RVA: 0x1C41DE0 Offset: 0x1C41DE0 VA: 0x1C41DE0 Slot: 41
	public override void set_InnerText(string value) { }

	// RVA: 0x1C41E60 Offset: 0x1C41E60 VA: 0x1C41E60 Slot: 20
	internal override bool get_IsContainer() { }

	// RVA: 0x1C41E68 Offset: 0x1C41E68 VA: 0x1C41E68 Slot: 21
	internal override XmlLinkedNode get_LastNode() { }

	// RVA: 0x1C41F4C Offset: 0x1C41F4C VA: 0x1C41F4C Slot: 22
	internal override void set_LastNode(XmlLinkedNode value) { }

	// RVA: 0x1C41F54 Offset: 0x1C41F54 VA: 0x1C41F54 Slot: 29
	internal override bool IsValidChildType(XmlNodeType type) { }

	// RVA: 0x1C41F90 Offset: 0x1C41F90 VA: 0x1C41F90 Slot: 11
	public override XmlNodeType get_NodeType() { }

	// RVA: 0x1C41F98 Offset: 0x1C41F98 VA: 0x1C41F98
	public string get_SystemId() { }

	// RVA: 0x1C41FA0 Offset: 0x1C41FA0 VA: 0x1C41FA0 Slot: 42
	public override void set_InnerXml(string value) { }

	// RVA: 0x1C42020 Offset: 0x1C42020 VA: 0x1C42020 Slot: 45
	public override void WriteTo(XmlWriter w) { }

	// RVA: 0x1C42024 Offset: 0x1C42024 VA: 0x1C42024 Slot: 46
	public override void WriteContentTo(XmlWriter w) { }

	// RVA: 0x1C42028 Offset: 0x1C42028 VA: 0x1C42028 Slot: 44
	public override string get_BaseURI() { }

	// RVA: 0x1C42030 Offset: 0x1C42030 VA: 0x1C42030
	internal void SetBaseURI(string inBaseURI) { }
}

// Namespace: System.Xml
