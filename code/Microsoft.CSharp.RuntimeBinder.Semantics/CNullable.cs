// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 370769-370797

internal sealed class CNullable // TypeDefIndex: 6580
{
	// Fields
	private readonly SymbolLoader _pSymbolLoader; // 0x10
	private readonly ExprFactory _exprFactory; // 0x18
	private readonly ErrorHandling _pErrorContext; // 0x20

	// Methods

	// RVA: 0x1B95B2C Offset: 0x1B95B2C VA: 0x1B95B2C
	private SymbolLoader GetSymbolLoader() { }

	// RVA: 0x1B95B34 Offset: 0x1B95B34 VA: 0x1B95B34
	private ExprFactory GetExprFactory() { }

	// RVA: 0x1B95B3C Offset: 0x1B95B3C VA: 0x1B95B3C
	private static bool IsNullableConstructor(Expr expr, out ExprCall call) { }

	// RVA: 0x1B95BEC Offset: 0x1B95BEC VA: 0x1B95BEC
	public Expr BindValue(Expr exprSrc) { }

	// RVA: 0x1B95D94 Offset: 0x1B95D94 VA: 0x1B95D94
	public ExprCall BindNew(Expr pExprSrc) { }

	// RVA: 0x1B95F5C Offset: 0x1B95F5C VA: 0x1B95F5C
	public void .ctor(SymbolLoader symbolLoader, ErrorHandling errorContext, ExprFactory exprFactory) { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
