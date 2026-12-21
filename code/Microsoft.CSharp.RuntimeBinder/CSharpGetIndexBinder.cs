// namespace: Microsoft.CSharp.RuntimeBinder
// kind: class
// source: dump.cs lines 366904-366953

internal sealed class CSharpGetIndexBinder : GetIndexBinder, ICSharpBinder // TypeDefIndex: 6490
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE11094 Offset: 0xE11094 VA: 0xE11094
	private readonly Type <CallingContext>k__BackingField; // 0x20
	private readonly CSharpArgumentInfo[] _argumentInfo; // 0x28
	private readonly RuntimeBinder _binder; // 0x30

	// Properties
	public string Name { get; }
	public BindingFlag BindingFlags { get; }
	public bool IsBinderThatCanHaveRefReceiver { get; }
	public Type CallingContext { get; }
	public bool IsChecked { get; }

	// Methods

	// RVA: 0x1B83E8C Offset: 0x1B83E8C VA: 0x1B83E8C Slot: 17
	public string get_Name() { }

	// RVA: 0x1B83ED4 Offset: 0x1B83ED4 VA: 0x1B83ED4 Slot: 16
	public BindingFlag get_BindingFlags() { }

	// RVA: 0x1B83EDC Offset: 0x1B83EDC VA: 0x1B83EDC Slot: 15
	public Expr DispatchPayload(RuntimeBinder runtimeBinder, ArgumentObject[] arguments, LocalVariableSymbol[] locals) { }

	// RVA: 0x1B845E4 Offset: 0x1B845E4 VA: 0x1B845E4 Slot: 14
	public void PopulateSymbolTableWithName(SymbolTable symbolTable, Type callingType, ArgumentObject[] arguments) { }

	// RVA: 0x1B8466C Offset: 0x1B8466C VA: 0x1B8466C Slot: 13
	public bool get_IsBinderThatCanHaveRefReceiver() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11794 Offset: 0xE11794 VA: 0xE11794
	// RVA: 0x1B84674 Offset: 0x1B84674 VA: 0x1B84674 Slot: 11
	public Type get_CallingContext() { }

	// RVA: 0x1B8467C Offset: 0x1B8467C VA: 0x1B8467C Slot: 12
	public bool get_IsChecked() { }

	// RVA: 0x1B84684 Offset: 0x1B84684 VA: 0x1B84684 Slot: 10
	private CSharpArgumentInfo Microsoft.CSharp.RuntimeBinder.ICSharpBinder.GetArgumentInfo(int index) { }

	// RVA: 0x1B81A38 Offset: 0x1B81A38 VA: 0x1B81A38
	public void .ctor(Type callingContext, IEnumerable<CSharpArgumentInfo> argumentInfo) { }

	// RVA: 0x1B846C0 Offset: 0x1B846C0 VA: 0x1B846C0 Slot: 9
	public override DynamicMetaObject FallbackGetIndex(DynamicMetaObject target, DynamicMetaObject[] indexes, DynamicMetaObject errorSuggestion) { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder
