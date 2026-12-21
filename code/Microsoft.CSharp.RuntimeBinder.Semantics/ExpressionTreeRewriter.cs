// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 373756-373934

internal sealed class ExpressionTreeRewriter : ExprVisitorBase // TypeDefIndex: 6656
{
	// Fields
	private ExprFactory expressionFactory; // 0x10
	private SymbolLoader symbolLoader; // 0x18
	private ExprBoundLambda currentAnonMeth; // 0x20

	// Methods

	// RVA: 0x20BE294 Offset: 0x20BE294 VA: 0x20BE294
	public static Expr Rewrite(Expr expr, ExprFactory expressionFactory, SymbolLoader symbolLoader) { }

	// RVA: 0x20BE350 Offset: 0x20BE350 VA: 0x20BE350
	private ExprFactory GetExprFactory() { }

	// RVA: 0x20BE358 Offset: 0x20BE358 VA: 0x20BE358
	private SymbolLoader GetSymbolLoader() { }

	// RVA: 0x20BE318 Offset: 0x20BE318 VA: 0x20BE318
	private void .ctor(ExprFactory expressionFactory, SymbolLoader symbolLoader) { }

	// RVA: 0x20BE360 Offset: 0x20BE360 VA: 0x20BE360 Slot: 4
	protected override Expr Dispatch(Expr expr) { }

	// RVA: 0x20BE3DC Offset: 0x20BE3DC VA: 0x20BE3DC Slot: 12
	protected override Expr VisitASSIGNMENT(ExprAssignment assignment) { }

	// RVA: 0x20BE998 Offset: 0x20BE998 VA: 0x20BE998 Slot: 26
	protected override Expr VisitMULTIGET(ExprMultiGet pExpr) { }

	// RVA: 0x20BE9C0 Offset: 0x20BE9C0 VA: 0x20BE9C0 Slot: 27
	protected override Expr VisitMULTI(ExprMulti pExpr) { }

	// RVA: 0x20BEA18 Offset: 0x20BEA18 VA: 0x20BEA18 Slot: 31
	protected override Expr VisitBOUNDLAMBDA(ExprBoundLambda anonmeth) { }

	// RVA: 0x20BF1B0 Offset: 0x20BF1B0 VA: 0x20BF1B0 Slot: 25
	protected override Expr VisitCONSTANT(ExprConstant expr) { }

	// RVA: 0x20BF2F0 Offset: 0x20BF2F0 VA: 0x20BF2F0 Slot: 24
	protected override Expr VisitLOCAL(ExprLocal local) { }

	// RVA: 0x20BF330 Offset: 0x20BF330 VA: 0x20BF330 Slot: 23
	protected override Expr VisitFIELD(ExprField expr) { }

	// RVA: 0x20BF3EC Offset: 0x20BF3EC VA: 0x20BF3EC Slot: 18
	protected override Expr VisitUSERDEFINEDCONVERSION(ExprUserDefinedConversion expr) { }

	// RVA: 0x20BF598 Offset: 0x20BF598 VA: 0x20BF598 Slot: 17
	protected override Expr VisitCAST(ExprCast pExpr) { }

	// RVA: 0x20BF730 Offset: 0x20BF730 VA: 0x20BF730 Slot: 29
	protected override Expr VisitCONCAT(ExprConcat expr) { }

	// RVA: 0x20BF838 Offset: 0x20BF838 VA: 0x20BF838 Slot: 10
	protected override Expr VisitBINOP(ExprBinOp expr) { }

	// RVA: 0x20BFF90 Offset: 0x20BFF90 VA: 0x20BFF90 Slot: 14
	protected override Expr VisitUNARYOP(ExprUnaryOp pExpr) { }

	// RVA: 0x20C02BC Offset: 0x20C02BC VA: 0x20C02BC Slot: 13
	protected override Expr VisitARRAYINDEX(ExprArrayIndex pExpr) { }

	// RVA: 0x20C04C0 Offset: 0x20C04C0 VA: 0x20C04C0 Slot: 21
	protected override Expr VisitCALL(ExprCall expr) { }

	// RVA: 0x20C0814 Offset: 0x20C0814 VA: 0x20C0814 Slot: 22
	protected override Expr VisitPROP(ExprProperty expr) { }

	// RVA: 0x20C0948 Offset: 0x20C0948 VA: 0x20C0948 Slot: 30
	protected override Expr VisitARRINIT(ExprArrayInit expr) { }

	// RVA: 0x20C0A24 Offset: 0x20C0A24 VA: 0x20C0A24 Slot: 19
	protected override Expr VisitZEROINIT(ExprZeroInit expr) { }

	// RVA: 0x20C0A28 Offset: 0x20C0A28 VA: 0x20C0A28 Slot: 16
	protected override Expr VisitTYPEOF(ExprTypeOf expr) { }

	// RVA: 0x20C07A8 Offset: 0x20C07A8 VA: 0x20C07A8
	private Expr GenerateDelegateInvoke(ExprCall expr) { }

	// RVA: 0x20BFB3C Offset: 0x20BFB3C VA: 0x20BFB3C
	private Expr GenerateBuiltInBinaryOperator(ExprBinOp expr) { }

	// RVA: 0x20C01D8 Offset: 0x20C01D8 VA: 0x20C01D8
	private Expr GenerateBuiltInUnaryOperator(ExprUnaryOp expr) { }

	// RVA: 0x20C0A2C Offset: 0x20C0A2C VA: 0x20C0A2C
	private Expr GenerateBuiltInUnaryOperator(PREDEFMETH pdm, Expr pOriginalOperator, Expr pOperator) { }

	// RVA: 0x20BF890 Offset: 0x20BF890 VA: 0x20BF890
	private Expr GenerateUserDefinedBinaryOperator(ExprBinOp expr) { }

	// RVA: 0x20BFFE8 Offset: 0x20BFFE8 VA: 0x20BFFE8
	private Expr GenerateUserDefinedUnaryOperator(ExprUnaryOp expr) { }

	// RVA: 0x20C0BAC Offset: 0x20C0BAC VA: 0x20C0BAC
	private Expr GenerateUserDefinedComparisonOperator(ExprBinOp expr) { }

	// RVA: 0x20BEE78 Offset: 0x20BEE78 VA: 0x20BEE78
	private Expr RewriteLambdaBody(ExprBoundLambda anonmeth) { }

	// RVA: 0x20BEF18 Offset: 0x20BEF18 VA: 0x20BEF18
	private Expr RewriteLambdaParameters(ExprBoundLambda anonmeth) { }

	// RVA: 0x20BF6B8 Offset: 0x20BF6B8 VA: 0x20BF6B8
	private Expr GenerateConversion(Expr arg, CType CType, bool bChecked) { }

	// RVA: 0x20C1130 Offset: 0x20C1130 VA: 0x20C1130
	private Expr GenerateConversionWithSource(Expr pTarget, CType pType, bool bChecked) { }

	// RVA: 0x20C1190 Offset: 0x20C1190 VA: 0x20C1190
	private Expr GenerateValueAccessConversion(Expr pArgument) { }

	// RVA: 0x20C06E0 Offset: 0x20C06E0 VA: 0x20C06E0
	private Expr GenerateUserDefinedConversion(Expr arg, CType type, MethWithInst method) { }

	// RVA: 0x20C1210 Offset: 0x20C1210 VA: 0x20C1210
	private Expr GenerateUserDefinedConversion(Expr arg, CType CType, Expr target, MethWithInst method) { }

	// RVA: 0x20BF404 Offset: 0x20BF404 VA: 0x20BF404
	private Expr GenerateUserDefinedConversion(ExprUserDefinedConversion pExpr, Expr pArgument) { }

	// RVA: 0x20C1614 Offset: 0x20C1614 VA: 0x20C1614
	private Expr GenerateParameter(string name, CType CType) { }

	// RVA: 0x20BECC0 Offset: 0x20BECC0 VA: 0x20BECC0
	private MethodSymbol GetPreDefMethod(PREDEFMETH pdm) { }

	// RVA: 0x20C0A08 Offset: 0x20C0A08 VA: 0x20C0A08
	private ExprTypeOf CreateTypeOf(CType CType) { }

	// RVA: 0x20BED6C Offset: 0x20BED6C VA: 0x20BED6C
	private Expr CreateWraps(ExprBoundLambda anonmeth) { }

	// RVA: 0x20BEFE0 Offset: 0x20BEFE0 VA: 0x20BEFE0
	private Expr DestroyWraps(ExprBoundLambda anonmeth, Expr sequence) { }

	// RVA: 0x20C073C Offset: 0x20C073C VA: 0x20C073C
	private Expr GenerateConstructor(ExprCall expr) { }

	// RVA: 0x20BE524 Offset: 0x20BE524 VA: 0x20BE524
	private Expr GenerateArgsList(Expr oldArgs) { }

	// RVA: 0x20C0378 Offset: 0x20C0378 VA: 0x20C0378
	private Expr GenerateIndexList(Expr oldIndices) { }

	// RVA: 0x20BF1B4 Offset: 0x20BF1B4 VA: 0x20BF1B4
	private Expr GenerateConstant(Expr expr) { }

	// RVA: 0x20BF0A0 Offset: 0x20BF0A0 VA: 0x20BF0A0
	private ExprCall GenerateCall(PREDEFMETH pdm, Expr arg1) { }

	// RVA: 0x20BE864 Offset: 0x20BE864 VA: 0x20BE864
	private ExprCall GenerateCall(PREDEFMETH pdm, Expr arg1, Expr arg2) { }

	// RVA: 0x20BE720 Offset: 0x20BE720 VA: 0x20BE720
	private ExprCall GenerateCall(PREDEFMETH pdm, Expr arg1, Expr arg2, Expr arg3) { }

	// RVA: 0x20C0FE4 Offset: 0x20C0FE4 VA: 0x20C0FE4
	private ExprCall GenerateCall(PREDEFMETH pdm, Expr arg1, Expr arg2, Expr arg3, Expr arg4) { }

	// RVA: 0x20BE5F8 Offset: 0x20BE5F8 VA: 0x20BE5F8
	private ExprArrayInit GenerateParamsArray(Expr args, PredefinedType pt) { }

	// RVA: 0x20C0D64 Offset: 0x20C0D64 VA: 0x20C0D64
	private void FixLiftedUserDefinedBinaryOperators(ExprBinOp expr, ref Expr pp1, ref Expr pp2) { }

	// RVA: 0x20C14B0 Offset: 0x20C14B0 VA: 0x20C14B0
	private bool IsNullableValueType(CType pType) { }

	// RVA: 0x20C1560 Offset: 0x20C1560 VA: 0x20C1560
	private bool IsNullableValueAccess(Expr pExpr, Expr pObject) { }

	// RVA: 0x20C1440 Offset: 0x20C1440 VA: 0x20C1440
	private static bool isEnumToDecimalConversion(CType argtype, CType desttype) { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
