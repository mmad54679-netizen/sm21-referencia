// namespace: Microsoft.CSharp.RuntimeBinder
// kind: class
// source: dump.cs lines 367477-367604

internal sealed class RuntimeBinder // TypeDefIndex: 6504
{
	// Fields
	private static readonly Lazy<RuntimeBinder> s_lazyInstance; // 0x0
	private SymbolTable _symbolTable; // 0x10
	private CSemanticChecker _semanticChecker; // 0x18
	private ExprFactory _exprFactory; // 0x20
	private BindingContext _bindingContext; // 0x28
	private ExpressionBinder _binder; // 0x30
	private readonly object _bindLock; // 0x38

	// Properties
	private SymbolLoader SymbolLoader { get; }

	// Methods

	// RVA: 0x1B83D30 Offset: 0x1B83D30 VA: 0x1B83D30
	public static RuntimeBinder GetInstance() { }

	// RVA: 0x1B8CB64 Offset: 0x1B8CB64 VA: 0x1B8CB64
	private SymbolLoader get_SymbolLoader() { }

	// RVA: 0x1B8CB80 Offset: 0x1B8CB80 VA: 0x1B8CB80
	private void .ctor() { }

	// RVA: 0x1B8CBF0 Offset: 0x1B8CBF0 VA: 0x1B8CBF0
	private void Reset() { }

	// RVA: 0x1B82C0C Offset: 0x1B82C0C VA: 0x1B82C0C
	public Expression Bind(DynamicMetaObjectBinder payload, Expression[] parameters, DynamicMetaObject[] args, out DynamicMetaObject deferredBinding) { }

	// RVA: 0x1B8CF28 Offset: 0x1B8CF28 VA: 0x1B8CF28
	private Expression BindCore(ICSharpBinder payload, Expression[] parameters, DynamicMetaObject[] args, out DynamicMetaObject deferredBinding) { }

	// RVA: 0x1B8D8C8 Offset: 0x1B8D8C8 VA: 0x1B8D8C8
	private bool DeferBinding(ICSharpBinder payload, ArgumentObject[] arguments, DynamicMetaObject[] args, LocalVariableSymbol[] locals, out DynamicMetaObject deferredBinding) { }

	// RVA: 0x1B8D190 Offset: 0x1B8D190 VA: 0x1B8D190
	private void InitializeCallingContext(ICSharpBinder payload) { }

	// RVA: 0x1B8DC4C Offset: 0x1B8DC4C VA: 0x1B8DC4C
	private Expression CreateExpressionTreeFromResult(Expression[] parameters, Scope pScope, Expr pResult) { }

	// RVA: 0x1B8E0E4 Offset: 0x1B8E0E4 VA: 0x1B8E0E4
	private Type GetArgumentType(ICSharpBinder p, CSharpArgumentInfo argInfo, Expression param, DynamicMetaObject arg, int index) { }

	// RVA: 0x1B8D388 Offset: 0x1B8D388 VA: 0x1B8D388
	private ArgumentObject[] CreateArgumentArray(ICSharpBinder payload, Expression[] parameters, DynamicMetaObject[] args) { }

	// RVA: 0x1B84B74 Offset: 0x1B84B74 VA: 0x1B84B74
	internal static void PopulateSymbolTableWithPayloadInformation(SymbolTable symbolTable, ICSharpInvokeOrInvokeMemberBinder callOrInvoke, Type callingType, ArgumentObject[] arguments) { }

	// RVA: 0x1B8D524 Offset: 0x1B8D524 VA: 0x1B8D524
	private void AddConversionsForArguments(ArgumentObject[] arguments) { }

	// RVA: 0x1B84AA0 Offset: 0x1B84AA0 VA: 0x1B84AA0
	internal Expr DispatchPayload(ICSharpInvokeOrInvokeMemberBinder payload, ArgumentObject[] arguments, LocalVariableSymbol[] locals) { }

	// RVA: 0x1B8D5C0 Offset: 0x1B8D5C0 VA: 0x1B8D5C0
	private LocalVariableSymbol[] PopulateLocalScope(ICSharpBinder payload, Scope pScope, ArgumentObject[] arguments, Expression[] parameterExpressions) { }

	// RVA: 0x1B8DF10 Offset: 0x1B8DF10 VA: 0x1B8DF10
	private ExprBoundLambda GenerateBoundLambda(Scope pScope, Expr call) { }

	// RVA: 0x1B8ED80 Offset: 0x1B8ED80 VA: 0x1B8ED80
	private Expr CreateLocal(Type type, bool bIsOut, LocalVariableSymbol local) { }

	// RVA: 0x1B83F90 Offset: 0x1B83F90 VA: 0x1B83F90
	internal Expr CreateArgumentListEXPR(ArgumentObject[] arguments, LocalVariableSymbol[] locals, int startIndex, int endIndex) { }

	// RVA: 0x1B8EEB0 Offset: 0x1B8EEB0 VA: 0x1B8EEB0
	private Expr CreateArgumentEXPR(ArgumentObject argument, LocalVariableSymbol local) { }

	// RVA: 0x1B8F0A8 Offset: 0x1B8F0A8 VA: 0x1B8F0A8
	private ExprMemberGroup CreateMemberGroupEXPR(string Name, Type[] typeArguments, Expr callingObject, SYMKIND kind) { }

	// RVA: 0x1B8FCC8 Offset: 0x1B8FCC8 VA: 0x1B8FCC8
	private Expr CreateProperty(SymWithType swt, Expr callingObject, BindingFlag flags) { }

	// RVA: 0x1B8FDE0 Offset: 0x1B8FDE0 VA: 0x1B8FDE0
	private Expr CreateIndexer(SymWithType swt, Expr callingObject, Expr arguments, BindingFlag bindFlags) { }

	// RVA: 0x1B90274 Offset: 0x1B90274 VA: 0x1B90274
	private Expr CreateArray(Expr callingObject, Expr optionalIndexerArguments) { }

	// RVA: 0x1B90290 Offset: 0x1B90290 VA: 0x1B90290
	private Expr CreateField(SymWithType swt, Expr callingObject) { }

	// RVA: 0x1B8DCB8 Offset: 0x1B8DCB8 VA: 0x1B8DCB8
	private Expr CreateCallingObjectForCall(ICSharpInvokeOrInvokeMemberBinder payload, ArgumentObject[] arguments, LocalVariableSymbol[] locals) { }

	// RVA: 0x1B8E298 Offset: 0x1B8E298 VA: 0x1B8E298
	private Expr BindCall(ICSharpInvokeOrInvokeMemberBinder payload, Expr callingObject, ArgumentObject[] arguments, LocalVariableSymbol[] locals) { }

	// RVA: 0x1B90374 Offset: 0x1B90374 VA: 0x1B90374
	private Expr BindWinRTEventAccessor(EventWithType ewt, Expr callingObject, ArgumentObject[] arguments, LocalVariableSymbol[] locals, bool isAddAccessor) { }

	// RVA: 0x1B908D0 Offset: 0x1B908D0 VA: 0x1B908D0
	private static void CheckForConditionalMethodError(Expr pExpr) { }

	// RVA: 0x1B8FED0 Offset: 0x1B8FED0 VA: 0x1B8FED0
	private Expr ReorderArgumentsForNamedAndOptional(Expr callingObject, Expr pResult) { }

	// RVA: 0x1B90A14 Offset: 0x1B90A14 VA: 0x1B90A14
	private Expr StripNamedArgument(Expr pArg) { }

	// RVA: 0x1B90AB8 Offset: 0x1B90AB8 VA: 0x1B90AB8
	private Expr StripNamedArguments(Expr pArg) { }

	// RVA: 0x1B8409C Offset: 0x1B8409C VA: 0x1B8409C
	internal Expr BindProperty(ICSharpBinder payload, ArgumentObject argument, LocalVariableSymbol local, Expr optionalIndexerArguments) { }

	// RVA: 0x1B83A88 Offset: 0x1B83A88 VA: 0x1B83A88
	internal Expr BindImplicitConversion(ArgumentObject[] arguments, Type returnType, LocalVariableSymbol[] locals, bool bIsArrayCreationConversion) { }

	// RVA: 0x1B83BC8 Offset: 0x1B83BC8 VA: 0x1B83BC8
	internal Expr BindExplicitConversion(ArgumentObject[] arguments, Type returnType, LocalVariableSymbol[] locals) { }

	// RVA: 0x1B857CC Offset: 0x1B857CC VA: 0x1B857CC
	internal Expr BindAssignment(ICSharpBinder payload, ArgumentObject[] arguments, LocalVariableSymbol[] locals) { }

	// RVA: 0x1B90B80 Offset: 0x1B90B80 VA: 0x1B90B80
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE10DBC Offset: 0xE10DBC VA: 0xE10DBC
[Serializable]
