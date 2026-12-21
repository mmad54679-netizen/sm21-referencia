// namespace: (global)
// kind: class
// source: dump.cs lines 368984-369100

internal sealed class ExpressionBinder.GroupToArgsBinder // TypeDefIndex: 6535
{
	// Fields
	private readonly ExpressionBinder _pExprBinder; // 0x10
	private bool _fCandidatesUnsupported; // 0x18
	private readonly BindingFlag _fBindFlags; // 0x1C
	private readonly ExprMemberGroup _pGroup; // 0x20
	private readonly ArgInfos _pArguments; // 0x28
	private readonly ArgInfos _pOriginalArguments; // 0x30
	private readonly bool _bHasNamedArguments; // 0x38
	private readonly AggregateType _pDelegate; // 0x40
	private AggregateType _pCurrentType; // 0x48
	private MethodOrPropertySymbol _pCurrentSym; // 0x50
	private TypeArray _pCurrentTypeArgs; // 0x58
	private TypeArray _pCurrentParameters; // 0x60
	private TypeArray _pBestParameters; // 0x68
	private int _nArgBest; // 0x70
	private readonly ExpressionBinder.GroupToArgsBinderResult _results; // 0x78
	private readonly List<CandidateFunctionMember> _methList; // 0x80
	private readonly MethPropWithInst _mpwiParamTypeConstraints; // 0x88
	private readonly MethPropWithInst _mpwiBogus; // 0x90
	private readonly MethPropWithInst _mpwiCantInferInstArg; // 0x98
	private readonly MethWithType _mwtBadArity; // 0xA0
	private Name _pInvalidSpecifiedName; // 0xA8
	private Name _pNameUsedInPositionalArgument; // 0xB0
	private Name _pDuplicateSpecifiedName; // 0xB8
	private readonly List<CType> _HiddenTypes; // 0xC0
	private bool _bArgumentsChangedForNamedOrOptionalArguments; // 0xC8

	// Methods

	// RVA: 0x20B8090 Offset: 0x20B8090 VA: 0x20B8090
	public void .ctor(ExpressionBinder exprBinder, BindingFlag bindFlags, ExprMemberGroup grp, ArgInfos args, ArgInfos originalArgs, bool bHasNamedArguments, AggregateType atsDelegate) { }

	// RVA: 0x20B8424 Offset: 0x20B8424 VA: 0x20B8424
	public bool Bind(bool bReportErrors) { }

	// RVA: 0x20B99D8 Offset: 0x20B99D8 VA: 0x20B99D8
	public ExpressionBinder.GroupToArgsBinderResult GetResultsOfBind() { }

	// RVA: 0x20B99E0 Offset: 0x20B99E0 VA: 0x20B99E0
	private SymbolLoader GetSymbolLoader() { }

	// RVA: 0x20B99FC Offset: 0x20B99FC VA: 0x20B99FC
	private CSemanticChecker GetSemanticChecker() { }

	// RVA: 0x20B9A18 Offset: 0x20B9A18 VA: 0x20B9A18
	private ErrorHandling GetErrorContext() { }

	// RVA: 0x20B9A34 Offset: 0x20B9A34 VA: 0x20B9A34
	private static CType GetTypeQualifier(ExprMemberGroup pGroup) { }

	// RVA: 0x20B84A8 Offset: 0x20B84A8 VA: 0x20B84A8
	private void LookForCandidates() { }

	// RVA: 0x20B9CD4 Offset: 0x20B9CD4 VA: 0x20B9CD4
	private void CopyArgInfos(ArgInfos src, ArgInfos dst) { }

	// RVA: 0x20B89FC Offset: 0x20B89FC VA: 0x20B89FC
	private bool GetResultOfBind(bool bReportErrors) { }

	// RVA: 0x20B9DC4 Offset: 0x20B9DC4 VA: 0x20B9DC4
	private bool ReOrderArgsForNamedArguments() { }

	// RVA: 0x20BAC78 Offset: 0x20BAC78 VA: 0x20BAC78
	internal static bool ReOrderArgsForNamedArguments(MethodOrPropertySymbol methprop, TypeArray pCurrentParameters, AggregateType pCurrentType, ExprMemberGroup pGroup, ArgInfos pArguments, TypeManager typeManager, ExprFactory exprFactory, SymbolLoader symbolLoader) { }

	// RVA: 0x20BB394 Offset: 0x20BB394 VA: 0x20BB394
	private static Expr GenerateOptionalArgument(SymbolLoader symbolLoader, ExprFactory exprFactory, MethodOrPropertySymbol methprop, CType type, int index) { }

	// RVA: 0x20BAA5C Offset: 0x20BAA5C VA: 0x20BAA5C
	private MethodOrPropertySymbol FindMostDerivedMethod(MethodOrPropertySymbol pMethProp, Expr pObject) { }

	// RVA: 0x20BB8F8 Offset: 0x20BB8F8 VA: 0x20BB8F8
	public static MethodOrPropertySymbol FindMostDerivedMethod(SymbolLoader symbolLoader, MethodOrPropertySymbol pMethProp, CType pType) { }

	// RVA: 0x20B9EDC Offset: 0x20B9EDC VA: 0x20B9EDC
	private bool HasOptionalParameters() { }

	// RVA: 0x20B9F10 Offset: 0x20B9F10 VA: 0x20B9F10
	private bool AddArgumentsForOptionalParameters() { }

	// RVA: 0x20BB280 Offset: 0x20BB280 VA: 0x20BB280
	private static Expr FindArgumentWithName(ArgInfos pArguments, Name pName) { }

	// RVA: 0x20BAAA4 Offset: 0x20BAAA4 VA: 0x20BAAA4
	private bool NamedArgumentNamesAppearInParameterList(MethodOrPropertySymbol methprop) { }

	// RVA: 0x20B9B74 Offset: 0x20B9B74 VA: 0x20B9B74
	private bool GetNextSym(CMemberLookupResults.CMethodIterator iterator) { }

	// RVA: 0x20B9A70 Offset: 0x20B9A70 VA: 0x20B9A70
	private bool ConstructExpandedParameters() { }

	// RVA: 0x20BA2B0 Offset: 0x20BA2B0 VA: 0x20BA2B0
	private ExpressionBinder.GroupToArgsBinder.Result DetermineCurrentTypeArgs() { }

	// RVA: 0x20BA48C Offset: 0x20BA48C VA: 0x20BA48C
	private bool ArgumentsAreConvertible() { }

	// RVA: 0x20BBCB4 Offset: 0x20BBCB4 VA: 0x20BBCB4
	private void UpdateArguments() { }

	// RVA: 0x20BBE70 Offset: 0x20BBE70 VA: 0x20BBE70
	private bool DoesTypeArgumentsContainErrorSym(CType var) { }

	// RVA: 0x20BA960 Offset: 0x20BA960 VA: 0x20BA960
	private void ReportErrorsOnSuccess() { }

	// RVA: 0x20B8E0C Offset: 0x20B8E0C VA: 0x20B8E0C
	private Exception ReportErrorsOnFailure() { }

	// RVA: 0x20BC124 Offset: 0x20BC124 VA: 0x20BC124
	private RuntimeBinderException ReportErrorsForBestMatching(bool bUseDelegateErrors, Name nameErr) { }
}

// Namespace: 
