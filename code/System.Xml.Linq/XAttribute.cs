// namespace: System.Xml.Linq
// kind: class
// source: dump.cs lines 337988-338031

public class XAttribute : XObject // TypeDefIndex: 5636
{
	// Fields
	internal XAttribute next; // 0x20
	internal XName name; // 0x28
	internal string value; // 0x30

	// Properties
	public bool IsNamespaceDeclaration { get; }
	public XName Name { get; }
	public override XmlNodeType NodeType { get; }
	public string Value { get; }

	// Methods

	// RVA: 0x2B247EC Offset: 0x2B247EC VA: 0x2B247EC
	public void .ctor(XName name, object value) { }

	// RVA: 0x2B24EC0 Offset: 0x2B24EC0 VA: 0x2B24EC0
	public void .ctor(XAttribute other) { }

	// RVA: 0x2B23804 Offset: 0x2B23804 VA: 0x2B23804
	public bool get_IsNamespaceDeclaration() { }

	// RVA: 0x2B24F68 Offset: 0x2B24F68 VA: 0x2B24F68
	public XName get_Name() { }

	// RVA: 0x2B24F70 Offset: 0x2B24F70 VA: 0x2B24F70 Slot: 7
	public override XmlNodeType get_NodeType() { }

	// RVA: 0x2B24F78 Offset: 0x2B24F78 VA: 0x2B24F78
	public string get_Value() { }

	// RVA: 0x2B24F80 Offset: 0x2B24F80 VA: 0x2B24F80 Slot: 3
	public override string ToString() { }

	// RVA: 0x2B252AC Offset: 0x2B252AC VA: 0x2B252AC
	internal string GetPrefixOfNamespace(XNamespace ns) { }

	// RVA: 0x2B24CB0 Offset: 0x2B24CB0 VA: 0x2B24CB0
	private static void ValidateAttribute(XName name, string value) { }
}

// Namespace: System.Xml.Linq
