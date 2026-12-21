// namespace: Microsoft.CSharp.RuntimeBinder
// kind: class
// source: dump.cs lines 367005-367071

internal sealed class CSharpInvokeBinder : InvokeBinder, ICSharpInvokeOrInvokeMemberBinder, ICSharpBinder // TypeDefIndex: 6492
{
	// Fields
	private readonly CSharpCallFlags _flags; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE110C4 Offset: 0xE110C4 VA: 0xE110C4
	private readonly Type <CallingContext>k__BackingField; // 0x28
	private readonly CSharpArgumentInfo[] _argumentInfo; // 0x30
	private readonly RuntimeBinder _binder; // 0x38

	// Properties
	public BindingFlag BindingFlags { get; }
	public bool IsBinderThatCanHaveRefReceiver { get; }
	private bool Microsoft.CSharp.RuntimeBinder.ICSharpInvokeOrInvokeMemberBinder.StaticCall { get; }
	private string Microsoft.CSharp.RuntimeBinder.ICSharpBinder.Name { get; }
	private Type[] Microsoft.CSharp.RuntimeBinder.ICSharpInvokeOrInvokeMemberBinder.TypeArguments { get; }
	private CSharpCallFlags Microsoft.CSharp.RuntimeBinder.ICSharpInvokeOrInvokeMemberBinder.Flags { get; }
	public Type CallingContext { get; }
	public bool IsChecked { get; }
	private bool Microsoft.CSharp.RuntimeBinder.ICSharpInvokeOrInvokeMemberBinder.ResultDiscarded { get; }

	// Methods

	// RVA: 0x1B84A40 Offset: 0x1B84A40 VA: 0x1B84A40 Slot: 20
	public BindingFlag get_BindingFlags() { }

	// RVA: 0x1B84A48 Offset: 0x1B84A48 VA: 0x1B84A48 Slot: 19
	public Expr DispatchPayload(RuntimeBinder runtimeBinder, ArgumentObject[] arguments, LocalVariableSymbol[] locals) { }

	// RVA: 0x1B84AE8 Offset: 0x1B84AE8 VA: 0x1B84AE8 Slot: 18
	public void PopulateSymbolTableWithName(SymbolTable symbolTable, Type callingType, ArgumentObject[] arguments) { }

	// RVA: 0x1B84FFC Offset: 0x1B84FFC VA: 0x1B84FFC Slot: 17
	public bool get_IsBinderThatCanHaveRefReceiver() { }

	// RVA: 0x1B85004 Offset: 0x1B85004 VA: 0x1B85004 Slot: 10
	private bool Microsoft.CSharp.RuntimeBinder.ICSharpInvokeOrInvokeMemberBinder.get_StaticCall() { }

	// RVA: 0x1B8504C Offset: 0x1B8504C VA: 0x1B8504C Slot: 21
	private string Microsoft.CSharp.RuntimeBinder.ICSharpBinder.get_Name() { }

	// RVA: 0x1B85094 Offset: 0x1B85094 VA: 0x1B85094 Slot: 13
	private Type[] Microsoft.CSharp.RuntimeBinder.ICSharpInvokeOrInvokeMemberBinder.get_TypeArguments() { }

	// RVA: 0x1B8515C Offset: 0x1B8515C VA: 0x1B8515C Slot: 12
	private CSharpCallFlags Microsoft.CSharp.RuntimeBinder.ICSharpInvokeOrInvokeMemberBinder.get_Flags() { }

	[CompilerGeneratedAttribute] // RVA: 0xE117B4 Offset: 0xE117B4 VA: 0xE117B4
	// RVA: 0x1B85164 Offset: 0x1B85164 VA: 0x1B85164 Slot: 15
	public Type get_CallingContext() { }

	// RVA: 0x1B8516C Offset: 0x1B8516C VA: 0x1B8516C Slot: 16
	public bool get_IsChecked() { }

	// RVA: 0x1B85174 Offset: 0x1B85174 VA: 0x1B85174 Slot: 14
	private CSharpArgumentInfo Microsoft.CSharp.RuntimeBinder.ICSharpBinder.GetArgumentInfo(int index) { }

	// RVA: 0x1B851B0 Offset: 0x1B851B0 VA: 0x1B851B0 Slot: 11
	private bool Microsoft.CSharp.RuntimeBinder.ICSharpInvokeOrInvokeMemberBinder.get_ResultDiscarded() { }

	// RVA: 0x1B851BC Offset: 0x1B851BC VA: 0x1B851BC
	public void .ctor(CSharpCallFlags flags, Type callingContext, IEnumerable<CSharpArgumentInfo> argumentInfo) { }

	// RVA: 0x1B8527C Offset: 0x1B8527C VA: 0x1B8527C Slot: 9
	public override DynamicMetaObject FallbackInvoke(DynamicMetaObject target, DynamicMetaObject[] args, DynamicMetaObject errorSuggestion) { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder
