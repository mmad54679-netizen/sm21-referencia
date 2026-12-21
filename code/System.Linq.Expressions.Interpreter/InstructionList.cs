// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 251301-251688

internal sealed class InstructionList // TypeDefIndex: 3432
{
	// Fields
	private readonly List<Instruction> _instructions; // 0x10
	private List<object> _objects; // 0x18
	private int _currentStackDepth; // 0x20
	private int _maxStackDepth; // 0x24
	private int _currentContinuationsDepth; // 0x28
	private int _maxContinuationDepth; // 0x2C
	private int _runtimeLabelCount; // 0x30
	private List<BranchLabel> _labels; // 0x38
	private List<KeyValuePair<int, object>> _debugCookies; // 0x40
	private static Instruction s_null; // 0x0
	private static Instruction s_true; // 0x8
	private static Instruction s_false; // 0x10
	private static Instruction[] s_Ints; // 0x18
	private static Instruction[] s_loadObjectCached; // 0x20
	private static Instruction[] s_loadLocal; // 0x28
	private static Instruction[] s_loadLocalBoxed; // 0x30
	private static Instruction[] s_loadLocalFromClosure; // 0x38
	private static Instruction[] s_loadLocalFromClosureBoxed; // 0x40
	private static Instruction[] s_assignLocal; // 0x48
	private static Instruction[] s_storeLocal; // 0x50
	private static Instruction[] s_assignLocalBoxed; // 0x58
	private static Instruction[] s_storeLocalBoxed; // 0x60
	private static Instruction[] s_assignLocalToClosure; // 0x68
	private static readonly Dictionary<FieldInfo, Instruction> s_loadFields; // 0x70
	private static readonly RuntimeLabel[] s_emptyRuntimeLabels; // 0x78

	// Properties
	public int Count { get; }
	public int CurrentStackDepth { get; }
	public int CurrentContinuationsDepth { get; }

	// Methods

	// RVA: 0x1D97974 Offset: 0x1D97974 VA: 0x1D97974
	public void Emit(Instruction instruction) { }

	// RVA: 0x1D979E8 Offset: 0x1D979E8 VA: 0x1D979E8
	private void UpdateStackDepth(Instruction instruction) { }

	// RVA: 0x1D97AA0 Offset: 0x1D97AA0 VA: 0x1D97AA0
	public void UnEmit() { }

	// RVA: 0x1D89170 Offset: 0x1D89170 VA: 0x1D89170
	public int get_Count() { }

	// RVA: 0x1D97BB8 Offset: 0x1D97BB8 VA: 0x1D97BB8
	public int get_CurrentStackDepth() { }

	// RVA: 0x1D97BC0 Offset: 0x1D97BC0 VA: 0x1D97BC0
	public int get_CurrentContinuationsDepth() { }

	// RVA: 0x1D97BC8 Offset: 0x1D97BC8 VA: 0x1D97BC8
	internal Instruction GetInstruction(int index) { }

	// RVA: 0x1D97C40 Offset: 0x1D97C40 VA: 0x1D97C40
	public InstructionArray ToArray() { }

	// RVA: 0x1D97F2C Offset: 0x1D97F2C VA: 0x1D97F2C
	public void EmitLoad(object value) { }

	// RVA: 0x1D98404 Offset: 0x1D98404 VA: 0x1D98404
	public void EmitLoad(bool value) { }

	// RVA: 0x1D97F34 Offset: 0x1D97F34 VA: 0x1D97F34
	public void EmitLoad(object value, Type type) { }

	// RVA: 0x1D98598 Offset: 0x1D98598 VA: 0x1D98598
	public void EmitDup() { }

	// RVA: 0x1D98608 Offset: 0x1D98608 VA: 0x1D98608
	public void EmitPop() { }

	// RVA: 0x1D98678 Offset: 0x1D98678 VA: 0x1D98678
	internal void SwitchToBoxed(int index, int instructionIndex) { }

	// RVA: 0x1D987AC Offset: 0x1D987AC VA: 0x1D987AC
	public void EmitLoadLocal(int index) { }

	// RVA: 0x1D989A8 Offset: 0x1D989A8 VA: 0x1D989A8
	public void EmitLoadLocalBoxed(int index) { }

	// RVA: 0x1D98A24 Offset: 0x1D98A24 VA: 0x1D98A24
	internal static Instruction LoadLocalBoxed(int index) { }

	// RVA: 0x1D98C18 Offset: 0x1D98C18 VA: 0x1D98C18
	public void EmitLoadLocalFromClosure(int index) { }

	// RVA: 0x1D98E14 Offset: 0x1D98E14 VA: 0x1D98E14
	public void EmitLoadLocalFromClosureBoxed(int index) { }

	// RVA: 0x1D99010 Offset: 0x1D99010 VA: 0x1D99010
	public void EmitAssignLocal(int index) { }

	// RVA: 0x1D9920C Offset: 0x1D9920C VA: 0x1D9920C
	public void EmitStoreLocal(int index) { }

	// RVA: 0x1D99408 Offset: 0x1D99408 VA: 0x1D99408
	public void EmitAssignLocalBoxed(int index) { }

	// RVA: 0x1D89658 Offset: 0x1D89658 VA: 0x1D89658
	internal static Instruction AssignLocalBoxed(int index) { }

	// RVA: 0x1D99484 Offset: 0x1D99484 VA: 0x1D99484
	public void EmitStoreLocalBoxed(int index) { }

	// RVA: 0x1D99500 Offset: 0x1D99500 VA: 0x1D99500
	internal static Instruction StoreLocalBoxed(int index) { }

	// RVA: 0x1D996F4 Offset: 0x1D996F4 VA: 0x1D996F4
	public void EmitAssignLocalToClosure(int index) { }

	// RVA: 0x1D998F0 Offset: 0x1D998F0 VA: 0x1D998F0
	public void EmitStoreLocalToClosure(int index) { }

	// RVA: 0x1D99914 Offset: 0x1D99914 VA: 0x1D99914
	public void EmitInitializeLocal(int index, Type type) { }

	// RVA: 0x1D99A84 Offset: 0x1D99A84 VA: 0x1D99A84
	internal void EmitInitializeParameter(int index) { }

	// RVA: 0x1D99B00 Offset: 0x1D99B00 VA: 0x1D99B00
	internal static Instruction Parameter(int index) { }

	// RVA: 0x1D97574 Offset: 0x1D97574 VA: 0x1D97574
	internal static Instruction ParameterBox(int index) { }

	// RVA: 0x1D99A20 Offset: 0x1D99A20 VA: 0x1D99A20
	internal static Instruction InitReference(int index) { }

	// RVA: 0x1D97838 Offset: 0x1D97838 VA: 0x1D97838
	internal static Instruction InitImmutableRefBox(int index) { }

	// RVA: 0x1D99B64 Offset: 0x1D99B64 VA: 0x1D99B64
	public void EmitNewRuntimeVariables(int count) { }

	// RVA: 0x1D99BD8 Offset: 0x1D99BD8 VA: 0x1D99BD8
	public void EmitGetArrayItem() { }

	// RVA: 0x1D99C48 Offset: 0x1D99C48 VA: 0x1D99C48
	public void EmitSetArrayItem() { }

	// RVA: 0x1D99CB8 Offset: 0x1D99CB8 VA: 0x1D99CB8
	public void EmitNewArray(Type elementType) { }

	// RVA: 0x1D99D2C Offset: 0x1D99D2C VA: 0x1D99D2C
	public void EmitNewArrayBounds(Type elementType, int rank) { }

	// RVA: 0x1D99DA8 Offset: 0x1D99DA8 VA: 0x1D99DA8
	public void EmitNewArrayInit(Type elementType, int elementCount) { }

	// RVA: 0x1D99E24 Offset: 0x1D99E24 VA: 0x1D99E24
	public void EmitAdd(Type type, bool checked) { }

	// RVA: 0x1D99E64 Offset: 0x1D99E64 VA: 0x1D99E64
	public void EmitSub(Type type, bool checked) { }

	// RVA: 0x1D99EA8 Offset: 0x1D99EA8 VA: 0x1D99EA8
	public void EmitMul(Type type, bool checked) { }

	// RVA: 0x1D99EEC Offset: 0x1D99EEC VA: 0x1D99EEC
	public void EmitDiv(Type type) { }

	// RVA: 0x1D99F18 Offset: 0x1D99F18 VA: 0x1D99F18
	public void EmitModulo(Type type) { }

	// RVA: 0x1D99F48 Offset: 0x1D99F48 VA: 0x1D99F48
	public void EmitExclusiveOr(Type type) { }

	// RVA: 0x1D99F74 Offset: 0x1D99F74 VA: 0x1D99F74
	public void EmitAnd(Type type) { }

	// RVA: 0x1D99FA0 Offset: 0x1D99FA0 VA: 0x1D99FA0
	public void EmitOr(Type type) { }

	// RVA: 0x1D99FD0 Offset: 0x1D99FD0 VA: 0x1D99FD0
	public void EmitLeftShift(Type type) { }

	// RVA: 0x1D9A000 Offset: 0x1D9A000 VA: 0x1D9A000
	public void EmitRightShift(Type type) { }

	// RVA: 0x1D9A030 Offset: 0x1D9A030 VA: 0x1D9A030
	public void EmitEqual(Type type, bool liftedToNull = False) { }

	// RVA: 0x1D9A064 Offset: 0x1D9A064 VA: 0x1D9A064
	public void EmitNotEqual(Type type, bool liftedToNull = False) { }

	// RVA: 0x1D9A09C Offset: 0x1D9A09C VA: 0x1D9A09C
	public void EmitLessThan(Type type, bool liftedToNull) { }

	// RVA: 0x1D9A0D4 Offset: 0x1D9A0D4 VA: 0x1D9A0D4
	public void EmitLessThanOrEqual(Type type, bool liftedToNull) { }

	// RVA: 0x1D9A10C Offset: 0x1D9A10C VA: 0x1D9A10C
	public void EmitGreaterThan(Type type, bool liftedToNull) { }

	// RVA: 0x1D9A140 Offset: 0x1D9A140 VA: 0x1D9A140
	public void EmitGreaterThanOrEqual(Type type, bool liftedToNull) { }

	// RVA: 0x1D9A174 Offset: 0x1D9A174 VA: 0x1D9A174
	public void EmitNumericConvertChecked(TypeCode from, TypeCode to, bool isLiftedToNull) { }

	// RVA: 0x1D9A200 Offset: 0x1D9A200 VA: 0x1D9A200
	public void EmitNumericConvertUnchecked(TypeCode from, TypeCode to, bool isLiftedToNull) { }

	// RVA: 0x1D9A28C Offset: 0x1D9A28C VA: 0x1D9A28C
	public void EmitConvertToUnderlying(TypeCode to, bool isLiftedToNull) { }

	// RVA: 0x1D9A308 Offset: 0x1D9A308 VA: 0x1D9A308
	public void EmitCast(Type toType) { }

	// RVA: 0x1D9A334 Offset: 0x1D9A334 VA: 0x1D9A334
	public void EmitCastToEnum(Type toType) { }

	// RVA: 0x1D9A3A8 Offset: 0x1D9A3A8 VA: 0x1D9A3A8
	public void EmitCastReferenceToEnum(Type toType) { }

	// RVA: 0x1D9A41C Offset: 0x1D9A41C VA: 0x1D9A41C
	public void EmitNot(Type type) { }

	// RVA: 0x1D9A44C Offset: 0x1D9A44C VA: 0x1D9A44C
	public void EmitDefaultValue(Type type) { }

	// RVA: 0x1D9A4C0 Offset: 0x1D9A4C0 VA: 0x1D9A4C0
	public void EmitNew(ConstructorInfo constructorInfo, ParameterInfo[] parameters) { }

	// RVA: 0x1D9A544 Offset: 0x1D9A544 VA: 0x1D9A544
	public void EmitByRefNew(ConstructorInfo constructorInfo, ParameterInfo[] parameters, ByRefUpdater[] updaters) { }

	// RVA: 0x1D9A5D8 Offset: 0x1D9A5D8 VA: 0x1D9A5D8
	internal void EmitCreateDelegate(LightDelegateCreator creator) { }

	// RVA: 0x1D9A64C Offset: 0x1D9A64C VA: 0x1D9A64C
	public void EmitTypeEquals() { }

	// RVA: 0x1D9A6BC Offset: 0x1D9A6BC VA: 0x1D9A6BC
	public void EmitArrayLength() { }

	// RVA: 0x1D9A72C Offset: 0x1D9A72C VA: 0x1D9A72C
	public void EmitNegate(Type type) { }

	// RVA: 0x1D9A75C Offset: 0x1D9A75C VA: 0x1D9A75C
	public void EmitNegateChecked(Type type) { }

	// RVA: 0x1D9A78C Offset: 0x1D9A78C VA: 0x1D9A78C
	public void EmitIncrement(Type type) { }

	// RVA: 0x1D9A7B8 Offset: 0x1D9A7B8 VA: 0x1D9A7B8
	public void EmitDecrement(Type type) { }

	// RVA: 0x1D9A7E4 Offset: 0x1D9A7E4 VA: 0x1D9A7E4
	public void EmitTypeIs(Type type) { }

	// RVA: 0x1D9A858 Offset: 0x1D9A858 VA: 0x1D9A858
	public void EmitTypeAs(Type type) { }

	// RVA: 0x1D9A8CC Offset: 0x1D9A8CC VA: 0x1D9A8CC
	public void EmitLoadField(FieldInfo field) { }

	// RVA: 0x1D9A8F4 Offset: 0x1D9A8F4 VA: 0x1D9A8F4
	private Instruction GetLoadField(FieldInfo field) { }

	// RVA: 0x1D9AAE8 Offset: 0x1D9AAE8 VA: 0x1D9AAE8
	public void EmitStoreField(FieldInfo field) { }

	// RVA: 0x1D9AB98 Offset: 0x1D9AB98 VA: 0x1D9AB98
	public void EmitCall(MethodInfo method) { }

	// RVA: 0x1D9AC24 Offset: 0x1D9AC24 VA: 0x1D9AC24
	public void EmitCall(MethodInfo method, ParameterInfo[] parameters) { }

	// RVA: 0x1D9AC54 Offset: 0x1D9AC54 VA: 0x1D9AC54
	public void EmitByRefCall(MethodInfo method, ParameterInfo[] parameters, ByRefUpdater[] byrefArgs) { }

	// RVA: 0x1D9AD10 Offset: 0x1D9AD10 VA: 0x1D9AD10
	public void EmitNullableCall(MethodInfo method, ParameterInfo[] parameters) { }

	// RVA: 0x1D97CFC Offset: 0x1D97CFC VA: 0x1D97CFC
	private RuntimeLabel[] BuildRuntimeLabels() { }

	// RVA: 0x1D9AD70 Offset: 0x1D9AD70 VA: 0x1D9AD70
	public BranchLabel MakeLabel() { }

	// RVA: 0x1D8A0A0 Offset: 0x1D8A0A0 VA: 0x1D8A0A0
	internal void FixupBranch(int branchIndex, int offset) { }

	// RVA: 0x1D9AE34 Offset: 0x1D9AE34 VA: 0x1D9AE34
	private int EnsureLabelIndex(BranchLabel label) { }

	// RVA: 0x1D9AE74 Offset: 0x1D9AE74 VA: 0x1D9AE74
	public int MarkRuntimeLabel() { }

	// RVA: 0x1D9AED0 Offset: 0x1D9AED0 VA: 0x1D9AED0
	public void MarkLabel(BranchLabel label) { }

	// RVA: 0x1D9AEF0 Offset: 0x1D9AEF0 VA: 0x1D9AEF0
	public void EmitGoto(BranchLabel label, bool hasResult, bool hasValue, bool labelTargetGetsValue) { }

	// RVA: 0x1D9AFBC Offset: 0x1D9AFBC VA: 0x1D9AFBC
	private void EmitBranch(OffsetInstruction instruction, BranchLabel label) { }

	// RVA: 0x1D9AFFC Offset: 0x1D9AFFC VA: 0x1D9AFFC
	public void EmitBranch(BranchLabel label) { }

	// RVA: 0x1D9B074 Offset: 0x1D9B074 VA: 0x1D9B074
	public void EmitBranch(BranchLabel label, bool hasResult, bool hasValue) { }

	// RVA: 0x1D9B108 Offset: 0x1D9B108 VA: 0x1D9B108
	public void EmitCoalescingBranch(BranchLabel leftNotNull) { }

	// RVA: 0x1D9B17C Offset: 0x1D9B17C VA: 0x1D9B17C
	public void EmitBranchTrue(BranchLabel elseLabel) { }

	// RVA: 0x1D9B1F0 Offset: 0x1D9B1F0 VA: 0x1D9B1F0
	public void EmitBranchFalse(BranchLabel elseLabel) { }

	// RVA: 0x1D9B264 Offset: 0x1D9B264 VA: 0x1D9B264
	public void EmitThrow() { }

	// RVA: 0x1D9B2D4 Offset: 0x1D9B2D4 VA: 0x1D9B2D4
	public void EmitThrowVoid() { }

	// RVA: 0x1D9B344 Offset: 0x1D9B344 VA: 0x1D9B344
	public void EmitRethrow() { }

	// RVA: 0x1D9B3B4 Offset: 0x1D9B3B4 VA: 0x1D9B3B4
	public void EmitRethrowVoid() { }

	// RVA: 0x1D9B424 Offset: 0x1D9B424 VA: 0x1D9B424
	public void EmitEnterTryFinally(BranchLabel finallyStartLabel) { }

	// RVA: 0x1D9B47C Offset: 0x1D9B47C VA: 0x1D9B47C
	public void EmitEnterTryCatch() { }

	// RVA: 0x1D9B4A4 Offset: 0x1D9B4A4 VA: 0x1D9B4A4
	public EnterTryFaultInstruction EmitEnterTryFault(BranchLabel tryEnd) { }

	// RVA: 0x1D9B550 Offset: 0x1D9B550 VA: 0x1D9B550
	public void EmitEnterFinally(BranchLabel finallyStartLabel) { }

	// RVA: 0x1D9B5FC Offset: 0x1D9B5FC VA: 0x1D9B5FC
	public void EmitLeaveFinally() { }

	// RVA: 0x1D9B66C Offset: 0x1D9B66C VA: 0x1D9B66C
	public void EmitEnterFault(BranchLabel faultStartLabel) { }

	// RVA: 0x1D9B718 Offset: 0x1D9B718 VA: 0x1D9B718
	public void EmitLeaveFault() { }

	// RVA: 0x1D9B788 Offset: 0x1D9B788 VA: 0x1D9B788
	public void EmitEnterExceptionFilter() { }

	// RVA: 0x1D9B7F8 Offset: 0x1D9B7F8 VA: 0x1D9B7F8
	public void EmitLeaveExceptionFilter() { }

	// RVA: 0x1D9B868 Offset: 0x1D9B868 VA: 0x1D9B868
	public void EmitEnterExceptionHandlerNonVoid() { }

	// RVA: 0x1D9B8D8 Offset: 0x1D9B8D8 VA: 0x1D9B8D8
	public void EmitEnterExceptionHandlerVoid() { }

	// RVA: 0x1D9B948 Offset: 0x1D9B948 VA: 0x1D9B948
	public void EmitLeaveExceptionHandler(bool hasValue, BranchLabel tryExpressionEndLabel) { }

	// RVA: -1 Offset: -1
	public void EmitIntSwitch<T>(Dictionary<T, int> cases) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C50200 Offset: 0x1C50200 VA: 0x1C50200
	|-InstructionList.EmitIntSwitch<int>
	|
	|-RVA: 0x1C50278 Offset: 0x1C50278 VA: 0x1C50278
	|-InstructionList.EmitIntSwitch<object>
	*/

	// RVA: 0x1D9BA00 Offset: 0x1D9BA00 VA: 0x1D9BA00
	public void EmitStringSwitch(Dictionary<string, int> cases, StrongBox<int> nullCase) { }

	// RVA: 0x1D9BA7C Offset: 0x1D9BA7C VA: 0x1D9BA7C
	public void .ctor() { }

	// RVA: 0x1D9BAEC Offset: 0x1D9BAEC VA: 0x1D9BAEC
	private static void .cctor() { }
}

// Namespace: 
