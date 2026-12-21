// namespace: Microsoft.CSharp.RuntimeBinder
// kind: class
// source: dump.cs lines 367162-367221

internal sealed class CSharpSetIndexBinder : SetIndexBinder, ICSharpBinder // TypeDefIndex: 6495
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE11104 Offset: 0xE11104 VA: 0xE11104
	private readonly bool <IsCompoundAssignment>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE11114 Offset: 0xE11114 VA: 0xE11114
	private readonly bool <IsChecked>k__BackingField; // 0x21
	[CompilerGeneratedAttribute] // RVA: 0xE11124 Offset: 0xE11124 VA: 0xE11124
	private readonly Type <CallingContext>k__BackingField; // 0x28
	private readonly CSharpArgumentInfo[] _argumentInfo; // 0x30
	private readonly RuntimeBinder _binder; // 0x38

	// Properties
	public string Name { get; }
	public BindingFlag BindingFlags { get; }
	public bool IsBinderThatCanHaveRefReceiver { get; }
	internal bool IsCompoundAssignment { get; }
	public bool IsChecked { get; }
	public Type CallingContext { get; }

	// Methods

	// RVA: 0x1B8575C Offset: 0x1B8575C VA: 0x1B8575C Slot: 17
	public string get_Name() { }

	// RVA: 0x1B857A4 Offset: 0x1B857A4 VA: 0x1B857A4 Slot: 16
	public BindingFlag get_BindingFlags() { }

	// RVA: 0x1B857AC Offset: 0x1B857AC VA: 0x1B857AC Slot: 15
	public Expr DispatchPayload(RuntimeBinder runtimeBinder, ArgumentObject[] arguments, LocalVariableSymbol[] locals) { }

	// RVA: 0x1B85A78 Offset: 0x1B85A78 VA: 0x1B85A78 Slot: 14
	public void PopulateSymbolTableWithName(SymbolTable symbolTable, Type callingType, ArgumentObject[] arguments) { }

	// RVA: 0x1B85B00 Offset: 0x1B85B00 VA: 0x1B85B00 Slot: 13
	public bool get_IsBinderThatCanHaveRefReceiver() { }

	[CompilerGeneratedAttribute] // RVA: 0xE117F4 Offset: 0xE117F4 VA: 0xE117F4
	// RVA: 0x1B85B08 Offset: 0x1B85B08 VA: 0x1B85B08
	internal bool get_IsCompoundAssignment() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11804 Offset: 0xE11804 VA: 0xE11804
	// RVA: 0x1B85B10 Offset: 0x1B85B10 VA: 0x1B85B10 Slot: 12
	public bool get_IsChecked() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11814 Offset: 0xE11814 VA: 0xE11814
	// RVA: 0x1B85B18 Offset: 0x1B85B18 VA: 0x1B85B18 Slot: 11
	public Type get_CallingContext() { }

	// RVA: 0x1B85B20 Offset: 0x1B85B20 VA: 0x1B85B20 Slot: 10
	private CSharpArgumentInfo Microsoft.CSharp.RuntimeBinder.ICSharpBinder.GetArgumentInfo(int index) { }

	// RVA: 0x1B81CFC Offset: 0x1B81CFC VA: 0x1B81CFC
	public void .ctor(bool isCompoundAssignment, bool isChecked, Type callingContext, IEnumerable<CSharpArgumentInfo> argumentInfo) { }

	// RVA: 0x1B85B5C Offset: 0x1B85B5C VA: 0x1B85B5C Slot: 9
	public override DynamicMetaObject FallbackSetIndex(DynamicMetaObject target, DynamicMetaObject[] indexes, DynamicMetaObject value, DynamicMetaObject errorSuggestion) { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder
