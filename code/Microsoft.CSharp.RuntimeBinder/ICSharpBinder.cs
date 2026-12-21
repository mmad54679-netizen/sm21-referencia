// namespace: Microsoft.CSharp.RuntimeBinder
// kind: interface
// source: dump.cs lines 367407-367443

internal interface ICSharpBinder // TypeDefIndex: 6501
{
	// Properties
	public abstract Type CallingContext { get; }
	public abstract bool IsChecked { get; }
	public abstract bool IsBinderThatCanHaveRefReceiver { get; }
	public abstract BindingFlag BindingFlags { get; }
	public abstract string Name { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract CSharpArgumentInfo GetArgumentInfo(int index);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract Type get_CallingContext();

	// RVA: -1 Offset: -1 Slot: 2
	public abstract bool get_IsChecked();

	// RVA: -1 Offset: -1 Slot: 3
	public abstract bool get_IsBinderThatCanHaveRefReceiver();

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void PopulateSymbolTableWithName(SymbolTable symbolTable, Type callingType, ArgumentObject[] arguments);

	// RVA: -1 Offset: -1 Slot: 5
	public abstract Expr DispatchPayload(RuntimeBinder runtimeBinder, ArgumentObject[] arguments, LocalVariableSymbol[] locals);

	// RVA: -1 Offset: -1 Slot: 6
	public abstract BindingFlag get_BindingFlags();

	// RVA: -1 Offset: -1 Slot: 7
	public abstract string get_Name();
}

// Namespace: Microsoft.CSharp.RuntimeBinder
