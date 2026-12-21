// namespace: System.Xml.Linq
// kind: class
// source: dump.cs lines 337768-337832

public class XDocument : XContainer // TypeDefIndex: 5631
{
	// Fields
	private XDeclaration declaration; // 0x30

	// Properties
	public XDeclaration Declaration { get; set; }
	public override XmlNodeType NodeType { get; }
	public XElement Root { get; }

	// Methods

	// RVA: 0x2B29048 Offset: 0x2B29048 VA: 0x2B29048
	public void .ctor() { }

	// RVA: 0x2B29050 Offset: 0x2B29050 VA: 0x2B29050
	public void .ctor(XDocument other) { }

	// RVA: 0x2B290D8 Offset: 0x2B290D8 VA: 0x2B290D8
	public XDeclaration get_Declaration() { }

	// RVA: 0x2B290E0 Offset: 0x2B290E0 VA: 0x2B290E0
	public void set_Declaration(XDeclaration value) { }

	// RVA: 0x2B290E8 Offset: 0x2B290E8 VA: 0x2B290E8 Slot: 7
	public override XmlNodeType get_NodeType() { }

	// RVA: 0x2B290F0 Offset: 0x2B290F0 VA: 0x2B290F0
	public XElement get_Root() { }

	// RVA: 0x2B29140 Offset: 0x2B29140 VA: 0x2B29140 Slot: 8
	public override void WriteTo(XmlWriter writer) { }

	// RVA: 0x2B29264 Offset: 0x2B29264 VA: 0x2B29264 Slot: 11
	internal override void AddAttribute(XAttribute a) { }

	// RVA: 0x2B292E0 Offset: 0x2B292E0 VA: 0x2B292E0 Slot: 12
	internal override void AddAttributeSkipNotify(XAttribute a) { }

	// RVA: 0x2B2935C Offset: 0x2B2935C VA: 0x2B2935C Slot: 10
	internal override XNode CloneNode() { }

	// RVA: -1 Offset: -1
	private T GetFirstNode<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x17233C0 Offset: 0x17233C0 VA: 0x17233C0
	|-XDocument.GetFirstNode<object>
	|-XDocument.GetFirstNode<XElement>
	*/

	// RVA: 0x2B293BC Offset: 0x2B293BC VA: 0x2B293BC
	internal static bool IsWhitespace(string s) { }

	// RVA: 0x2B2944C Offset: 0x2B2944C VA: 0x2B2944C Slot: 13
	internal override void ValidateNode(XNode node, XNode previous) { }

	// RVA: 0x2B29658 Offset: 0x2B29658 VA: 0x2B29658
	private void ValidateDocument(XNode previous, XmlNodeType allowBefore, XmlNodeType allowAfter) { }

	// RVA: 0x2B29794 Offset: 0x2B29794 VA: 0x2B29794 Slot: 14
	internal override void ValidateString(string s) { }
}

// Namespace: System.Xml.Linq
