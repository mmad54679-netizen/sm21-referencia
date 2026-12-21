// namespace: Newtonsoft.Json.Converters
// kind: class
// source: dump.cs lines 389209-389264

internal class XObjectWrapper : IXmlNode // TypeDefIndex: 7012
{
	// Fields
	private readonly XObject _xmlObject; // 0x10

	// Properties
	public object WrappedNode { get; }
	public virtual XmlNodeType NodeType { get; }
	public virtual string LocalName { get; }
	[NullableAttribute] // RVA: 0xE22670 Offset: 0xE22670 VA: 0xE22670
	public virtual List<IXmlNode> ChildNodes { get; }
	[NullableAttribute] // RVA: 0xE22684 Offset: 0xE22684 VA: 0xE22684
	public virtual List<IXmlNode> Attributes { get; }
	public virtual IXmlNode ParentNode { get; }
	public virtual string Value { get; }
	public virtual string NamespaceUri { get; }

	// Methods

	// RVA: 0x1A48A08 Offset: 0x1A48A08 VA: 0x1A48A08
	public void .ctor(XObject xmlObject) { }

	// RVA: 0x1A4AA80 Offset: 0x1A4AA80 VA: 0x1A4AA80 Slot: 12
	public object get_WrappedNode() { }

	// RVA: 0x1A4AA88 Offset: 0x1A4AA88 VA: 0x1A4AA88 Slot: 13
	public virtual XmlNodeType get_NodeType() { }

	// RVA: 0x1A4AAA0 Offset: 0x1A4AAA0 VA: 0x1A4AAA0 Slot: 14
	public virtual string get_LocalName() { }

	[NullableContextAttribute] // RVA: 0xE1D7E4 Offset: 0xE1D7E4 VA: 0xE1D7E4
	// RVA: 0x1A4AAA8 Offset: 0x1A4AAA8 VA: 0x1A4AAA8 Slot: 15
	public virtual List<IXmlNode> get_ChildNodes() { }

	[NullableContextAttribute] // RVA: 0xE1D7F8 Offset: 0xE1D7F8 VA: 0xE1D7F8
	// RVA: 0x1A4AB10 Offset: 0x1A4AB10 VA: 0x1A4AB10 Slot: 16
	public virtual List<IXmlNode> get_Attributes() { }

	// RVA: 0x1A4AB78 Offset: 0x1A4AB78 VA: 0x1A4AB78 Slot: 17
	public virtual IXmlNode get_ParentNode() { }

	// RVA: 0x1A4AB80 Offset: 0x1A4AB80 VA: 0x1A4AB80 Slot: 18
	public virtual string get_Value() { }

	[NullableContextAttribute] // RVA: 0xE1D80C Offset: 0xE1D80C VA: 0xE1D80C
	// RVA: 0x1A4AB88 Offset: 0x1A4AB88 VA: 0x1A4AB88 Slot: 19
	public virtual IXmlNode AppendChild(IXmlNode newChild) { }

	// RVA: 0x1A4ABE8 Offset: 0x1A4ABE8 VA: 0x1A4ABE8 Slot: 20
	public virtual string get_NamespaceUri() { }
}

// Namespace: Newtonsoft.Json.Converters
[NullableAttribute] // RVA: 0xE156DC Offset: 0xE156DC VA: 0xE156DC
[NullableContextAttribute] // RVA: 0xE156DC Offset: 0xE156DC VA: 0xE156DC
