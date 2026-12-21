// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 369881-370031

internal sealed class ExprFactory // TypeDefIndex: 6558
{
	// Fields
	private readonly GlobalSymbolContext _globalSymbolContext; // 0x10

	// Properties
	private TypeManager Types { get; }
	private BSYMMGR GlobalSymbols { get; }

	// Methods

	// RVA: 0x1CC92D0 Offset: 0x1CC92D0 VA: 0x1CC92D0
	public void .ctor(GlobalSymbolContext globalSymbolContext) { }

	// RVA: 0x1CC92FC Offset: 0x1CC92FC VA: 0x1CC92FC
	private TypeManager get_Types() { }

	// RVA: 0x1CC9318 Offset: 0x1CC9318 VA: 0x1CC9318
	private BSYMMGR get_GlobalSymbols() { }

	// RVA: 0x1CC9334 Offset: 0x1CC9334 VA: 0x1CC9334
	public ExprCall CreateCall(EXPRFLAG flags, CType type, Expr arguments, ExprMemberGroup memberGroup, MethWithInst method) { }

	// RVA: 0x1CC93D4 Offset: 0x1CC93D4 VA: 0x1CC93D4
	public ExprField CreateField(CType type, Expr optionalObject, FieldWithType field, bool isLValue) { }

	// RVA: 0x1CC94C8 Offset: 0x1CC94C8 VA: 0x1CC94C8
	public ExprArrayInit CreateArrayInit(CType type, Expr arguments, Expr argumentDimensions, int[] dimSizes, int dimSize) { }

	// RVA: 0x1CC9560 Offset: 0x1CC9560 VA: 0x1CC9560
	public ExprProperty CreateProperty(CType type, Expr optionalObjectThrough, Expr arguments, ExprMemberGroup memberGroup, PropWithType property, MethWithType setMethod) { }

	// RVA: 0x1CC9698 Offset: 0x1CC9698 VA: 0x1CC9698
	public ExprMemberGroup CreateMemGroup(EXPRFLAG flags, Name name, TypeArray typeArgs, SYMKIND symKind, CType parentType, MethodOrPropertySymbol memberSymbol, Expr obj, CMemberLookupResults memberLookupResults) { }

	// RVA: 0x1CC9884 Offset: 0x1CC9884 VA: 0x1CC9884
	public ExprMemberGroup CreateMemGroup(Expr obj, MethPropWithInst method) { }

	// RVA: 0x1CC9A50 Offset: 0x1CC9A50 VA: 0x1CC9A50
	public ExprUserDefinedConversion CreateUserDefinedConversion(Expr arg, Expr call, MethWithInst method) { }

	// RVA: 0x1CC9B30 Offset: 0x1CC9B30 VA: 0x1CC9B30
	public ExprCast CreateCast(CType type, Expr argument) { }

	// RVA: 0x1CC9BC8 Offset: 0x1CC9BC8 VA: 0x1CC9BC8
	public ExprCast CreateCast(EXPRFLAG flags, ExprClass type, Expr argument) { }

	// RVA: 0x1CC9C40 Offset: 0x1CC9C40 VA: 0x1CC9C40
	public ExprReturn CreateReturn(Expr optionalObject) { }

	// RVA: 0x1CC9CE0 Offset: 0x1CC9CE0 VA: 0x1CC9CE0
	public ExprLocal CreateLocal(LocalVariableSymbol local) { }

	// RVA: 0x1CC9DB0 Offset: 0x1CC9DB0 VA: 0x1CC9DB0
	public ExprBoundLambda CreateAnonymousMethod(AggregateType delegateType, Scope argumentScope) { }

	// RVA: 0x1CC9E2C Offset: 0x1CC9E2C VA: 0x1CC9E2C
	public ExprHoistedLocalExpr CreateHoistedLocalInExpression() { }

	// RVA: 0x1CC9F04 Offset: 0x1CC9F04 VA: 0x1CC9F04
	public ExprMethodInfo CreateMethodInfo(MethPropWithInst mwi) { }

	// RVA: 0x1CC9F60 Offset: 0x1CC9F60 VA: 0x1CC9F60
	public ExprMethodInfo CreateMethodInfo(MethodSymbol method, AggregateType methodType, TypeArray methodParameters) { }

	// RVA: 0x1CCA0E4 Offset: 0x1CCA0E4 VA: 0x1CCA0E4
	public ExprPropertyInfo CreatePropertyInfo(PropertySymbol prop, AggregateType propertyType) { }

	// RVA: 0x1CCA230 Offset: 0x1CCA230 VA: 0x1CCA230
	public ExprFieldInfo CreateFieldInfo(FieldSymbol field, AggregateType fieldType) { }

	// RVA: 0x1CCA330 Offset: 0x1CCA330 VA: 0x1CCA330
	private ExprTypeOf CreateTypeOf(ExprClass sourceType) { }

	// RVA: 0x1CCA430 Offset: 0x1CCA430 VA: 0x1CCA430
	public ExprTypeOf CreateTypeOf(CType sourceType) { }

	// RVA: 0x1CCA458 Offset: 0x1CCA458 VA: 0x1CCA458
	public ExprConcat CreateConcat(Expr first, Expr second) { }

	// RVA: 0x1CCA4E8 Offset: 0x1CCA4E8 VA: 0x1CCA4E8
	public ExprConstant CreateStringConstant(string str) { }

	// RVA: 0x1CCA610 Offset: 0x1CCA610 VA: 0x1CCA610
	public Expr CreateZeroInit(CType type) { }

	// RVA: 0x1CCA594 Offset: 0x1CCA594 VA: 0x1CCA594
	public ExprConstant CreateConstant(CType type, ConstVal constVal) { }

	// RVA: 0x1CCA7E8 Offset: 0x1CCA7E8 VA: 0x1CCA7E8
	public ExprConstant CreateIntegerConstant(int x) { }

	// RVA: 0x1CCA89C Offset: 0x1CCA89C VA: 0x1CCA89C
	public ExprConstant CreateBoolConstant(bool b) { }

	// RVA: 0x1CCA950 Offset: 0x1CCA950 VA: 0x1CCA950
	public ExprBlock CreateBlock(ExprStatement pOptionalStatements) { }

	// RVA: 0x1CCA9B8 Offset: 0x1CCA9B8 VA: 0x1CCA9B8
	public ExprArrayIndex CreateArrayIndex(CType type, Expr array, Expr index) { }

	// RVA: 0x1CCAA3C Offset: 0x1CCAA3C VA: 0x1CCAA3C
	public ExprBinOp CreateBinop(ExpressionKind exprKind, CType type, Expr left, Expr right) { }

	// RVA: 0x1CCAAC8 Offset: 0x1CCAAC8 VA: 0x1CCAAC8
	public ExprUnaryOp CreateUnaryOp(ExpressionKind exprKind, CType type, Expr operand) { }

	// RVA: 0x1CCAB88 Offset: 0x1CCAB88 VA: 0x1CCAB88
	public ExprOperator CreateOperator(ExpressionKind exprKind, CType type, Expr arg1, Expr arg2) { }

	// RVA: 0x1CCABE4 Offset: 0x1CCABE4 VA: 0x1CCABE4
	public ExprUnaryOp CreateNeg(EXPRFLAG flags, Expr operand) { }

	// RVA: 0x1CCAC28 Offset: 0x1CCAC28 VA: 0x1CCAC28
	public ExprBinOp CreateSequence(Expr first, Expr second) { }

	// RVA: 0x1CCAC4C Offset: 0x1CCAC4C VA: 0x1CCAC4C
	public ExprBinOp CreateReverseSequence(Expr first, Expr second) { }

	// RVA: 0x1CCAC70 Offset: 0x1CCAC70 VA: 0x1CCAC70
	public ExprAssignment CreateAssignment(Expr left, Expr right) { }

	// RVA: 0x1CCACE0 Offset: 0x1CCACE0 VA: 0x1CCACE0
	public ExprNamedArgumentSpecification CreateNamedArgumentSpecification(Name name, Expr value) { }

	// RVA: 0x1CCADA0 Offset: 0x1CCADA0 VA: 0x1CCADA0
	public ExprWrap CreateWrap(Expr expression) { }

	// RVA: 0x1CCAE78 Offset: 0x1CCAE78 VA: 0x1CCAE78
	public ExprBinOp CreateSave(ExprWrap wrap) { }

	// RVA: 0x1CCA784 Offset: 0x1CCA784 VA: 0x1CCA784
	public ExprConstant CreateNull() { }

	// RVA: 0x1CC8560 Offset: 0x1CC8560 VA: 0x1CC8560
	public void AppendItemToList(Expr newItem, ref Expr first, ref Expr last) { }

	// RVA: 0x1CCAEB4 Offset: 0x1CCAEB4 VA: 0x1CCAEB4
	public ExprList CreateList(Expr op1, Expr op2) { }

	// RVA: 0x1CCAF6C Offset: 0x1CCAF6C VA: 0x1CCAF6C
	public ExprList CreateList(Expr op1, Expr op2, Expr op3) { }

	// RVA: 0x1CCAF9C Offset: 0x1CCAF9C VA: 0x1CCAF9C
	public ExprList CreateList(Expr op1, Expr op2, Expr op3, Expr op4) { }

	// RVA: 0x1CC9B5C Offset: 0x1CC9B5C VA: 0x1CC9B5C
	public ExprClass CreateClass(CType type) { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
