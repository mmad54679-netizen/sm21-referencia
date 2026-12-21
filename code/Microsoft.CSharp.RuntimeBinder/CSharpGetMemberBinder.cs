// namespace: Microsoft.CSharp.RuntimeBinder
// kind: class
// source: dump.cs lines 366954-367004

internal sealed class CSharpGetMemberBinder : GetMemberBinder, ICSharpBinder // TypeDefIndex: 6491
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE110A4 Offset: 0xE110A4 VA: 0xE110A4
	private readonly Type <CallingContext>k__BackingField; // 0x28
	private readonly CSharpArgumentInfo[] _argumentInfo; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE110B4 Offset: 0xE110B4 VA: 0xE110B4
	private readonly bool <ResultIndexed>k__BackingField; // 0x38
	private readonly RuntimeBinder _binder; // 0x40

	// Properties
	public BindingFlag BindingFlags { get; }
	public bool IsBinderThatCanHaveRefReceiver { get; }
	public Type CallingContext { get; }
	public bool IsChecked { get; }

	// Methods

	// RVA: 0x1B84774 Offset: 0x1B84774 VA: 0x1B84774 Slot: 16
	public BindingFlag get_BindingFlags() { }

	// RVA: 0x1B8477C Offset: 0x1B8477C VA: 0x1B8477C Slot: 15
	public Expr DispatchPayload(RuntimeBinder runtimeBinder, ArgumentObject[] arguments, LocalVariableSymbol[] locals) { }

	// RVA: 0x1B847FC Offset: 0x1B847FC VA: 0x1B847FC Slot: 14
	public void PopulateSymbolTableWithName(SymbolTable symbolTable, Type callingType, ArgumentObject[] arguments) { }

	// RVA: 0x1B84844 Offset: 0x1B84844 VA: 0x1B84844 Slot: 13
	public bool get_IsBinderThatCanHaveRefReceiver() { }

	[CompilerGeneratedAttribute] // RVA: 0xE117A4 Offset: 0xE117A4 VA: 0xE117A4
	// RVA: 0x1B8484C Offset: 0x1B8484C VA: 0x1B8484C Slot: 11
	public Type get_CallingContext() { }

	// RVA: 0x1B84854 Offset: 0x1B84854 VA: 0x1B84854 Slot: 12
	public bool get_IsChecked() { }

	// RVA: 0x1B8485C Offset: 0x1B8485C VA: 0x1B8485C Slot: 10
	private CSharpArgumentInfo Microsoft.CSharp.RuntimeBinder.ICSharpBinder.GetArgumentInfo(int index) { }

	// RVA: 0x1B84898 Offset: 0x1B84898 VA: 0x1B84898
	public void .ctor(string name, bool resultIndexed, Type callingContext, IEnumerable<CSharpArgumentInfo> argumentInfo) { }

	// RVA: 0x1B84958 Offset: 0x1B84958 VA: 0x1B84958 Slot: 9
	public override DynamicMetaObject FallbackGetMember(DynamicMetaObject target, DynamicMetaObject errorSuggestion) { }

	// RVA: 0x1B84A38 Offset: 0x1B84A38 VA: 0x1B84A38 Slot: 17
	private string Microsoft.CSharp.RuntimeBinder.ICSharpBinder.get_Name() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder
