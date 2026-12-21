// namespace: (global)
// kind: class
// source: dump.cs lines 368871-368947

private sealed class ExpressionBinder.ExplicitConversion // TypeDefIndex: 6532
{
	// Fields
	private readonly ExpressionBinder _binder; // 0x10
	private Expr _exprSrc; // 0x18
	private readonly CType _typeSrc; // 0x20
	private readonly CType _typeDest; // 0x28
	private readonly ExprClass _exprTypeDest; // 0x30
	private readonly CType _pDestinationTypeForLambdaErrorReporting; // 0x38
	private Expr _exprDest; // 0x40
	private readonly bool _needsExprDest; // 0x48
	private readonly CONVERTTYPE _flags; // 0x4C

	// Properties
	public Expr ExprDest { get; }

	// Methods

	// RVA: 0x20B6AF8 Offset: 0x20B6AF8 VA: 0x20B6AF8
	public void .ctor(ExpressionBinder binder, Expr exprSrc, CType typeSrc, ExprClass typeDest, CType pDestinationTypeForLambdaErrorReporting, bool needsExprDest, CONVERTTYPE flags) { }

	// RVA: 0x20B6B78 Offset: 0x20B6B78 VA: 0x20B6B78
	public Expr get_ExprDest() { }

	// RVA: 0x20B6B80 Offset: 0x20B6B80 VA: 0x20B6B80
	public bool Bind() { }

	// RVA: 0x20B6D64 Offset: 0x20B6D64 VA: 0x20B6D64
	private bool bindExplicitConversionFromNub() { }

	// RVA: 0x20B6EF0 Offset: 0x20B6EF0 VA: 0x20B6EF0
	private bool bindExplicitConversionFromArrayToIList() { }

	// RVA: 0x20B73AC Offset: 0x20B73AC VA: 0x20B73AC
	private bool bindExplicitConversionFromIListToArray(ArrayType arrayDest) { }

	// RVA: 0x20B75A8 Offset: 0x20B75A8 VA: 0x20B75A8
	private bool bindExplicitConversionFromArrayToArray(ArrayType arraySrc, ArrayType arrayDest) { }

	// RVA: 0x20B7108 Offset: 0x20B7108 VA: 0x20B7108
	private bool bindExplicitConversionToArray(ArrayType arrayDest) { }

	// RVA: 0x20B7208 Offset: 0x20B7208 VA: 0x20B7208
	private bool bindExplicitConversionToPointer() { }

	// RVA: 0x20B7668 Offset: 0x20B7668 VA: 0x20B7668
	private AggCastResult bindExplicitConversionFromEnumToAggregate(AggregateType aggTypeDest) { }

	// RVA: 0x20B7914 Offset: 0x20B7914 VA: 0x20B7914
	private AggCastResult bindExplicitConversionFromDecimalToEnum(AggregateType aggTypeDest) { }

	// RVA: 0x20B77A4 Offset: 0x20B77A4 VA: 0x20B77A4
	private AggCastResult bindExplicitConversionFromEnumToDecimal(AggregateType aggTypeDest) { }

	// RVA: 0x20B7A24 Offset: 0x20B7A24 VA: 0x20B7A24
	private AggCastResult bindExplicitConversionToEnum(AggregateType aggTypeDest) { }

	// RVA: 0x20B7BD8 Offset: 0x20B7BD8 VA: 0x20B7BD8
	private AggCastResult bindExplicitConversionBetweenSimpleTypes(AggregateType aggTypeDest) { }

	// RVA: 0x20B7DB4 Offset: 0x20B7DB4 VA: 0x20B7DB4
	private AggCastResult bindExplicitConversionBetweenAggregates(AggregateType aggTypeDest) { }

	// RVA: 0x20B7FC8 Offset: 0x20B7FC8 VA: 0x20B7FC8
	private AggCastResult bindExplicitConversionFromPointerToInt(AggregateType aggTypeDest) { }

	// RVA: 0x20B72C0 Offset: 0x20B72C0 VA: 0x20B72C0
	private AggCastResult bindExplicitConversionToAggregate(AggregateType aggTypeDest) { }

	// RVA: 0x20B7390 Offset: 0x20B7390 VA: 0x20B7390
	private SymbolLoader GetSymbolLoader() { }

	// RVA: 0x20B7A08 Offset: 0x20B7A08 VA: 0x20B7A08
	private ExprFactory GetExprFactory() { }
}

// Namespace: 
