// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 173869-173919

internal class Function : AstNode // TypeDefIndex: 1723
{
	// Fields
	private Function.FunctionType functionType; // 0x10
	private ArrayList argumentList; // 0x18
	private string name; // 0x20
	private string prefix; // 0x28
	internal static XPathResultType[] ReturnTypes; // 0x0

	// Properties
	public override AstNode.AstType Type { get; }
	public override XPathResultType ReturnType { get; }
	public Function.FunctionType TypeOfFunction { get; }
	public ArrayList ArgumentList { get; }
	public string Prefix { get; }
	public string Name { get; }

	// Methods

	// RVA: 0x24EEE60 Offset: 0x24EEE60 VA: 0x24EEE60
	public void .ctor(Function.FunctionType ftype, ArrayList argumentList) { }

	// RVA: 0x24EEEE4 Offset: 0x24EEEE4 VA: 0x24EEEE4
	public void .ctor(string prefix, string name, ArrayList argumentList) { }

	// RVA: 0x24EEF7C Offset: 0x24EEF7C VA: 0x24EEF7C
	public void .ctor(Function.FunctionType ftype, AstNode arg) { }

	// RVA: 0x24EF018 Offset: 0x24EF018 VA: 0x24EF018 Slot: 4
	public override AstNode.AstType get_Type() { }

	// RVA: 0x24EF020 Offset: 0x24EF020 VA: 0x24EF020 Slot: 5
	public override XPathResultType get_ReturnType() { }

	// RVA: 0x24EF0B8 Offset: 0x24EF0B8 VA: 0x24EF0B8
	public Function.FunctionType get_TypeOfFunction() { }

	// RVA: 0x24EF0C0 Offset: 0x24EF0C0 VA: 0x24EF0C0
	public ArrayList get_ArgumentList() { }

	// RVA: 0x24EF0C8 Offset: 0x24EF0C8 VA: 0x24EF0C8
	public string get_Prefix() { }

	// RVA: 0x24EF0D0 Offset: 0x24EF0D0 VA: 0x24EF0D0
	public string get_Name() { }

	// RVA: 0x24EF0D8 Offset: 0x24EF0D8 VA: 0x24EF0D8
	private static void .cctor() { }
}

// Namespace: 
