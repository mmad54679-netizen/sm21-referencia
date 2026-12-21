// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 173065-173131

internal abstract class BaseAxisQuery : Query // TypeDefIndex: 1701
{
	// Fields
	internal Query qyInput; // 0x18
	private bool nameTest; // 0x20
	private string name; // 0x28
	private string prefix; // 0x30
	private string nsUri; // 0x38
	private XPathNodeType typeTest; // 0x40
	protected XPathNavigator currentNode; // 0x48
	protected int position; // 0x50

	// Properties
	protected string Name { get; }
	protected string Namespace { get; }
	protected bool NameTest { get; }
	protected XPathNodeType TypeTest { get; }
	public override int CurrentPosition { get; }
	public override XPathNavigator Current { get; }
	public override XPathResultType StaticType { get; }

	// Methods

	// RVA: 0x24EAD30 Offset: 0x24EAD30 VA: 0x24EAD30
	protected void .ctor(Query qyInput) { }

	// RVA: 0x24EA8C0 Offset: 0x24EA8C0 VA: 0x24EA8C0
	protected void .ctor(Query qyInput, string name, string prefix, XPathNodeType typeTest) { }

	// RVA: 0x24EA9B8 Offset: 0x24EA9B8 VA: 0x24EA9B8
	protected void .ctor(BaseAxisQuery other) { }

	// RVA: 0x24EAA64 Offset: 0x24EAA64 VA: 0x24EAA64 Slot: 12
	public override void Reset() { }

	// RVA: 0x24EAEBC Offset: 0x24EAEBC VA: 0x24EAEBC Slot: 13
	public override void SetXsltContext(XsltContext context) { }

	// RVA: 0x24EAF1C Offset: 0x24EAF1C VA: 0x24EAF1C
	protected string get_Name() { }

	// RVA: 0x24EAF24 Offset: 0x24EAF24 VA: 0x24EAF24
	protected string get_Namespace() { }

	// RVA: 0x24EAF2C Offset: 0x24EAF2C VA: 0x24EAF2C
	protected bool get_NameTest() { }

	// RVA: 0x24EAF34 Offset: 0x24EAF34 VA: 0x24EAF34
	protected XPathNodeType get_TypeTest() { }

	// RVA: 0x24EAF3C Offset: 0x24EAF3C VA: 0x24EAF3C Slot: 9
	public override int get_CurrentPosition() { }

	// RVA: 0x24EAF44 Offset: 0x24EAF44 VA: 0x24EAF44 Slot: 8
	public override XPathNavigator get_Current() { }

	// RVA: 0x24EAF4C Offset: 0x24EAF4C VA: 0x24EAF4C Slot: 18
	public virtual bool matches(XPathNavigator e) { }

	// RVA: 0x24EB06C Offset: 0x24EB06C VA: 0x24EB06C Slot: 14
	public override object Evaluate(XPathNodeIterator nodeIterator) { }

	// RVA: 0x24EB0D4 Offset: 0x24EB0D4 VA: 0x24EB0D4 Slot: 16
	public override XPathResultType get_StaticType() { }
}

// Namespace: MS.Internal.Xml.XPath
