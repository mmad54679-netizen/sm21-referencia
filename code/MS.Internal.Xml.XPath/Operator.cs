// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 174494-174536

internal class Operator : AstNode // TypeDefIndex: 1740
{
	// Fields
	private static Operator.Op[] invertOp; // 0x0
	private Operator.Op opType; // 0x10
	private AstNode opnd1; // 0x18
	private AstNode opnd2; // 0x20

	// Properties
	public override AstNode.AstType Type { get; }
	public override XPathResultType ReturnType { get; }
	public Operator.Op OperatorType { get; }
	public AstNode Operand1 { get; }
	public AstNode Operand2 { get; }

	// Methods

	// RVA: 0x24F0998 Offset: 0x24F0998 VA: 0x24F0998
	public static Operator.Op InvertOperator(Operator.Op op) { }

	// RVA: 0x24F4EE4 Offset: 0x24F4EE4 VA: 0x24F4EE4
	public void .ctor(Operator.Op op, AstNode opnd1, AstNode opnd2) { }

	// RVA: 0x24F4F24 Offset: 0x24F4F24 VA: 0x24F4F24 Slot: 4
	public override AstNode.AstType get_Type() { }

	// RVA: 0x24F4F2C Offset: 0x24F4F2C VA: 0x24F4F2C Slot: 5
	public override XPathResultType get_ReturnType() { }

	// RVA: 0x24F4F50 Offset: 0x24F4F50 VA: 0x24F4F50
	public Operator.Op get_OperatorType() { }

	// RVA: 0x24F4F58 Offset: 0x24F4F58 VA: 0x24F4F58
	public AstNode get_Operand1() { }

	// RVA: 0x24F4F60 Offset: 0x24F4F60 VA: 0x24F4F60
	public AstNode get_Operand2() { }

	// RVA: 0x24F4F68 Offset: 0x24F4F68 VA: 0x24F4F68
	private static void .cctor() { }
}

// Namespace: 
