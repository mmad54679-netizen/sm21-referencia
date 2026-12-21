// namespace: Newtonsoft.Json.Converters
// kind: class
// source: dump.cs lines 388696-388767

internal class XmlNodeWrapper : IXmlNode // TypeDefIndex: 6999
{
	// Fields
	[NullableAttribute] // RVA: 0xE1A168 Offset: 0xE1A168 VA: 0xE1A168
	private readonly XmlNode _node; // 0x10
	[NullableAttribute] // RVA: 0xE1A17C Offset: 0xE1A17C VA: 0xE1A17C
	private List<IXmlNode> _childNodes; // 0x18
	[NullableAttribute] // RVA: 0xE1A1E8 Offset: 0xE1A1E8 VA: 0xE1A1E8
	private List<IXmlNode> _attributes; // 0x20

	// Properties
	public object WrappedNode { get; }
	public XmlNodeType NodeType { get; }
	public virtual string LocalName { get; }
	[NullableAttribute] // RVA: 0xE22594 Offset: 0xE22594 VA: 0xE22594
	public List<IXmlNode> ChildNodes { get; }
	[NullableAttribute] // RVA: 0xE225A8 Offset: 0xE225A8 VA: 0xE225A8
	public List<IXmlNode> Attributes { get; }
	private bool HasAttributes { get; }
	public IXmlNode ParentNode { get; }
	public string Value { get; set; }
	public string NamespaceUri { get; }

	// Methods

	[NullableContextAttribute] // RVA: 0xE1D61C Offset: 0xE1D61C VA: 0xE1D61C
	// RVA: 0x1A4ADD4 Offset: 0x1A4ADD4 VA: 0x1A4ADD4
	public void .ctor(XmlNode node) { }

	// RVA: 0x1A535EC Offset: 0x1A535EC VA: 0x1A535EC Slot: 12
	public object get_WrappedNode() { }

	// RVA: 0x1A535F4 Offset: 0x1A535F4 VA: 0x1A535F4 Slot: 4
	public XmlNodeType get_NodeType() { }

	// RVA: 0x1A53614 Offset: 0x1A53614 VA: 0x1A53614 Slot: 13
	public virtual string get_LocalName() { }

	[NullableContextAttribute] // RVA: 0xE1D630 Offset: 0xE1D630 VA: 0xE1D630
	// RVA: 0x1A53638 Offset: 0x1A53638 VA: 0x1A53638 Slot: 6
	public List<IXmlNode> get_ChildNodes() { }

	[NullableContextAttribute] // RVA: 0xE1D644 Offset: 0xE1D644 VA: 0xE1D644
	// RVA: 0x1A4D910 Offset: 0x1A4D910 VA: 0x1A4D910
	internal static IXmlNode WrapNode(XmlNode node) { }

	[NullableContextAttribute] // RVA: 0xE1D658 Offset: 0xE1D658 VA: 0xE1D658
	// RVA: 0x1A53970 Offset: 0x1A53970 VA: 0x1A53970 Slot: 7
	public List<IXmlNode> get_Attributes() { }

	// RVA: 0x1A53C98 Offset: 0x1A53C98 VA: 0x1A53C98
	private bool get_HasAttributes() { }

	// RVA: 0x1A53D50 Offset: 0x1A53D50 VA: 0x1A53D50 Slot: 8
	public IXmlNode get_ParentNode() { }

	// RVA: 0x1A53DF4 Offset: 0x1A53DF4 VA: 0x1A53DF4 Slot: 9
	public string get_Value() { }

	// RVA: 0x1A4B684 Offset: 0x1A4B684 VA: 0x1A4B684 Slot: 14
	public void set_Value(string value) { }

	[NullableContextAttribute] // RVA: 0xE1D66C Offset: 0xE1D66C VA: 0xE1D66C
	// RVA: 0x1A53E14 Offset: 0x1A53E14 VA: 0x1A53E14 Slot: 10
	public IXmlNode AppendChild(IXmlNode newChild) { }

	// RVA: 0x1A53EC8 Offset: 0x1A53EC8 VA: 0x1A53EC8 Slot: 11
	public string get_NamespaceUri() { }
}

// Namespace: Newtonsoft.Json.Converters
[NullableContextAttribute] // RVA: 0xE15478 Offset: 0xE15478 VA: 0xE15478
