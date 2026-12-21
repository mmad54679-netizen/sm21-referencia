// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 368445-368834

internal sealed class ExpressionBinder // TypeDefIndex: 6529
{
	// Fields
	private static readonly byte[][] s_betterConversionTable; // 0x0
	private static readonly ErrorCode[] s_ReadOnlyLocalErrors; // 0x8
	private static readonly ErrorCode[] s_ReadOnlyErrors; // 0x10
	private static readonly byte[][] s_simpleTypeConversions; // 0x18
	private static readonly byte[][] s_simpleTypeBetter; // 0x20
	private BindingContext Context; // 0x10
	private CNullable m_nullable; // 0x18
	private static readonly PredefinedType[] s_rgptIntOp; // 0x28
	private static readonly PredefinedName[] s_EK2NAME; // 0x30
	private readonly ExpressionBinder.BinOpSig[] g_binopSignatures; // 0x20
	private readonly ExpressionBinder.UnaOpSig[] g_rguos; // 0x28

	// Properties
	private SymbolLoader SymbolLoader { get; }
	private CSemanticChecker SemanticChecker { get; }
	private ErrorHandling ErrorContext { get; }
	private TypeManager TypeManager { get; }
	private ExprFactory ExprFactory { get; }
	private CType VoidType { get; }

	// Methods

	// RVA: 0x1CCC664 Offset: 0x1CCC664 VA: 0x1CCC664
	private BetterType WhichMethodIsBetterTieBreaker(CandidateFunctionMember node1, CandidateFunctionMember node2, CType pTypeThrough, ArgInfos args) { }

	// RVA: 0x1CCCB88 Offset: 0x1CCCB88 VA: 0x1CCCB88
	private static int FindName(List<Name> names, Name name) { }

	// RVA: 0x1CCC844 Offset: 0x1CCC844 VA: 0x1CCC844
	private TypeArray RearrangeNamedArguments(TypeArray pta, MethPropWithInst mpwi, CType pTypeThrough, ArgInfos args) { }

	// RVA: 0x1CCCC0C Offset: 0x1CCCC0C VA: 0x1CCCC0C
	private BetterType WhichMethodIsBetter(CandidateFunctionMember node1, CandidateFunctionMember node2, CType pTypeThrough, ArgInfos args) { }

	// RVA: 0x1CCCEC8 Offset: 0x1CCCEC8 VA: 0x1CCCEC8
	private BetterType WhichConversionIsBetter(CType argType, CType p1, CType p2) { }

	// RVA: 0x1CCD064 Offset: 0x1CCD064 VA: 0x1CCD064
	private CandidateFunctionMember FindBestMethod(List<CandidateFunctionMember> list, CType pTypeThrough, ArgInfos args, out CandidateFunctionMember methAmbig1, out CandidateFunctionMember methAmbig2) { }

	// RVA: 0x1CCD34C Offset: 0x1CCD34C VA: 0x1CCD34C
	private RuntimeBinderException ReportLocalError(LocalVariableSymbol local, CheckLvalueKind kind, bool isNested) { }

	// RVA: 0x1CCD4B4 Offset: 0x1CCD4B4 VA: 0x1CCD4B4
	private RuntimeBinderException ReportReadOnlyError(ExprField field, CheckLvalueKind kind, bool isNested) { }

	// RVA: 0x1CCD6C8 Offset: 0x1CCD6C8 VA: 0x1CCD6C8
	private void TryReportLvalueFailure(Expr expr, CheckLvalueKind kind) { }

	// RVA: 0x1CCD9D4 Offset: 0x1CCD9D4 VA: 0x1CCD9D4
	private static void RoundToFloat(double d, out float f) { }

	// RVA: 0x1CCD9E0 Offset: 0x1CCD9E0 VA: 0x1CCD9E0
	private static long I64(long x) { }

	// RVA: 0x1CCD9E4 Offset: 0x1CCD9E4 VA: 0x1CCD9E4
	private static long I64(ulong x) { }

	// RVA: 0x1CCD9E8 Offset: 0x1CCD9E8 VA: 0x1CCD9E8
	private static ConvKind GetConvKind(PredefinedType ptSrc, PredefinedType ptDst) { }

	// RVA: 0x1CCDAE8 Offset: 0x1CCDAE8 VA: 0x1CCDAE8
	private static bool isUserDefinedConversion(PredefinedType ptSrc, PredefinedType ptDst) { }

	// RVA: 0x1CCDBB8 Offset: 0x1CCDBB8 VA: 0x1CCDBB8
	private bool canConvert(CType src, CType dest, CONVERTTYPE flags) { }

	// RVA: 0x1CCD05C Offset: 0x1CCD05C VA: 0x1CCD05C
	public bool canConvert(CType src, CType dest) { }

	// RVA: 0x1CCDCD4 Offset: 0x1CCDCD4 VA: 0x1CCDCD4
	private bool canConvert(Expr expr, CType dest) { }

	// RVA: 0x1CCDCDC Offset: 0x1CCDCDC VA: 0x1CCDCDC
	private bool canConvert(Expr expr, CType dest, CONVERTTYPE flags) { }

	// RVA: 0x1CCDD3C Offset: 0x1CCDD3C VA: 0x1CCDD3C
	private Expr mustConvertCore(Expr expr, ExprClass destExpr) { }

	// RVA: 0x1CCDD44 Offset: 0x1CCDD44 VA: 0x1CCDD44
	private Expr mustConvertCore(Expr expr, ExprClass destExpr, CONVERTTYPE flags) { }

	// RVA: 0x1CCE34C Offset: 0x1CCE34C VA: 0x1CCE34C
	public Expr tryConvert(Expr expr, CType dest) { }

	// RVA: 0x1CCE354 Offset: 0x1CCE354 VA: 0x1CCE354
	private Expr tryConvert(Expr expr, CType dest, CONVERTTYPE flags) { }

	// RVA: 0x1CCE3F4 Offset: 0x1CCE3F4 VA: 0x1CCE3F4
	public Expr mustConvert(Expr expr, CType dest) { }

	// RVA: 0x1CCE3FC Offset: 0x1CCE3FC VA: 0x1CCE3FC
	private Expr mustConvert(Expr expr, CType dest, CONVERTTYPE flags) { }

	// RVA: 0x1CCE454 Offset: 0x1CCE454 VA: 0x1CCE454
	private Expr mustConvert(Expr expr, ExprClass dest, CONVERTTYPE flags) { }

	// RVA: 0x1CCE458 Offset: 0x1CCE458 VA: 0x1CCE458
	private Expr mustCastCore(Expr expr, ExprClass destExpr, CONVERTTYPE flags) { }

	// RVA: 0x1CCEBA4 Offset: 0x1CCEBA4 VA: 0x1CCEBA4
	private void CantConvert(Expr expr, CType dest) { }

	// RVA: 0x1CCED10 Offset: 0x1CCED10 VA: 0x1CCED10
	public Expr mustCast(Expr expr, CType dest) { }

	// RVA: 0x1CCED18 Offset: 0x1CCED18 VA: 0x1CCED18
	public Expr mustCast(Expr expr, CType dest, CONVERTTYPE flags) { }

	// RVA: 0x1CCE2E8 Offset: 0x1CCE2E8 VA: 0x1CCE2E8
	private bool canCast(CType src, CType dest, CONVERTTYPE flags) { }

	// RVA: 0x1CCDC30 Offset: 0x1CCDC30 VA: 0x1CCDC30
	private bool BindImplicitConversion(Expr pSourceExpr, CType pSourceType, ExprClass pDestinationTypeExpr, CType pDestinationTypeForLambdaErrorReporting, CONVERTTYPE flags) { }

	// RVA: 0x1CCE17C Offset: 0x1CCE17C VA: 0x1CCE17C
	private bool BindImplicitConversion(Expr pSourceExpr, CType pSourceType, ExprClass pDestinationTypeExpr, CType pDestinationTypeForLambdaErrorReporting, out Expr ppDestinationExpr, CONVERTTYPE flags) { }

	// RVA: 0x1CCEE2C Offset: 0x1CCEE2C VA: 0x1CCEE2C
	private bool BindImplicitConversion(Expr pSourceExpr, CType pSourceType, ExprClass pDestinationTypeExpr, CType pDestinationTypeForLambdaErrorReporting, bool needsExprDest, out Expr ppDestinationExpr, CONVERTTYPE flags) { }

	// RVA: 0x1CCEEF8 Offset: 0x1CCEEF8 VA: 0x1CCEEF8
	private bool BindExplicitConversion(Expr pSourceExpr, CType pSourceType, ExprClass pDestinationTypeExpr, CType pDestinationTypeForLambdaErrorReporting, bool needsExprDest, out Expr ppDestinationExpr, CONVERTTYPE flags) { }

	// RVA: 0x1CCEA10 Offset: 0x1CCEA10 VA: 0x1CCEA10
	private bool BindExplicitConversion(Expr pSourceExpr, CType pSourceType, ExprClass pDestinationTypeExpr, CType pDestinationTypeForLambdaErrorReporting, out Expr ppDestinationExpr, CONVERTTYPE flags) { }

	// RVA: 0x1CCED70 Offset: 0x1CCED70 VA: 0x1CCED70
	private bool BindExplicitConversion(Expr pSourceExpr, CType pSourceType, ExprClass pDestinationTypeExpr, CType pDestinationTypeForLambdaErrorReporting, CONVERTTYPE flags) { }

	// RVA: 0x1CCEFDC Offset: 0x1CCEFDC VA: 0x1CCEFDC
	private bool bindUserDefinedConversion(Expr exprSrc, CType typeSrc, CType typeDst, bool needExprDest, out Expr pexprDst, bool fImplicitOnly) { }

	// RVA: 0x1CD0324 Offset: 0x1CD0324 VA: 0x1CD0324
	private Expr HandleAmbiguity(Expr exprSrc, CType typeSrc, CType typeDst, List<UdConvInfo> prguci, int iuciBestSrc, int iuciBestDst) { }

	// RVA: 0x1CD04E4 Offset: 0x1CD04E4 VA: 0x1CD04E4
	private void MarkAsIntermediateConversion(Expr pExpr) { }

	// RVA: 0x1CD05A0 Offset: 0x1CD05A0 VA: 0x1CD05A0
	private Expr BindUDConversionCore(Expr pFrom, CType pTypeFrom, CType pTypeTo, CType pTypeDestination, MethWithInst mwiBest) { }

	// RVA: 0x1CD05E0 Offset: 0x1CD05E0 VA: 0x1CD05E0
	private Expr BindUDConversionCore(Expr pFrom, CType pTypeFrom, CType pTypeTo, CType pTypeDestination, MethWithInst mwiBest, out Expr ppTransformedArgument) { }

	// RVA: 0x1CD06CC Offset: 0x1CD06CC VA: 0x1CD06CC
	private ConstCastResult bindConstantCast(Expr exprSrc, ExprClass exprTypeDest, bool needExprDest, out Expr pexprDest, bool explicitConversion) { }

	// RVA: 0x1CD0204 Offset: 0x1CD0204 VA: 0x1CD0204
	private int CompareSrcTypesBased(CType type1, bool fImplicit1, CType type2, bool fImplicit2) { }

	// RVA: 0x1CD0294 Offset: 0x1CD0294 VA: 0x1CD0294
	private int CompareDstTypesBased(CType type1, bool fImplicit1, CType type2, bool fImplicit2) { }

	// RVA: 0x1CD0B34 Offset: 0x1CD0B34 VA: 0x1CD0B34
	private Expr bindDecimalConstCast(ExprClass exprDestType, CType srcType, ExprConstant src) { }

	// RVA: 0x1CCEAE0 Offset: 0x1CCEAE0 VA: 0x1CCEAE0
	private bool canExplicitConversionBeBoundInUncheckedContext(Expr exprSrc, CType typeSrc, ExprClass typeDest, CONVERTTYPE flags) { }

	// RVA: 0x1CD27C8 Offset: 0x1CD27C8 VA: 0x1CD27C8
	public BindingContext GetContext() { }

	// RVA: 0x1CD1774 Offset: 0x1CD1774 VA: 0x1CD1774
	public void .ctor(BindingContext context) { }

	// RVA: 0x1CCCBF0 Offset: 0x1CCCBF0 VA: 0x1CCCBF0
	private SymbolLoader GetSymbolLoader() { }

	// RVA: 0x1CD05C4 Offset: 0x1CD05C4 VA: 0x1CD05C4
	private SymbolLoader get_SymbolLoader() { }

	// RVA: 0x1CCE9F4 Offset: 0x1CCE9F4 VA: 0x1CCE9F4
	private CSemanticChecker get_SemanticChecker() { }

	// RVA: 0x1CD27F0 Offset: 0x1CD27F0 VA: 0x1CD27F0
	public CSemanticChecker GetSemanticChecker() { }

	// RVA: 0x1CCD48C Offset: 0x1CCD48C VA: 0x1CCD48C
	private ErrorHandling get_ErrorContext() { }

	// RVA: 0x1CD27D0 Offset: 0x1CD27D0 VA: 0x1CD27D0
	private ErrorHandling GetErrorContext() { }

	// RVA: 0x1CCC81C Offset: 0x1CCC81C VA: 0x1CCC81C
	private BSYMMGR GetGlobalSymbols() { }

	// RVA: 0x1CD0078 Offset: 0x1CD0078 VA: 0x1CD0078
	private TypeManager GetTypes() { }

	// RVA: 0x1CD280C Offset: 0x1CD280C VA: 0x1CD280C
	private TypeManager get_TypeManager() { }

	// RVA: 0x1CD27D4 Offset: 0x1CD27D4 VA: 0x1CD27D4
	private ExprFactory GetExprFactory() { }

	// RVA: 0x1CCDC14 Offset: 0x1CCDC14 VA: 0x1CCDC14
	private ExprFactory get_ExprFactory() { }

	// RVA: 0x1CD2834 Offset: 0x1CD2834 VA: 0x1CD2834
	private AggregateType GetPredefindType(PredefinedType pt) { }

	// RVA: 0x1CD285C Offset: 0x1CD285C VA: 0x1CD285C
	private CType get_VoidType() { }

	// RVA: 0x1CD2890 Offset: 0x1CD2890 VA: 0x1CD2890
	private CType getVoidType() { }

	// RVA: 0x1CD2894 Offset: 0x1CD2894 VA: 0x1CD2894
	private Expr GenerateAssignmentConversion(Expr op1, Expr op2, bool allowExplicit) { }

	// RVA: 0x1CD2904 Offset: 0x1CD2904 VA: 0x1CD2904
	public Expr BindAssignment(Expr op1, Expr op2, bool allowExplicit) { }

	// RVA: 0x1CD2D08 Offset: 0x1CD2D08 VA: 0x1CD2D08
	internal Expr BindArrayIndexCore(Expr pOp1, Expr pOp2) { }

	// RVA: 0x1CD31EC Offset: 0x1CD31EC VA: 0x1CD31EC
	private void bindSimpleCast(Expr exprSrc, ExprClass typeDest, out Expr pexprDest) { }

	// RVA: 0x1CD31F4 Offset: 0x1CD31F4 VA: 0x1CD31F4
	private void bindSimpleCast(Expr exprSrc, ExprClass exprTypeDest, out Expr pexprDest, EXPRFLAG exprFlags) { }

	// RVA: 0x1CD3354 Offset: 0x1CD3354 VA: 0x1CD3354
	private ExprCall BindToMethod(MethWithInst mwi, Expr pArguments, ExprMemberGroup pMemGroup, MemLookFlags flags) { }

	// RVA: 0x1CD3CCC Offset: 0x1CD3CCC VA: 0x1CD3CCC
	internal Expr BindToField(Expr pOptionalObject, FieldWithType fwt, BindingFlag bindFlags) { }

	// RVA: 0x1CD4270 Offset: 0x1CD4270 VA: 0x1CD4270
	internal Expr BindToProperty(Expr pObject, PropWithType pwt, BindingFlag bindFlags, Expr args, AggregateType pOtherType, ExprMemberGroup pMemGroup) { }

	// RVA: 0x1CD49B4 Offset: 0x1CD49B4 VA: 0x1CD49B4
	private bool BindMethodGroupToArgumentsCore(out ExpressionBinder.GroupToArgsBinderResult pResults, BindingFlag bindFlags, ExprMemberGroup grp, ref Expr args, int carg, bool bHasNamedArgumentSpecifiers) { }

	// RVA: 0x1CD4C94 Offset: 0x1CD4C94 VA: 0x1CD4C94
	internal Expr BindMethodGroupToArguments(BindingFlag bindFlags, ExprMemberGroup grp, Expr args) { }

	// RVA: 0x1CD4F1C Offset: 0x1CD4F1C VA: 0x1CD4F1C
	private bool VerifyNamedArgumentsAfterFixed(Expr args) { }

	// RVA: 0x1CD5038 Offset: 0x1CD5038 VA: 0x1CD5038
	private ExprOperator BadOperatorTypesError(ExpressionKind ek, Expr pOperand1, Expr pOperand2) { }

	// RVA: 0x1CD5040 Offset: 0x1CD5040 VA: 0x1CD5040
	private ExprOperator BadOperatorTypesError(ExpressionKind ek, Expr pOperand1, Expr pOperand2, CType pTypeErr) { }

	// RVA: 0x1CD531C Offset: 0x1CD531C VA: 0x1CD531C
	private Expr UnwrapExpression(Expr pExpression) { }

	// RVA: 0x1CCD9B0 Offset: 0x1CCD9B0 VA: 0x1CCD9B0
	private static ErrorCode GetStandardLvalueError(CheckLvalueKind kind) { }

	// RVA: 0x1CD5390 Offset: 0x1CD5390 VA: 0x1CD5390
	private void CheckLvalueProp(ExprProperty prop) { }

	// RVA: 0x1CD53BC Offset: 0x1CD53BC VA: 0x1CD53BC
	private void CheckPropertyAccess(MethWithType mwt, PropWithType pwtSlot, CType type) { }

	// RVA: 0x1CD299C Offset: 0x1CD299C VA: 0x1CD299C
	private bool checkLvalue(Expr expr, CheckLvalueKind kind) { }

	// RVA: 0x1CD34DC Offset: 0x1CD34DC VA: 0x1CD34DC
	private void PostBindMethod(ref MethWithInst pMWI, Expr pObject) { }

	// RVA: 0x1CD47E0 Offset: 0x1CD47E0 VA: 0x1CD47E0
	private void PostBindProperty(PropWithType pwt, Expr pObject, out MethWithType pmwtGet, out MethWithType pmwtSet) { }

	// RVA: 0x1CD3644 Offset: 0x1CD3644 VA: 0x1CD3644
	private Expr AdjustMemberObject(SymWithType swt, Expr pObject, out bool pfConstrained) { }

	// RVA: 0x1CD58D0 Offset: 0x1CD58D0 VA: 0x1CD58D0
	private bool IsMatchingStatic(SymWithType swt, Expr pObject) { }

	// RVA: 0x1CD4228 Offset: 0x1CD4228 VA: 0x1CD4228
	private bool objectIsLvalue(Expr pObject) { }

	// RVA: 0x1CD56EC Offset: 0x1CD56EC VA: 0x1CD56EC
	private static void RemapToOverride(SymbolLoader symbolLoader, SymWithType pswt, CType typeObj) { }

	// RVA: 0x1CD3A88 Offset: 0x1CD3A88 VA: 0x1CD3A88
	private void verifyMethodArgs(IExprWithArgs call, CType callingObjectType) { }

	// RVA: 0x1CD5998 Offset: 0x1CD5998 VA: 0x1CD5998
	private void AdjustCallArgumentsForParams(CType callingObjectType, CType type, MethodOrPropertySymbol mp, TypeArray pTypeArgs, Expr argsPtr, out Expr newArgs) { }

	// RVA: 0x1CD5618 Offset: 0x1CD5618 VA: 0x1CD5618
	private void markFieldAssigned(Expr expr) { }

	// RVA: 0x1CD2E84 Offset: 0x1CD2E84 VA: 0x1CD2E84
	internal CType ChooseArrayIndexType(Expr args) { }

	// RVA: 0x1CD4AF0 Offset: 0x1CD4AF0 VA: 0x1CD4AF0
	internal void FillInArgInfoFromArgList(ArgInfos argInfo, Expr args) { }

	// RVA: 0x1CD6158 Offset: 0x1CD6158 VA: 0x1CD6158
	private bool TryGetExpandedParams(TypeArray params, int count, out TypeArray ppExpandedParams) { }

	// RVA: 0x1CD6374 Offset: 0x1CD6374 VA: 0x1CD6374
	public static bool IsMethPropCallable(MethodOrPropertySymbol sym, bool requireUC) { }

	// RVA: 0x1CD007C Offset: 0x1CD007C VA: 0x1CD007C
	private bool isConvInTable(List<UdConvInfo> convTable, MethodSymbol meth, AggregateType ats, bool fSrc, bool fDst) { }

	// RVA: 0x1CD63BC Offset: 0x1CD63BC VA: 0x1CD63BC
	private static bool isConstantInRange(ExprConstant exprSrc, CType typeDest) { }

	// RVA: 0x1CD13C8 Offset: 0x1CD13C8 VA: 0x1CD13C8
	private static bool isConstantInRange(ExprConstant exprSrc, CType typeDest, bool realsOk) { }

	// RVA: 0x1CCE23C Offset: 0x1CCE23C VA: 0x1CCE23C
	private void checkUnsafe(CType type) { }

	// RVA: 0x1CD4998 Offset: 0x1CD4998 VA: 0x1CD4998
	private AggregateDeclaration ContextForMemberLookup() { }

	// RVA: 0x1CD2CE4 Offset: 0x1CD2CE4 VA: 0x1CD2CE4
	private ExprAssignment GenerateOptimizedAssignment(Expr op1, Expr op2) { }

	// RVA: 0x1CD4E5C Offset: 0x1CD4E5C VA: 0x1CD4E5C
	internal static int CountArguments(Expr args, out bool typeErrors) { }

	// RVA: 0x1CD6434 Offset: 0x1CD6434 VA: 0x1CD6434
	private Expr BindNubValue(Expr exprSrc) { }

	// RVA: 0x1CD6450 Offset: 0x1CD6450 VA: 0x1CD6450
	private ExprCall BindNubNew(Expr exprSrc) { }

	// RVA: 0x1CD646C Offset: 0x1CD646C VA: 0x1CD646C
	private ExprOperator BindIntBinOp(ExpressionKind ek, EXPRFLAG flags, Expr arg1, Expr arg2) { }

	// RVA: 0x1CD65B4 Offset: 0x1CD65B4 VA: 0x1CD65B4
	private ExprOperator BindIntUnaOp(ExpressionKind ek, EXPRFLAG flags, Expr arg) { }

	// RVA: 0x1CD6614 Offset: 0x1CD6614 VA: 0x1CD6614
	private ExprOperator BindRealBinOp(ExpressionKind ek, EXPRFLAG flags, Expr arg1, Expr arg2) { }

	// RVA: 0x1CD66A8 Offset: 0x1CD66A8 VA: 0x1CD66A8
	private ExprOperator BindRealUnaOp(ExpressionKind ek, EXPRFLAG flags, Expr arg) { }

	// RVA: 0x1CD66B0 Offset: 0x1CD66B0 VA: 0x1CD66B0
	private ExprBinOp BindDecBinOp(ExpressionKind ek, EXPRFLAG flags, Expr arg1, Expr arg2) { }

	// RVA: 0x1CD6734 Offset: 0x1CD6734 VA: 0x1CD6734
	private ExprUnaryOp BindDecUnaOp(ExpressionKind ek, EXPRFLAG flags, Expr arg) { }

	// RVA: 0x1CD6954 Offset: 0x1CD6954 VA: 0x1CD6954
	private Expr BindStrBinOp(ExpressionKind ek, EXPRFLAG flags, Expr arg1, Expr arg2) { }

	// RVA: 0x1CD6984 Offset: 0x1CD6984 VA: 0x1CD6984
	private ExprBinOp BindShiftOp(ExpressionKind ek, EXPRFLAG flags, Expr arg1, Expr arg2) { }

	// RVA: 0x1CD69EC Offset: 0x1CD69EC VA: 0x1CD69EC
	private ExprBinOp BindBoolBinOp(ExpressionKind ek, EXPRFLAG flags, Expr arg1, Expr arg2) { }

	// RVA: 0x1CD6A44 Offset: 0x1CD6A44 VA: 0x1CD6A44
	private Expr BindLiftedBoolBitwiseOp(ExpressionKind ek, EXPRFLAG flags, Expr expr1, Expr expr2) { }

	// RVA: 0x1CD6A4C Offset: 0x1CD6A4C VA: 0x1CD6A4C
	private Expr BindBoolUnaOp(ExpressionKind ek, EXPRFLAG flags, Expr arg) { }

	// RVA: 0x1CD6B50 Offset: 0x1CD6B50 VA: 0x1CD6B50
	private ExprBinOp BindStrCmpOp(ExpressionKind ek, EXPRFLAG flags, Expr arg1, Expr arg2) { }

	// RVA: 0x1CD64D8 Offset: 0x1CD64D8 VA: 0x1CD64D8
	private ExprOperator BindIntOp(ExpressionKind kind, EXPRFLAG flags, Expr op1, Expr op2, PredefinedType ptOp) { }

	// RVA: 0x1CD6D68 Offset: 0x1CD6D68 VA: 0x1CD6D68
	private ExprOperator BindIntegerNeg(EXPRFLAG flags, Expr op, PredefinedType ptOp) { }

	// RVA: 0x1CD6618 Offset: 0x1CD6618 VA: 0x1CD6618
	private ExprOperator bindFloatOp(ExpressionKind kind, EXPRFLAG flags, Expr op1, Expr op2) { }

	// RVA: 0x1CD6960 Offset: 0x1CD6960 VA: 0x1CD6960
	private ExprConcat bindStringConcat(Expr op1, Expr op2) { }

	// RVA: 0x1CD6BB8 Offset: 0x1CD6BB8 VA: 0x1CD6BB8
	private ExprBinOp CreateBinopForPredefMethodCall(ExpressionKind ek, PREDEFMETH predefMeth, CType RetType, Expr arg1, Expr arg2) { }

	// RVA: 0x1CD67B4 Offset: 0x1CD67B4 VA: 0x1CD67B4
	private ExprUnaryOp CreateUnaryOpForPredefMethodCall(ExpressionKind ek, PREDEFMETH predefMeth, CType pRetType, Expr pArg) { }

	// RVA: 0x1CD6E44 Offset: 0x1CD6E44 VA: 0x1CD6E44
	private static void .cctor() { }
}

// Namespace: 
