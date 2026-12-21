// namespace: (global)
// kind: class
// source: dump.cs lines 369149-369212

private sealed class ExpressionBinder.ImplicitConversion // TypeDefIndex: 6538
{
	// Fields
	private Expr _exprDest; // 0x10
	private readonly ExpressionBinder _binder; // 0x18
	private readonly Expr _exprSrc; // 0x20
	private readonly CType _typeSrc; // 0x28
	private readonly CType _typeDest; // 0x30
	private readonly ExprClass _exprTypeDest; // 0x38
	private readonly bool _needsExprDest; // 0x40
	private CONVERTTYPE _flags; // 0x44

	// Properties
	public Expr ExprDest { get; }

	// Methods

	// RVA: 0x20BC580 Offset: 0x20BC580 VA: 0x20BC580
	public void .ctor(ExpressionBinder binder, Expr exprSrc, CType typeSrc, ExprClass typeDest, bool needsExprDest, CONVERTTYPE flags) { }

	// RVA: 0x20BC5FC Offset: 0x20BC5FC VA: 0x20BC5FC
	public Expr get_ExprDest() { }

	// RVA: 0x20BC604 Offset: 0x20BC604 VA: 0x20BC604
	public bool Bind() { }

	// RVA: 0x20BC924 Offset: 0x20BC924 VA: 0x20BC924
	private bool BindNubConversion(NullableType nubDst) { }

	// RVA: 0x20BCF4C Offset: 0x20BCF4C VA: 0x20BCF4C
	private bool bindImplicitConversionFromNull() { }

	// RVA: 0x20BCE14 Offset: 0x20BCE14 VA: 0x20BCE14
	private bool bindImplicitConversionFromNullable(NullableType nubSrc) { }

	// RVA: 0x20BD008 Offset: 0x20BD008 VA: 0x20BD008
	private bool bindImplicitConversionFromArray() { }

	// RVA: 0x20BD188 Offset: 0x20BD188 VA: 0x20BD188
	private bool bindImplicitConversionFromPointer() { }

	// RVA: 0x20BD240 Offset: 0x20BD240 VA: 0x20BD240
	private bool bindImplicitConversionFromAgg(AggregateType aggTypeSrc) { }

	// RVA: 0x20BD7D8 Offset: 0x20BD7D8 VA: 0x20BD7D8
	private bool bindImplicitConversionToBase(AggregateType pSource) { }

	// RVA: 0x20BD36C Offset: 0x20BD36C VA: 0x20BD36C
	private bool bindImplicitConversionFromEnum(AggregateType aggTypeSrc) { }

	// RVA: 0x20BD438 Offset: 0x20BD438 VA: 0x20BD438
	private bool bindImplicitConversionToEnum(AggregateType aggTypeSrc) { }

	// RVA: 0x20BD56C Offset: 0x20BD56C VA: 0x20BD56C
	private bool bindImplicitConversionBetweenSimpleTypes(AggregateType aggTypeSrc) { }

	// RVA: 0x20BD32C Offset: 0x20BD32C VA: 0x20BD32C
	private SymbolLoader GetSymbolLoader() { }

	// RVA: 0x20BD348 Offset: 0x20BD348 VA: 0x20BD348
	private ExprFactory GetExprFactory() { }
}

// Namespace: 
