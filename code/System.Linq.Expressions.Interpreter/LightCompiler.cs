// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 252677-252983

internal sealed class LightCompiler // TypeDefIndex: 3482
{
	// Fields
	private readonly InstructionList _instructions; // 0x10
	private readonly LocalVariables _locals; // 0x18
	private readonly List<DebugInfo> _debugInfos; // 0x20
	private readonly HybridReferenceDictionary<LabelTarget, LabelInfo> _treeLabels; // 0x28
	private LabelScopeInfo _labelBlock; // 0x30
	private readonly Stack<ParameterExpression> _exceptionForRethrowStack; // 0x38
	private readonly LightCompiler _parent; // 0x40
	private readonly StackGuard _guard; // 0x48
	private static readonly LocalDefinition[] s_emptyLocals; // 0x0

	// Properties
	public InstructionList Instructions { get; }

	// Methods

	// RVA: 0x1F6487C Offset: 0x1F6487C VA: 0x1F6487C
	public void .ctor() { }

	// RVA: 0x1F64A38 Offset: 0x1F64A38 VA: 0x1F64A38
	private void .ctor(LightCompiler parent) { }

	// RVA: 0x1F64A60 Offset: 0x1F64A60 VA: 0x1F64A60
	public InstructionList get_Instructions() { }

	// RVA: 0x1F64A68 Offset: 0x1F64A68 VA: 0x1F64A68
	public LightDelegateCreator CompileTop(LambdaExpression node) { }

	// RVA: 0x1F64E88 Offset: 0x1F64E88 VA: 0x1F64E88
	private Interpreter MakeInterpreter(string lambdaName) { }

	// RVA: 0x1F65154 Offset: 0x1F65154 VA: 0x1F65154
	private void CompileConstantExpression(Expression expr) { }

	// RVA: 0x1F65210 Offset: 0x1F65210 VA: 0x1F65210
	private void CompileDefaultExpression(Expression expr) { }

	// RVA: 0x1F65250 Offset: 0x1F65250 VA: 0x1F65250
	private void CompileDefaultExpression(Type type) { }

	// RVA: 0x1F6535C Offset: 0x1F6535C VA: 0x1F6535C
	private LocalVariable EnsureAvailableForClosure(ParameterExpression expr) { }

	// RVA: 0x1F657B4 Offset: 0x1F657B4 VA: 0x1F657B4
	private LocalVariable ResolveLocal(ParameterExpression variable) { }

	// RVA: 0x1F65810 Offset: 0x1F65810 VA: 0x1F65810
	private void CompileGetVariable(ParameterExpression variable) { }

	// RVA: 0x1F658C0 Offset: 0x1F658C0 VA: 0x1F658C0
	private void EmitCopyValueType(Type valueType) { }

	// RVA: 0x1F65854 Offset: 0x1F65854 VA: 0x1F65854
	private void LoadLocalNoValueTypeCopy(ParameterExpression variable) { }

	// RVA: 0x1F65968 Offset: 0x1F65968 VA: 0x1F65968
	private bool MaybeMutableValueType(Type type) { }

	// RVA: 0x1F659D0 Offset: 0x1F659D0 VA: 0x1F659D0
	private void CompileGetBoxedVariable(ParameterExpression variable) { }

	// RVA: 0x1F65A20 Offset: 0x1F65A20 VA: 0x1F65A20
	private void CompileSetVariable(ParameterExpression variable, bool isVoid) { }

	// RVA: 0x1F65AB4 Offset: 0x1F65AB4 VA: 0x1F65AB4
	private void CompileParameterExpression(Expression expr) { }

	// RVA: 0x1F65B48 Offset: 0x1F65B48 VA: 0x1F65B48
	private void CompileBlockExpression(Expression expr, bool asVoid) { }

	// RVA: 0x1F65C80 Offset: 0x1F65C80 VA: 0x1F65C80
	private LocalDefinition[] CompileBlockStart(BlockExpression node) { }

	// RVA: 0x1F66060 Offset: 0x1F66060 VA: 0x1F66060
	private void CompileBlockEnd(LocalDefinition[] locals) { }

	// RVA: 0x1F66364 Offset: 0x1F66364 VA: 0x1F66364
	private void CompileIndexExpression(Expression expr) { }

	// RVA: 0x1F66440 Offset: 0x1F66440 VA: 0x1F66440
	private void EmitIndexGet(IndexExpression index) { }

	// RVA: 0x1F66544 Offset: 0x1F66544 VA: 0x1F66544
	private void CompileIndexAssignment(BinaryExpression node, bool asVoid) { }

	// RVA: 0x1F667F4 Offset: 0x1F667F4 VA: 0x1F667F4
	private void CompileMemberAssignment(BinaryExpression node, bool asVoid) { }

	// RVA: 0x1F668C4 Offset: 0x1F668C4 VA: 0x1F668C4
	private void CompileMemberAssignment(bool asVoid, MemberInfo refMember, Expression value, bool forBinding) { }

	// RVA: 0x1F66C44 Offset: 0x1F66C44 VA: 0x1F66C44
	private void CompileVariableAssignment(BinaryExpression node, bool asVoid) { }

	// RVA: 0x1F66CF8 Offset: 0x1F66CF8 VA: 0x1F66CF8
	private void CompileAssignBinaryExpression(Expression expr, bool asVoid) { }

	// RVA: 0x1F66E48 Offset: 0x1F66E48 VA: 0x1F66E48
	private void CompileBinaryExpression(Expression expr) { }

	// RVA: 0x1F67E88 Offset: 0x1F67E88 VA: 0x1F67E88
	private void CompileEqual(Expression left, Expression right, bool liftedToNull) { }

	// RVA: 0x1F67EF8 Offset: 0x1F67EF8 VA: 0x1F67EF8
	private void CompileNotEqual(Expression left, Expression right, bool liftedToNull) { }

	// RVA: 0x1F67F68 Offset: 0x1F67F68 VA: 0x1F67F68
	private void CompileComparison(BinaryExpression node) { }

	// RVA: 0x1F67C04 Offset: 0x1F67C04 VA: 0x1F67C04
	private void CompileArithmetic(ExpressionType nodeType, Expression left, Expression right) { }

	// RVA: 0x1F68140 Offset: 0x1F68140 VA: 0x1F68140
	private void CompileConvertUnaryExpression(Expression expr) { }

	// RVA: 0x1F68684 Offset: 0x1F68684 VA: 0x1F68684
	private void CompileConvertToType(Type typeFrom, Type typeTo, bool isChecked, bool isLiftedToNull) { }

	// RVA: 0x1F68B60 Offset: 0x1F68B60 VA: 0x1F68B60
	private void CompileNotExpression(UnaryExpression node) { }

	// RVA: 0x1F68BB8 Offset: 0x1F68BB8 VA: 0x1F68BB8
	private void CompileUnaryExpression(Expression expr) { }

	// RVA: 0x1F68ED0 Offset: 0x1F68ED0 VA: 0x1F68ED0
	private void EmitUnaryMethodCall(UnaryExpression node) { }

	// RVA: 0x1F69020 Offset: 0x1F69020 VA: 0x1F69020
	private void EmitUnaryBoolCheck(UnaryExpression node) { }

	// RVA: 0x1F69218 Offset: 0x1F69218 VA: 0x1F69218
	private void CompileAndAlsoBinaryExpression(Expression expr) { }

	// RVA: 0x1F69428 Offset: 0x1F69428 VA: 0x1F69428
	private void CompileOrElseBinaryExpression(Expression expr) { }

	// RVA: 0x1F692B0 Offset: 0x1F692B0 VA: 0x1F692B0
	private void CompileLogicalBinaryExpression(BinaryExpression b, bool andAlso) { }

	// RVA: 0x1F694C0 Offset: 0x1F694C0 VA: 0x1F694C0
	private void CompileMethodLogicalBinaryExpression(BinaryExpression expr, bool andAlso) { }

	// RVA: 0x1F695F4 Offset: 0x1F695F4 VA: 0x1F695F4
	private void CompileLiftedLogicalBinaryExpression(BinaryExpression node, bool andAlso) { }

	// RVA: 0x1F69DC0 Offset: 0x1F69DC0 VA: 0x1F69DC0
	private void CompileUnliftedLogicalBinaryExpression(BinaryExpression expr, bool andAlso) { }

	// RVA: 0x1F69EB8 Offset: 0x1F69EB8 VA: 0x1F69EB8
	private void CompileConditionalExpression(Expression expr, bool asVoid) { }

	// RVA: 0x1F6A0CC Offset: 0x1F6A0CC VA: 0x1F6A0CC
	private void CompileLoopExpression(Expression expr) { }

	// RVA: 0x1F6A3A8 Offset: 0x1F6A3A8 VA: 0x1F6A3A8
	private void CompileSwitchExpression(Expression expr) { }

	// RVA: -1 Offset: -1
	private void CompileIntSwitchExpression<T>(SwitchExpression node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C502F0 Offset: 0x1C502F0 VA: 0x1C502F0
	|-LightCompiler.CompileIntSwitchExpression<int>
	|
	|-RVA: 0x1C508C4 Offset: 0x1C508C4 VA: 0x1C508C4
	|-LightCompiler.CompileIntSwitchExpression<object>
	*/

	// RVA: 0x1F6ACA4 Offset: 0x1F6ACA4 VA: 0x1F6ACA4
	private void CompileStringSwitchExpression(SwitchExpression node) { }

	// RVA: 0x1F6B250 Offset: 0x1F6B250 VA: 0x1F6B250
	private void CompileLabelExpression(Expression expr) { }

	// RVA: 0x1F6B3EC Offset: 0x1F6B3EC VA: 0x1F6B3EC
	private void CompileGotoExpression(Expression expr) { }

	// RVA: 0x1F6A27C Offset: 0x1F6A27C VA: 0x1F6A27C
	private void PushLabelBlock(LabelScopeKind type) { }

	// RVA: 0x1F6A388 Offset: 0x1F6A388 VA: 0x1F6A388
	private void PopLabelBlock(LabelScopeKind kind) { }

	// RVA: 0x1F6B608 Offset: 0x1F6B608 VA: 0x1F6B608
	private LabelInfo EnsureLabel(LabelTarget node) { }

	// RVA: 0x1F6B5D0 Offset: 0x1F6B5D0 VA: 0x1F6B5D0
	private LabelInfo ReferenceLabel(LabelTarget node) { }

	// RVA: 0x1F6A2F4 Offset: 0x1F6A2F4 VA: 0x1F6A2F4
	private LabelInfo DefineLabel(LabelTarget node) { }

	// RVA: 0x1F6B6C8 Offset: 0x1F6B6C8 VA: 0x1F6B6C8
	private bool TryPushLabelBlock(Expression node) { }

	// RVA: 0x1F6BAA8 Offset: 0x1F6BAA8 VA: 0x1F6BAA8
	private void DefineBlockLabels(Expression node) { }

	// RVA: 0x1F6BBC8 Offset: 0x1F6BBC8 VA: 0x1F6BBC8
	private void CheckRethrow() { }

	// RVA: 0x1F6BC44 Offset: 0x1F6BC44 VA: 0x1F6BC44
	private void CompileThrowUnaryExpression(Expression expr, bool asVoid) { }

	// RVA: 0x1F6BD48 Offset: 0x1F6BD48 VA: 0x1F6BD48
	private void CompileTryExpression(Expression expr) { }

	// RVA: 0x1F6C724 Offset: 0x1F6C724 VA: 0x1F6C724
	private void CompileTryFaultExpression(TryExpression expr) { }

	// RVA: 0x1F6C974 Offset: 0x1F6C974 VA: 0x1F6C974
	private void CompileMethodCallExpression(Expression expr) { }

	// RVA: 0x1F6CA20 Offset: 0x1F6CA20 VA: 0x1F6CA20
	private void CompileMethodCallExpression(Expression object, MethodInfo method, IArgumentProvider arguments) { }

	// RVA: 0x1F6D704 Offset: 0x1F6D704 VA: 0x1F6D704
	private ByRefUpdater CompileArrayIndexAddress(Expression array, Expression index, int argumentIndex) { }

	// RVA: 0x1F66438 Offset: 0x1F66438 VA: 0x1F66438
	private void EmitThisForMethodCall(Expression node) { }

	// RVA: 0x1F6D904 Offset: 0x1F6D904 VA: 0x1F6D904
	private static bool ShouldWritebackNode(Expression node) { }

	// RVA: 0x1F6CE38 Offset: 0x1F6CE38 VA: 0x1F6CE38
	private ByRefUpdater CompileAddress(Expression node, int index) { }

	// RVA: 0x1F6DA78 Offset: 0x1F6DA78 VA: 0x1F6DA78
	private ByRefUpdater CompileMultiDimArrayAccess(Expression array, IArgumentProvider arguments, int index) { }

	// RVA: 0x1F6DE68 Offset: 0x1F6DE68 VA: 0x1F6DE68
	private void CompileNewExpression(Expression expr) { }

	// RVA: 0x1F6E188 Offset: 0x1F6E188 VA: 0x1F6E188
	private void CompileMemberExpression(Expression expr) { }

	// RVA: 0x1F6E238 Offset: 0x1F6E238 VA: 0x1F6E238
	private void CompileMember(Expression from, MemberInfo member, bool forBinding) { }

	// RVA: 0x1F6E598 Offset: 0x1F6E598 VA: 0x1F6E598
	private void CompileNewArrayExpression(Expression expr) { }

	// RVA: 0x1F6E8A4 Offset: 0x1F6E8A4 VA: 0x1F6E8A4
	private void CompileDebugInfoExpression(Expression expr) { }

	// RVA: 0x1F6E9DC Offset: 0x1F6E9DC VA: 0x1F6E9DC
	private void CompileRuntimeVariablesExpression(Expression expr) { }

	// RVA: 0x1F6EC4C Offset: 0x1F6EC4C VA: 0x1F6EC4C
	private void CompileLambdaExpression(Expression expr) { }

	// RVA: 0x1F6EDF8 Offset: 0x1F6EDF8 VA: 0x1F6EDF8
	private void CompileCoalesceBinaryExpression(Expression expr) { }

	// RVA: 0x1F6F1D8 Offset: 0x1F6F1D8 VA: 0x1F6F1D8
	private void CompileInvocationExpression(Expression expr) { }

	// RVA: 0x1F6F444 Offset: 0x1F6F444 VA: 0x1F6F444
	private void CompileListInitExpression(Expression expr) { }

	// RVA: 0x1F6F4D0 Offset: 0x1F6F4D0 VA: 0x1F6F4D0
	private void CompileListInit(ReadOnlyCollection<ElementInit> initializers) { }

	// RVA: 0x1F6F814 Offset: 0x1F6F814 VA: 0x1F6F814
	private void CompileMemberInitExpression(Expression expr) { }

	// RVA: 0x1F6F8A0 Offset: 0x1F6F8A0 VA: 0x1F6F8A0
	private void CompileMemberInit(ReadOnlyCollection<MemberBinding> bindings) { }

	// RVA: 0x1F6FCF0 Offset: 0x1F6FCF0 VA: 0x1F6FCF0
	private static Type GetMemberType(MemberInfo member) { }

	// RVA: 0x1F6FE44 Offset: 0x1F6FE44 VA: 0x1F6FE44
	private void CompileQuoteUnaryExpression(Expression expr) { }

	// RVA: 0x1F700F8 Offset: 0x1F700F8 VA: 0x1F700F8
	private void CompileUnboxUnaryExpression(Expression expr) { }

	// RVA: 0x1F70200 Offset: 0x1F70200 VA: 0x1F70200
	private void CompileTypeEqualExpression(Expression expr) { }

	// RVA: 0x1F68FCC Offset: 0x1F68FCC VA: 0x1F68FCC
	private void CompileTypeAsExpression(UnaryExpression node) { }

	// RVA: 0x1F703D0 Offset: 0x1F703D0 VA: 0x1F703D0
	private void CompileTypeIsExpression(Expression expr) { }

	// RVA: 0x1F66054 Offset: 0x1F66054 VA: 0x1F66054
	private void Compile(Expression expr, bool asVoid) { }

	// RVA: 0x1F66110 Offset: 0x1F66110 VA: 0x1F66110
	private void CompileAsVoid(Expression expr) { }

	// RVA: 0x1F705F0 Offset: 0x1F705F0 VA: 0x1F705F0
	private void CompileNoLabelPush(Expression expr) { }

	// RVA: 0x1F64E34 Offset: 0x1F64E34 VA: 0x1F64E34
	private void Compile(Expression expr) { }

	// RVA: 0x1F70CA0 Offset: 0x1F70CA0 VA: 0x1F70CA0
	private static void .cctor() { }
}

// Namespace: 
