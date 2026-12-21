// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 172979-173043

internal class Axis : AstNode // TypeDefIndex: 1699
{
	// Fields
	private Axis.AxisType axisType; // 0x10
	private AstNode input; // 0x18
	private string prefix; // 0x20
	private string name; // 0x28
	private XPathNodeType nodeType; // 0x30
	protected bool abbrAxis; // 0x34
	private string urn; // 0x38

	// Properties
	public override AstNode.AstType Type { get; }
	public override XPathResultType ReturnType { get; }
	public AstNode Input { get; set; }
	public string Prefix { get; }
	public string Name { get; }
	public XPathNodeType NodeType { get; }
	public Axis.AxisType TypeOfAxis { get; }
	public bool AbbrAxis { get; }
	public string Urn { get; set; }

	// Methods

	// RVA: 0x24EABB4 Offset: 0x24EABB4 VA: 0x24EABB4
	public void .ctor(Axis.AxisType axisType, AstNode input, string prefix, string name, XPathNodeType nodetype) { }

	// RVA: 0x24EAC54 Offset: 0x24EAC54 VA: 0x24EAC54
	public void .ctor(Axis.AxisType axisType, AstNode input) { }

	// RVA: 0x24EACD8 Offset: 0x24EACD8 VA: 0x24EACD8 Slot: 4
	public override AstNode.AstType get_Type() { }

	// RVA: 0x24EACE0 Offset: 0x24EACE0 VA: 0x24EACE0 Slot: 5
	public override XPathResultType get_ReturnType() { }

	// RVA: 0x24EACE8 Offset: 0x24EACE8 VA: 0x24EACE8
	public AstNode get_Input() { }

	// RVA: 0x24EACF0 Offset: 0x24EACF0 VA: 0x24EACF0
	public void set_Input(AstNode value) { }

	// RVA: 0x24EACF8 Offset: 0x24EACF8 VA: 0x24EACF8
	public string get_Prefix() { }

	// RVA: 0x24EAD00 Offset: 0x24EAD00 VA: 0x24EAD00
	public string get_Name() { }

	// RVA: 0x24EAD08 Offset: 0x24EAD08 VA: 0x24EAD08
	public XPathNodeType get_NodeType() { }

	// RVA: 0x24EAD10 Offset: 0x24EAD10 VA: 0x24EAD10
	public Axis.AxisType get_TypeOfAxis() { }

	// RVA: 0x24EAD18 Offset: 0x24EAD18 VA: 0x24EAD18
	public bool get_AbbrAxis() { }

	// RVA: 0x24EAD20 Offset: 0x24EAD20 VA: 0x24EAD20
	public string get_Urn() { }

	// RVA: 0x24EAD28 Offset: 0x24EAD28 VA: 0x24EAD28
	public void set_Urn(string value) { }
}

// Namespace: 
