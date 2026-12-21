// namespace: Microsoft.CSharp.RuntimeBinder
// kind: class
// source: dump.cs lines 366844-366903

internal sealed class CSharpConvertBinder : ConvertBinder, ICSharpBinder // TypeDefIndex: 6489
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE11064 Offset: 0xE11064 VA: 0xE11064
	private readonly CSharpConversionKind <ConversionKind>k__BackingField; // 0x24
	[CompilerGeneratedAttribute] // RVA: 0xE11074 Offset: 0xE11074 VA: 0xE11074
	private readonly bool <IsChecked>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE11084 Offset: 0xE11084 VA: 0xE11084
	private readonly Type <CallingContext>k__BackingField; // 0x30
	private readonly RuntimeBinder _binder; // 0x38

	// Properties
	[ExcludeFromCodeCoverageAttribute] // RVA: 0xE126E4 Offset: 0xE126E4 VA: 0xE126E4
	public string Name { get; }
	public BindingFlag BindingFlags { get; }
	public bool IsBinderThatCanHaveRefReceiver { get; }
	private CSharpConversionKind ConversionKind { get; }
	public bool IsChecked { get; }
	public Type CallingContext { get; }

	// Methods

	// RVA: 0x1B83A28 Offset: 0x1B83A28 VA: 0x1B83A28 Slot: 17
	public string get_Name() { }

	// RVA: 0x1B83A30 Offset: 0x1B83A30 VA: 0x1B83A30 Slot: 16
	public BindingFlag get_BindingFlags() { }

	// RVA: 0x1B83A38 Offset: 0x1B83A38 VA: 0x1B83A38 Slot: 15
	public Expr DispatchPayload(RuntimeBinder runtimeBinder, ArgumentObject[] arguments, LocalVariableSymbol[] locals) { }

	// RVA: 0x1B83CA4 Offset: 0x1B83CA4 VA: 0x1B83CA4 Slot: 14
	public void PopulateSymbolTableWithName(SymbolTable symbolTable, Type callingType, ArgumentObject[] arguments) { }

	// RVA: 0x1B83CA8 Offset: 0x1B83CA8 VA: 0x1B83CA8 Slot: 13
	public bool get_IsBinderThatCanHaveRefReceiver() { }

	// RVA: 0x1B83CB0 Offset: 0x1B83CB0 VA: 0x1B83CB0 Slot: 10
	private CSharpArgumentInfo Microsoft.CSharp.RuntimeBinder.ICSharpBinder.GetArgumentInfo(int index) { }

	[CompilerGeneratedAttribute] // RVA: 0xE11764 Offset: 0xE11764 VA: 0xE11764
	// RVA: 0x1B83D18 Offset: 0x1B83D18 VA: 0x1B83D18
	private CSharpConversionKind get_ConversionKind() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11774 Offset: 0xE11774 VA: 0xE11774
	// RVA: 0x1B83D20 Offset: 0x1B83D20 VA: 0x1B83D20 Slot: 12
	public bool get_IsChecked() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11784 Offset: 0xE11784 VA: 0xE11784
	// RVA: 0x1B83D28 Offset: 0x1B83D28 VA: 0x1B83D28 Slot: 11
	public Type get_CallingContext() { }

	// RVA: 0x1B81918 Offset: 0x1B81918 VA: 0x1B81918
	public void .ctor(Type type, CSharpConversionKind conversionKind, bool isChecked, Type callingContext) { }

	// RVA: 0x1B83DAC Offset: 0x1B83DAC VA: 0x1B83DAC Slot: 9
	public override DynamicMetaObject FallbackConvert(DynamicMetaObject target, DynamicMetaObject errorSuggestion) { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder
