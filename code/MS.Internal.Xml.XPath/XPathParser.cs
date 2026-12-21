// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 175273-175389

internal class XPathParser // TypeDefIndex: 1764
{
	// Fields
	private XPathScanner scanner; // 0x10
	private int parseDepth; // 0x18
	private static readonly XPathResultType[] temparray1; // 0x0
	private static readonly XPathResultType[] temparray2; // 0x8
	private static readonly XPathResultType[] temparray3; // 0x10
	private static readonly XPathResultType[] temparray4; // 0x18
	private static readonly XPathResultType[] temparray5; // 0x20
	private static readonly XPathResultType[] temparray6; // 0x28
	private static readonly XPathResultType[] temparray7; // 0x30
	private static readonly XPathResultType[] temparray8; // 0x38
	private static readonly XPathResultType[] temparray9; // 0x40
	private static Hashtable functionTable; // 0x48
	private static Hashtable AxesTable; // 0x50

	// Methods

	// RVA: 0x24FAA74 Offset: 0x24FAA74 VA: 0x24FAA74
	private void .ctor(XPathScanner scanner) { }

	// RVA: 0x24F7438 Offset: 0x24F7438 VA: 0x24F7438
	public static AstNode ParseXPathExpresion(string xpathExpresion) { }

	// RVA: 0x24FAAA0 Offset: 0x24FAAA0 VA: 0x24FAAA0
	private AstNode ParseExpresion(AstNode qyInput) { }

	// RVA: 0x24FAB3C Offset: 0x24FAB3C VA: 0x24FAB3C
	private AstNode ParseOrExpr(AstNode qyInput) { }

	// RVA: 0x24FAC2C Offset: 0x24FAC2C VA: 0x24FAC2C
	private AstNode ParseAndExpr(AstNode qyInput) { }

	// RVA: 0x24FAD88 Offset: 0x24FAD88 VA: 0x24FAD88
	private AstNode ParseEqualityExpr(AstNode qyInput) { }

	// RVA: 0x24FAE74 Offset: 0x24FAE74 VA: 0x24FAE74
	private AstNode ParseRelationalExpr(AstNode qyInput) { }

	// RVA: 0x24FAF88 Offset: 0x24FAF88 VA: 0x24FAF88
	private AstNode ParseAdditiveExpr(AstNode qyInput) { }

	// RVA: 0x24FB074 Offset: 0x24FB074 VA: 0x24FB074
	private AstNode ParseMultiplicativeExpr(AstNode qyInput) { }

	// RVA: 0x24FB19C Offset: 0x24FB19C VA: 0x24FB19C
	private AstNode ParseUnaryExpr(AstNode qyInput) { }

	// RVA: 0x24FB278 Offset: 0x24FB278 VA: 0x24FB278
	private AstNode ParseUnionExpr(AstNode qyInput) { }

	// RVA: 0x24FB544 Offset: 0x24FB544 VA: 0x24FB544
	private static bool IsNodeType(XPathScanner scaner) { }

	// RVA: 0x24FB390 Offset: 0x24FB390 VA: 0x24FB390
	private AstNode ParsePathExpr(AstNode qyInput) { }

	// RVA: 0x24FB6DC Offset: 0x24FB6DC VA: 0x24FB6DC
	private AstNode ParseFilterExpr(AstNode qyInput) { }

	// RVA: 0x24FBBC0 Offset: 0x24FBBC0 VA: 0x24FBBC0
	private AstNode ParsePredicate(AstNode qyInput) { }

	// RVA: 0x24FB874 Offset: 0x24FB874 VA: 0x24FB874
	private AstNode ParseLocationPath(AstNode qyInput) { }

	// RVA: 0x24FB79C Offset: 0x24FB79C VA: 0x24FB79C
	private AstNode ParseRelativeLocationPath(AstNode qyInput) { }

	// RVA: 0x24FBC60 Offset: 0x24FBC60 VA: 0x24FBC60
	private static bool IsStep(XPathScanner.LexKind lexKind) { }

	// RVA: 0x24FBCA8 Offset: 0x24FBCA8 VA: 0x24FBCA8
	private AstNode ParseStep(AstNode qyInput) { }

	// RVA: 0x24FBF44 Offset: 0x24FBF44 VA: 0x24FBF44
	private AstNode ParseNodeTest(AstNode qyInput, Axis.AxisType axisType, XPathNodeType nodeType) { }

	// RVA: 0x24FB61C Offset: 0x24FB61C VA: 0x24FB61C
	private static bool IsPrimaryExpr(XPathScanner scanner) { }

	// RVA: 0x24FB9C0 Offset: 0x24FB9C0 VA: 0x24FB9C0
	private AstNode ParsePrimaryExpr(AstNode qyInput) { }

	// RVA: 0x24FC298 Offset: 0x24FC298 VA: 0x24FC298
	private AstNode ParseMethod(AstNode qyInput) { }

	// RVA: 0x24FC200 Offset: 0x24FC200 VA: 0x24FC200
	private void CheckToken(XPathScanner.LexKind t) { }

	// RVA: 0x24FBC30 Offset: 0x24FBC30 VA: 0x24FBC30
	private void PassToken(XPathScanner.LexKind t) { }

	// RVA: 0x24FAD6C Offset: 0x24FAD6C VA: 0x24FAD6C
	private void NextLex() { }

	// RVA: 0x24FAD1C Offset: 0x24FAD1C VA: 0x24FAD1C
	private bool TestOp(string op) { }

	// RVA: 0x24FB4B4 Offset: 0x24FB4B4 VA: 0x24FB4B4
	private void CheckNodeSet(XPathResultType t) { }

	// RVA: 0x24FC810 Offset: 0x24FC810 VA: 0x24FC810
	private static Hashtable CreateFunctionTable() { }

	// RVA: 0x24FD18C Offset: 0x24FD18C VA: 0x24FD18C
	private static Hashtable CreateAxesTable() { }

	// RVA: 0x24FBE48 Offset: 0x24FBE48 VA: 0x24FBE48
	private Axis.AxisType GetAxis(XPathScanner scaner) { }

	// RVA: 0x24FD4D8 Offset: 0x24FD4D8 VA: 0x24FD4D8
	private static void .cctor() { }
}

// Namespace: 
