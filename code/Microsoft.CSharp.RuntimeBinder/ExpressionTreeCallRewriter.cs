// namespace: Microsoft.CSharp.RuntimeBinder
// kind: class
// source: dump.cs lines 367308-367394

internal sealed class ExpressionTreeCallRewriter : ExprVisitorBase // TypeDefIndex: 6499
{
	// Fields
	private readonly Dictionary<ExprCall, Expression> _DictionaryOfParameters; // 0x10
	private readonly Expression[] _ListOfParameters; // 0x18
	private readonly TypeManager _typeManager; // 0x20
	private int _currentParameterIndex; // 0x28

	// Methods

	// RVA: 0x1B89354 Offset: 0x1B89354 VA: 0x1B89354
	private void .ctor(TypeManager typeManager, Expression[] listOfParameters) { }

	// RVA: 0x1B893DC Offset: 0x1B893DC VA: 0x1B893DC
	public static Expression Rewrite(TypeManager typeManager, Expr pExpr, Expression[] listOfParameters) { }

	// RVA: 0x1B894E0 Offset: 0x1B894E0 VA: 0x1B894E0 Slot: 49
	protected override Expr VisitSAVE(ExprBinOp pExpr) { }

	// RVA: 0x1B895B0 Offset: 0x1B895B0 VA: 0x1B895B0 Slot: 21
	protected override Expr VisitCALL(ExprCall pExpr) { }

	// RVA: 0x1B8974C Offset: 0x1B8974C VA: 0x1B8974C
	private Expr GenerateLambda(ExprCall pExpr) { }

	// RVA: 0x1B897D0 Offset: 0x1B897D0 VA: 0x1B897D0
	private Expression GenerateCall(ExprCall pExpr) { }

	// RVA: 0x1B8999C Offset: 0x1B8999C VA: 0x1B8999C
	private Expression GenerateArrayIndex(ExprCall pExpr) { }

	// RVA: 0x1B89B04 Offset: 0x1B89B04 VA: 0x1B89B04
	private Expression GenerateConvert(ExprCall pExpr) { }

	// RVA: 0x1B89E94 Offset: 0x1B89E94 VA: 0x1B89E94
	private Expression GenerateProperty(ExprCall pExpr) { }

	// RVA: 0x1B8A058 Offset: 0x1B8A058 VA: 0x1B8A058
	private Expression GenerateField(ExprCall pExpr) { }

	// RVA: 0x1B8A1F0 Offset: 0x1B8A1F0 VA: 0x1B8A1F0
	private Expression GenerateInvoke(ExprCall pExpr) { }

	// RVA: 0x1B8A2E0 Offset: 0x1B8A2E0 VA: 0x1B8A2E0
	private Expression GenerateNew(ExprCall pExpr) { }

	// RVA: 0x1B8B3C0 Offset: 0x1B8B3C0 VA: 0x1B8B3C0
	private Expression GenerateConstantType(ExprCall pExpr) { }

	// RVA: 0x1B8B4C0 Offset: 0x1B8B4C0 VA: 0x1B8B4C0
	private Expression GenerateAssignment(ExprCall pExpr) { }

	// RVA: 0x1B8A3F4 Offset: 0x1B8A3F4 VA: 0x1B8A3F4
	private Expression GenerateBinaryOperator(ExprCall pExpr) { }

	// RVA: 0x1B8A9EC Offset: 0x1B8A9EC VA: 0x1B8A9EC
	private Expression GenerateUserDefinedBinaryOperator(ExprCall pExpr) { }

	// RVA: 0x1B8B0B4 Offset: 0x1B8B0B4 VA: 0x1B8B0B4
	private Expression GenerateUnaryOperator(ExprCall pExpr) { }

	// RVA: 0x1B8B1E0 Offset: 0x1B8B1E0 VA: 0x1B8B1E0
	private Expression GenerateUserDefinedUnaryOperator(ExprCall pExpr) { }

	// RVA: 0x1B8BD1C Offset: 0x1B8BD1C VA: 0x1B8BD1C
	private Expression GetExpression(Expr pExpr) { }

	// RVA: 0x1B8C578 Offset: 0x1B8C578 VA: 0x1B8C578
	private object GetObject(Expr pExpr) { }

	// RVA: 0x1B8BC2C Offset: 0x1B8BC2C VA: 0x1B8BC2C
	private Expression[] GetArgumentsFromArrayInit(ExprArrayInit arrinit) { }

	// RVA: 0x1B8B5BC Offset: 0x1B8B5BC VA: 0x1B8B5BC
	private MethodInfo GetMethodInfoFromExpr(ExprMethodInfo methinfo) { }

	// RVA: 0x1B8C2E0 Offset: 0x1B8C2E0 VA: 0x1B8C2E0
	private ConstructorInfo GetConstructorInfoFromExpr(ExprMethodInfo methinfo) { }

	// RVA: 0x1B8C01C Offset: 0x1B8C01C VA: 0x1B8C01C
	private PropertyInfo GetPropertyInfoFromExpr(ExprPropertyInfo propinfo) { }

	// RVA: 0x1B8CA4C Offset: 0x1B8CA4C VA: 0x1B8CA4C
	private bool TypesAreEqual(Type t1, Type t2) { }
}

// Namespace: 
