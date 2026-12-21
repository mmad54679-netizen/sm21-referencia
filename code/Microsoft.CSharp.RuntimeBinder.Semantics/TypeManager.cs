// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 374566-374730

internal sealed class TypeManager // TypeDefIndex: 6677
{
	// Fields
	private BSYMMGR _BSymmgr; // 0x10
	private PredefinedTypes _predefTypes; // 0x18
	private readonly TypeFactory _typeFactory; // 0x20
	private readonly TypeTable _typeTable; // 0x28
	private SymbolTable _symbolTable; // 0x30
	private readonly VoidType _voidType; // 0x38
	private readonly NullType _nullType; // 0x40
	private readonly MethodGroupType _typeMethGrp; // 0x48
	private readonly ArgumentListType _argListType; // 0x50
	private readonly ErrorType _errorType; // 0x58
	private readonly TypeManager.StdTypeVarColl _stvcMethod; // 0x60
	private readonly TypeManager.StdTypeVarColl _stvcClass; // 0x68
	private readonly Dictionary<Tuple<Assembly, Assembly>, bool> _internalsVisibleToCalculated; // 0x70

	// Properties
	public AggregateType ObjectAggregateType { get; }

	// Methods

	// RVA: 0x1C6B0E0 Offset: 0x1C6B0E0 VA: 0x1C6B0E0
	public void .ctor(BSYMMGR bsymmgr, PredefinedTypes predefTypes) { }

	// RVA: 0x1C6B424 Offset: 0x1C6B424 VA: 0x1C6B424
	public void InitTypeFactory(SymbolTable table) { }

	// RVA: 0x1C615AC Offset: 0x1C615AC VA: 0x1C615AC
	public ArrayType GetArray(CType elementType, int args, bool isSZArray) { }

	// RVA: 0x1C6B584 Offset: 0x1C6B584 VA: 0x1C6B584
	public AggregateType GetAggregate(AggregateSymbol agg, AggregateType atsOuter, TypeArray typeArgs) { }

	// RVA: 0x1C5EDF4 Offset: 0x1C5EDF4 VA: 0x1C5EDF4
	public AggregateType GetAggregate(AggregateSymbol agg, TypeArray typeArgsAll) { }

	// RVA: 0x1C6B8D8 Offset: 0x1C6B8D8 VA: 0x1C6B8D8
	public PointerType GetPointer(CType baseType) { }

	// RVA: 0x1C6BA98 Offset: 0x1C6BA98 VA: 0x1C6BA98
	public NullableType GetNullable(CType pUnderlyingType) { }

	// RVA: 0x1C617A8 Offset: 0x1C617A8 VA: 0x1C617A8
	public NullableType GetNubFromNullable(AggregateType ats) { }

	// RVA: 0x1C614AC Offset: 0x1C614AC VA: 0x1C614AC
	public ParameterModifierType GetParameterModifier(CType paramType, bool isOut) { }

	// RVA: 0x1C6BDDC Offset: 0x1C6BDDC VA: 0x1C6BDDC
	public ErrorType GetErrorType(Name nameText, TypeArray typeArgs) { }

	// RVA: 0x1C6C00C Offset: 0x1C6C00C VA: 0x1C6C00C
	public VoidType GetVoid() { }

	// RVA: 0x1C6C014 Offset: 0x1C6C014 VA: 0x1C6C014
	public NullType GetNullType() { }

	// RVA: 0x1C6C01C Offset: 0x1C6C01C VA: 0x1C6C01C
	public MethodGroupType GetMethGrpType() { }

	// RVA: 0x1C6C024 Offset: 0x1C6C024 VA: 0x1C6C024
	public ArgumentListType GetArgListType() { }

	// RVA: 0x1C6C02C Offset: 0x1C6C02C VA: 0x1C6C02C
	public ErrorType GetErrorSym() { }

	// RVA: 0x1C5EDD8 Offset: 0x1C5EDD8 VA: 0x1C5EDD8
	public AggregateSymbol GetNullable() { }

	// RVA: 0x1C6C034 Offset: 0x1C6C034 VA: 0x1C6C034
	private CType SubstType(CType typeSrc, TypeArray typeArgsCls, TypeArray typeArgsMeth, SubstTypeFlags grfst) { }

	// RVA: 0x1C6C430 Offset: 0x1C6C430 VA: 0x1C6C430
	public CType SubstType(CType typeSrc, TypeArray typeArgsCls) { }

	// RVA: 0x1C6C43C Offset: 0x1C6C43C VA: 0x1C6C43C
	private CType SubstType(CType typeSrc, TypeArray typeArgsCls, TypeArray typeArgsMeth) { }

	// RVA: 0x1C6C444 Offset: 0x1C6C444 VA: 0x1C6C444
	public TypeArray SubstTypeArray(TypeArray taSrc, SubstContext pctx) { }

	// RVA: 0x1C6C5A8 Offset: 0x1C6C5A8 VA: 0x1C6C5A8
	private TypeArray SubstTypeArray(TypeArray taSrc, TypeArray typeArgsCls, TypeArray typeArgsMeth, SubstTypeFlags grfst) { }

	// RVA: 0x1C6A9A8 Offset: 0x1C6A9A8 VA: 0x1C6A9A8
	public TypeArray SubstTypeArray(TypeArray taSrc, TypeArray typeArgsCls, TypeArray typeArgsMeth) { }

	// RVA: 0x1C6C750 Offset: 0x1C6C750 VA: 0x1C6C750
	public TypeArray SubstTypeArray(TypeArray taSrc, TypeArray typeArgsCls) { }

	// RVA: 0x1C6C110 Offset: 0x1C6C110 VA: 0x1C6C110
	private CType SubstTypeCore(CType type, SubstContext pctx) { }

	// RVA: 0x1C623A4 Offset: 0x1C623A4 VA: 0x1C623A4
	public bool SubstEqualTypes(CType typeDst, CType typeSrc, TypeArray typeArgsCls, TypeArray typeArgsMeth, SubstTypeFlags grfst) { }

	// RVA: 0x1C624B4 Offset: 0x1C624B4 VA: 0x1C624B4
	public bool SubstEqualTypeArrays(TypeArray taDst, TypeArray taSrc, TypeArray typeArgsCls, TypeArray typeArgsMeth, SubstTypeFlags grfst) { }

	// RVA: 0x1C6C77C Offset: 0x1C6C77C VA: 0x1C6C77C
	private bool SubstEqualTypesCore(CType typeDst, CType typeSrc, SubstContext pctx) { }

	// RVA: 0x1C6CBD4 Offset: 0x1C6CBD4 VA: 0x1C6CBD4
	public static bool TypeContainsType(CType type, CType typeFind) { }

	// RVA: 0x1C6CD54 Offset: 0x1C6CD54 VA: 0x1C6CD54
	public static bool TypeContainsTyVars(CType type, TypeArray typeVars) { }

	// RVA: 0x1C6CF30 Offset: 0x1C6CF30 VA: 0x1C6CF30
	public static bool ParametersContainTyVar(TypeArray params, TypeParameterType typeFind) { }

	// RVA: 0x1C68F14 Offset: 0x1C68F14 VA: 0x1C68F14
	public AggregateSymbol GetPredefAgg(PredefinedType pt) { }

	// RVA: 0x1C6CFA8 Offset: 0x1C6CFA8 VA: 0x1C6CFA8
	public TypeArray ConcatenateTypeArrays(TypeArray pTypeArray1, TypeArray pTypeArray2) { }

	// RVA: 0x1C61CAC Offset: 0x1C61CAC VA: 0x1C61CAC
	public TypeArray GetStdMethTyVarArray(int cTyVars) { }

	// RVA: 0x1C6CFC4 Offset: 0x1C6CFC4 VA: 0x1C6CFC4
	public CType SubstType(CType typeSrc, SubstContext pctx) { }

	// RVA: 0x1C6CFF0 Offset: 0x1C6CFF0 VA: 0x1C6CFF0
	public CType SubstType(CType typeSrc, AggregateType atsCls) { }

	// RVA: 0x1C6CFF8 Offset: 0x1C6CFF8 VA: 0x1C6CFF8
	public CType SubstType(CType typeSrc, AggregateType atsCls, TypeArray typeArgsMeth) { }

	// RVA: 0x1C6D018 Offset: 0x1C6D018 VA: 0x1C6D018
	public CType SubstType(CType typeSrc, CType typeCls, TypeArray typeArgsMeth) { }

	// RVA: 0x1C6D0B4 Offset: 0x1C6D0B4 VA: 0x1C6D0B4
	public TypeArray SubstTypeArray(TypeArray taSrc, AggregateType atsCls, TypeArray typeArgsMeth) { }

	// RVA: 0x1C6D0D4 Offset: 0x1C6D0D4 VA: 0x1C6D0D4
	public TypeArray SubstTypeArray(TypeArray taSrc, AggregateType atsCls) { }

	// RVA: 0x1C61730 Offset: 0x1C61730 VA: 0x1C61730
	public TypeParameterType GetStdMethTypeVar(int iv) { }

	// RVA: 0x1C6C75C Offset: 0x1C6C75C VA: 0x1C6C75C
	private TypeParameterType GetStdClsTypeVar(int iv) { }

	// RVA: 0x1C6D1D8 Offset: 0x1C6D1D8 VA: 0x1C6D1D8
	public TypeParameterType GetTypeParameter(TypeParameterSymbol pSymbol) { }

	// RVA: 0x1C6D338 Offset: 0x1C6D338 VA: 0x1C6D338
	internal bool GetBestAccessibleType(CSemanticChecker semanticChecker, BindingContext bindingContext, CType typeSrc, out CType typeDst) { }

	// RVA: 0x1C6D55C Offset: 0x1C6D55C VA: 0x1C6D55C
	private bool TryVarianceAdjustmentToGetAccessibleType(CSemanticChecker semanticChecker, BindingContext bindingContext, AggregateType typeSrc, out CType typeDst) { }

	// RVA: 0x1C6D7F0 Offset: 0x1C6D7F0 VA: 0x1C6D7F0
	private bool TryArrayVarianceAdjustmentToGetAccessibleType(CSemanticChecker semanticChecker, BindingContext bindingContext, ArrayType typeSrc, out CType typeDst) { }

	// RVA: 0x1C6D89C Offset: 0x1C6D89C VA: 0x1C6D89C
	public AggregateType get_ObjectAggregateType() { }

	// RVA: 0x1C6D94C Offset: 0x1C6D94C VA: 0x1C6D94C
	internal bool InternalsVisibleTo(Assembly assemblyThatDefinesAttribute, Assembly assemblyToCheck) { }
}

// Namespace: 
