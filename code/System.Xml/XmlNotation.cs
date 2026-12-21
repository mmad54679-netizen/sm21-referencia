// namespace: System.Xml
// kind: class
// source: dump.cs lines 187358-187402

public class XmlNotation : XmlNode // TypeDefIndex: 1960
{
	// Fields
	private string publicId; // 0x18
	private string systemId; // 0x20
	private string name; // 0x28

	// Properties
	public override string Name { get; }
	public override string LocalName { get; }
	public override XmlNodeType NodeType { get; }
	public override bool IsReadOnly { get; }
	public override string InnerXml { set; }

	// Methods

	// RVA: 0x1E7850C Offset: 0x1E7850C VA: 0x1E7850C
	internal void .ctor(string name, string publicId, string systemId, XmlDocument doc) { }

	// RVA: 0x1E78580 Offset: 0x1E78580 VA: 0x1E78580 Slot: 8
	public override string get_Name() { }

	// RVA: 0x1E78588 Offset: 0x1E78588 VA: 0x1E78588 Slot: 38
	public override string get_LocalName() { }

	// RVA: 0x1E78590 Offset: 0x1E78590 VA: 0x1E78590 Slot: 11
	public override XmlNodeType get_NodeType() { }

	// RVA: 0x1E78598 Offset: 0x1E78598 VA: 0x1E78598 Slot: 33
	public override XmlNode CloneNode(bool deep) { }

	// RVA: 0x1E78618 Offset: 0x1E78618 VA: 0x1E78618 Slot: 39
	public override bool get_IsReadOnly() { }

	// RVA: 0x1E78620 Offset: 0x1E78620 VA: 0x1E78620 Slot: 42
	public override void set_InnerXml(string value) { }

	// RVA: 0x1E786A0 Offset: 0x1E786A0 VA: 0x1E786A0 Slot: 45
	public override void WriteTo(XmlWriter w) { }

	// RVA: 0x1E786A4 Offset: 0x1E786A4 VA: 0x1E786A4 Slot: 46
	public override void WriteContentTo(XmlWriter w) { }
}

// Namespace: System.Xml
