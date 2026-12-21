// namespace: System.Xml
// kind: class
// source: dump.cs lines 185306-185380

public class XmlDeclaration : XmlLinkedNode // TypeDefIndex: 1937
{
	// Fields
	private string version; // 0x20
	private string encoding; // 0x28
	private string standalone; // 0x30

	// Properties
	public string Version { get; set; }
	public string Encoding { get; set; }
	public string Standalone { get; set; }
	public override string Value { get; set; }
	public override string InnerText { get; set; }
	public override string Name { get; }
	public override string LocalName { get; }
	public override XmlNodeType NodeType { get; }

	// Methods

	// RVA: 0x1C34A60 Offset: 0x1C34A60 VA: 0x1C34A60
	protected internal void .ctor(string version, string encoding, string standalone, XmlDocument doc) { }

	// RVA: 0x1C34E50 Offset: 0x1C34E50 VA: 0x1C34E50
	public string get_Version() { }

	// RVA: 0x1C34E58 Offset: 0x1C34E58 VA: 0x1C34E58
	internal void set_Version(string value) { }

	// RVA: 0x1C34E60 Offset: 0x1C34E60 VA: 0x1C34E60
	public string get_Encoding() { }

	// RVA: 0x1C34C9C Offset: 0x1C34C9C VA: 0x1C34C9C
	public void set_Encoding(string value) { }

	// RVA: 0x1C34E68 Offset: 0x1C34E68 VA: 0x1C34E68
	public string get_Standalone() { }

	// RVA: 0x1C34D14 Offset: 0x1C34D14 VA: 0x1C34D14
	public void set_Standalone(string value) { }

	// RVA: 0x1C34E70 Offset: 0x1C34E70 VA: 0x1C34E70 Slot: 9
	public override string get_Value() { }

	// RVA: 0x1C34E80 Offset: 0x1C34E80 VA: 0x1C34E80 Slot: 10
	public override void set_Value(string value) { }

	// RVA: 0x1C34E90 Offset: 0x1C34E90 VA: 0x1C34E90 Slot: 40
	public override string get_InnerText() { }

	// RVA: 0x1C34FDC Offset: 0x1C34FDC VA: 0x1C34FDC Slot: 41
	public override void set_InnerText(string value) { }

	// RVA: 0x1C35350 Offset: 0x1C35350 VA: 0x1C35350 Slot: 8
	public override string get_Name() { }

	// RVA: 0x1C35398 Offset: 0x1C35398 VA: 0x1C35398 Slot: 38
	public override string get_LocalName() { }

	// RVA: 0x1C353A4 Offset: 0x1C353A4 VA: 0x1C353A4 Slot: 11
	public override XmlNodeType get_NodeType() { }

	// RVA: 0x1C353AC Offset: 0x1C353AC VA: 0x1C353AC Slot: 33
	public override XmlNode CloneNode(bool deep) { }

	// RVA: 0x1C353F4 Offset: 0x1C353F4 VA: 0x1C353F4 Slot: 45
	public override void WriteTo(XmlWriter w) { }

	// RVA: 0x1C35464 Offset: 0x1C35464 VA: 0x1C35464 Slot: 46
	public override void WriteContentTo(XmlWriter w) { }

	// RVA: 0x1C34C10 Offset: 0x1C34C10 VA: 0x1C34C10
	private bool IsValidXmlVersion(string ver) { }
}

// Namespace: System.Xml
