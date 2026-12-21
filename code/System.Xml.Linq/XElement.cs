// namespace: System.Xml.Linq
// kind: class
// source: dump.cs lines 337526-337619

public class XElement : XContainer, IXmlSerializable // TypeDefIndex: 5624
{
	// Fields
	internal XName name; // 0x30
	internal XAttribute lastAttr; // 0x38

	// Properties
	public bool HasAttributes { get; }
	public bool IsEmpty { get; }
	public XName Name { get; }
	public override XmlNodeType NodeType { get; }
	public string Value { get; }

	// Methods

	// RVA: 0x2B27820 Offset: 0x2B27820 VA: 0x2B27820
	public void .ctor(XName name) { }

	// RVA: 0x2B29AB4 Offset: 0x2B29AB4 VA: 0x2B29AB4
	public void .ctor(XElement other) { }

	// RVA: 0x2B268F0 Offset: 0x2B268F0 VA: 0x2B268F0
	public void .ctor(XStreamingElement other) { }

	// RVA: 0x2B29B68 Offset: 0x2B29B68 VA: 0x2B29B68
	public bool get_HasAttributes() { }

	// RVA: 0x2B29B78 Offset: 0x2B29B78 VA: 0x2B29B78
	public bool get_IsEmpty() { }

	// RVA: 0x2B29B88 Offset: 0x2B29B88 VA: 0x2B29B88
	public XName get_Name() { }

	// RVA: 0x2B29B90 Offset: 0x2B29B90 VA: 0x2B29B90 Slot: 7
	public override XmlNodeType get_NodeType() { }

	// RVA: 0x2B29B98 Offset: 0x2B29B98 VA: 0x2B29B98
	public string get_Value() { }

	// RVA: 0x2B29C54 Offset: 0x2B29C54 VA: 0x2B29C54
	public XAttribute Attribute(XName name) { }

	// RVA: 0x2B29C90 Offset: 0x2B29C90 VA: 0x2B29C90
	public IEnumerable<XAttribute> Attributes() { }

	// RVA: 0x2B253BC Offset: 0x2B253BC VA: 0x2B253BC
	public string GetPrefixOfNamespace(XNamespace ns) { }

	// RVA: 0x2B29E2C Offset: 0x2B29E2C VA: 0x2B29E2C Slot: 8
	public override void WriteTo(XmlWriter writer) { }

	// RVA: 0x2B29EDC Offset: 0x2B29EDC VA: 0x2B29EDC Slot: 15
	private XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema() { }

	// RVA: 0x2B29EE4 Offset: 0x2B29EE4 VA: 0x2B29EE4 Slot: 16
	private void System.Xml.Serialization.IXmlSerializable.ReadXml(XmlReader reader) { }

	// RVA: 0x2B2A614 Offset: 0x2B2A614 VA: 0x2B2A614 Slot: 17
	private void System.Xml.Serialization.IXmlSerializable.WriteXml(XmlWriter writer) { }

	// RVA: 0x2B2A620 Offset: 0x2B2A620 VA: 0x2B2A620 Slot: 11
	internal override void AddAttribute(XAttribute a) { }

	// RVA: 0x2B2A84C Offset: 0x2B2A84C VA: 0x2B2A84C Slot: 12
	internal override void AddAttributeSkipNotify(XAttribute a) { }

	// RVA: 0x2B2A71C Offset: 0x2B2A71C VA: 0x2B2A71C
	internal void AppendAttribute(XAttribute a) { }

	// RVA: 0x2B278BC Offset: 0x2B278BC VA: 0x2B278BC
	internal void AppendAttributeSkipNotify(XAttribute a) { }

	// RVA: 0x2B2A948 Offset: 0x2B2A948 VA: 0x2B2A948 Slot: 10
	internal override XNode CloneNode() { }

	[IteratorStateMachineAttribute] // RVA: 0xDFBB74 Offset: 0xDFBB74 VA: 0xDFBB74
	// RVA: 0x2B29C98 Offset: 0x2B29C98 VA: 0x2B29C98
	private IEnumerable<XAttribute> GetAttributes(XName name) { }

	// RVA: 0x2B29D28 Offset: 0x2B29D28 VA: 0x2B29D28
	private string GetNamespaceOfPrefixInScope(string prefix, XElement outOfScope) { }

	// RVA: 0x2B2A0D4 Offset: 0x2B2A0D4 VA: 0x2B2A0D4
	private void ReadElementFrom(XmlReader r, LoadOptions o) { }

	// RVA: 0x2B287A0 Offset: 0x2B287A0 VA: 0x2B287A0
	internal void SetEndElementLineInfo(int lineNumber, int linePosition) { }

	// RVA: 0x2B2ABF8 Offset: 0x2B2ABF8 VA: 0x2B2ABF8 Slot: 13
	internal override void ValidateNode(XNode node, XNode previous) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDFB900 Offset: 0xDFB900 VA: 0xDFB900
