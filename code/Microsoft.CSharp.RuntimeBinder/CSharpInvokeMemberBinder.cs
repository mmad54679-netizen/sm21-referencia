// namespace: Microsoft.CSharp.RuntimeBinder
// kind: class
// source: dump.cs lines 367085-367161

internal sealed class CSharpInvokeMemberBinder : InvokeMemberBinder, ICSharpInvokeOrInvokeMemberBinder, ICSharpBinder // TypeDefIndex: 6494
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE110D4 Offset: 0xE110D4 VA: 0xE110D4
	private readonly CSharpCallFlags <Flags>k__BackingField; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE110E4 Offset: 0xE110E4 VA: 0xE110E4
	private readonly Type <CallingContext>k__BackingField; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xE110F4 Offset: 0xE110F4 VA: 0xE110F4
	private readonly Type[] <TypeArguments>k__BackingField; // 0x40
	private readonly CSharpArgumentInfo[] _argumentInfo; // 0x48
	private readonly RuntimeBinder _binder; // 0x50

	// Properties
	public BindingFlag BindingFlags { get; }
	public bool IsBinderThatCanHaveRefReceiver { get; }
	private bool Microsoft.CSharp.RuntimeBinder.ICSharpInvokeOrInvokeMemberBinder.StaticCall { get; }
	public CSharpCallFlags Flags { get; }
	public Type CallingContext { get; }
	public bool IsChecked { get; }
	public Type[] TypeArguments { get; }
	private bool Microsoft.CSharp.RuntimeBinder.ICSharpInvokeOrInvokeMemberBinder.ResultDiscarded { get; }

	// Methods

	// RVA: 0x1B853D8 Offset: 0x1B853D8 VA: 0x1B853D8 Slot: 21
	public BindingFlag get_BindingFlags() { }

	// RVA: 0x1B853E0 Offset: 0x1B853E0 VA: 0x1B853E0 Slot: 20
	public Expr DispatchPayload(RuntimeBinder runtimeBinder, ArgumentObject[] arguments, LocalVariableSymbol[] locals) { }

	// RVA: 0x1B85438 Offset: 0x1B85438 VA: 0x1B85438 Slot: 19
	public void PopulateSymbolTableWithName(SymbolTable symbolTable, Type callingType, ArgumentObject[] arguments) { }

	// RVA: 0x1B854C4 Offset: 0x1B854C4 VA: 0x1B854C4 Slot: 18
	public bool get_IsBinderThatCanHaveRefReceiver() { }

	// RVA: 0x1B854CC Offset: 0x1B854CC VA: 0x1B854CC Slot: 11
	private bool Microsoft.CSharp.RuntimeBinder.ICSharpInvokeOrInvokeMemberBinder.get_StaticCall() { }

	[CompilerGeneratedAttribute] // RVA: 0xE117C4 Offset: 0xE117C4 VA: 0xE117C4
	// RVA: 0x1B85514 Offset: 0x1B85514 VA: 0x1B85514 Slot: 13
	public CSharpCallFlags get_Flags() { }

	[CompilerGeneratedAttribute] // RVA: 0xE117D4 Offset: 0xE117D4 VA: 0xE117D4
	// RVA: 0x1B8551C Offset: 0x1B8551C VA: 0x1B8551C Slot: 16
	public Type get_CallingContext() { }

	// RVA: 0x1B85524 Offset: 0x1B85524 VA: 0x1B85524 Slot: 17
	public bool get_IsChecked() { }

	[CompilerGeneratedAttribute] // RVA: 0xE117E4 Offset: 0xE117E4 VA: 0xE117E4
	// RVA: 0x1B8552C Offset: 0x1B8552C VA: 0x1B8552C Slot: 14
	public Type[] get_TypeArguments() { }

	// RVA: 0x1B85534 Offset: 0x1B85534 VA: 0x1B85534 Slot: 15
	public CSharpArgumentInfo GetArgumentInfo(int index) { }

	// RVA: 0x1B85570 Offset: 0x1B85570 VA: 0x1B85570
	public CSharpArgumentInfo[] ArgumentInfoArray() { }

	// RVA: 0x1B855F4 Offset: 0x1B855F4 VA: 0x1B855F4 Slot: 12
	private bool Microsoft.CSharp.RuntimeBinder.ICSharpInvokeOrInvokeMemberBinder.get_ResultDiscarded() { }

	// RVA: 0x1B81B84 Offset: 0x1B81B84 VA: 0x1B81B84
	public void .ctor(CSharpCallFlags flags, string name, Type callingContext, IEnumerable<Type> typeArguments, IEnumerable<CSharpArgumentInfo> argumentInfo) { }

	// RVA: 0x1B85600 Offset: 0x1B85600 VA: 0x1B85600 Slot: 9
	public override DynamicMetaObject FallbackInvokeMember(DynamicMetaObject target, DynamicMetaObject[] args, DynamicMetaObject errorSuggestion) { }

	// RVA: 0x1B856B4 Offset: 0x1B856B4 VA: 0x1B856B4 Slot: 10
	public override DynamicMetaObject FallbackInvoke(DynamicMetaObject target, DynamicMetaObject[] args, DynamicMetaObject errorSuggestion) { }

	// RVA: 0x1B85754 Offset: 0x1B85754 VA: 0x1B85754 Slot: 22
	private string Microsoft.CSharp.RuntimeBinder.ICSharpBinder.get_Name() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder
