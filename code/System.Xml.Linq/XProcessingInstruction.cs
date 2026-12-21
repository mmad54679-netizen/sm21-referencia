// namespace: System.Xml.Linq
// kind: class
// source: dump.cs lines 337864-337902

public class XProcessingInstruction : XNode // TypeDefIndex: 5633
{
	// Fields
	internal string target; // 0x28
	internal string data; // 0x30

	// Properties
	public string Data { get; }
	public override XmlNodeType NodeType { get; }
	public string Target { get; }

	// Methods

	// RVA: 0x2B278FC Offset: 0x2B278FC VA: 0x2B278FC
	public void .ctor(string target, string data) { }

	// RVA: 0x2B2C410 Offset: 0x2B2C410 VA: 0x2B2C410
	public void .ctor(XProcessingInstruction other) { }

	// RVA: 0x2B2C4B8 Offset: 0x2B2C4B8 VA: 0x2B2C4B8
	public string get_Data() { }

	// RVA: 0x2B2C4C0 Offset: 0x2B2C4C0 VA: 0x2B2C4C0 Slot: 7
	public override XmlNodeType get_NodeType() { }

	// RVA: 0x2B2C4C8 Offset: 0x2B2C4C8 VA: 0x2B2C4C8
	public string get_Target() { }

	// RVA: 0x2B2C4D0 Offset: 0x2B2C4D0 VA: 0x2B2C4D0 Slot: 8
	public override void WriteTo(XmlWriter writer) { }

	// RVA: 0x2B2C570 Offset: 0x2B2C570 VA: 0x2B2C570 Slot: 10
	internal override XNode CloneNode() { }

	// RVA: 0x2B2C2FC Offset: 0x2B2C2FC VA: 0x2B2C2FC
	private static void ValidateName(string name) { }
}

// Namespace: System.Xml.Linq
