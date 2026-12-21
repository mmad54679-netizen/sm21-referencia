// namespace: Newtonsoft.Json.Converters
// kind: class
// source: dump.cs lines 389168-389208

internal class XContainerWrapper : XObjectWrapper // TypeDefIndex: 7011
{
	// Fields
	[NullableAttribute] // RVA: 0xE1A264 Offset: 0xE1A264 VA: 0xE1A264
	private List<IXmlNode> _childNodes; // 0x18

	// Properties
	private XContainer Container { get; }
	public override List<IXmlNode> ChildNodes { get; }
	protected virtual bool HasChildNodes { get; }
	[NullableAttribute] // RVA: 0xE2265C Offset: 0xE2265C VA: 0xE2265C
	public override IXmlNode ParentNode { get; }

	// Methods

	// RVA: 0x1A48E68 Offset: 0x1A48E68 VA: 0x1A48E68
	private XContainer get_Container() { }

	// RVA: 0x1A48EE8 Offset: 0x1A48EE8 VA: 0x1A48EE8
	public void .ctor(XContainer container) { }

	// RVA: 0x1A48F14 Offset: 0x1A48F14 VA: 0x1A48F14 Slot: 15
	public override List<IXmlNode> get_ChildNodes() { }

	// RVA: 0x1A49228 Offset: 0x1A49228 VA: 0x1A49228 Slot: 21
	protected virtual bool get_HasChildNodes() { }

	[NullableContextAttribute] // RVA: 0xE1D7D0 Offset: 0xE1D7D0 VA: 0xE1D7D0
	// RVA: 0x1A49254 Offset: 0x1A49254 VA: 0x1A49254 Slot: 17
	public override IXmlNode get_ParentNode() { }

	// RVA: 0x1A48AF8 Offset: 0x1A48AF8 VA: 0x1A48AF8
	internal static IXmlNode WrapNode(XObject node) { }

	// RVA: 0x1A49384 Offset: 0x1A49384 VA: 0x1A49384 Slot: 19
	public override IXmlNode AppendChild(IXmlNode newChild) { }
}

// Namespace: Newtonsoft.Json.Converters
[NullableAttribute] // RVA: 0xE1569C Offset: 0xE1569C VA: 0xE1569C
[NullableContextAttribute] // RVA: 0xE1569C Offset: 0xE1569C VA: 0xE1569C
