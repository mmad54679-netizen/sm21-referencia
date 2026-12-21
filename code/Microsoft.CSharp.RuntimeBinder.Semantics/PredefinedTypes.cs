// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 374238-374269

internal sealed class PredefinedTypes // TypeDefIndex: 6670
{
	// Fields
	private SymbolTable _runtimeBinderSymbolTable; // 0x10
	private readonly BSYMMGR _symbolManager; // 0x18
	private AggregateSymbol[] _predefSyms; // 0x20

	// Methods

	// RVA: 0x1C66B18 Offset: 0x1C66B18 VA: 0x1C66B18
	public void .ctor(BSYMMGR symbolManager) { }

	// RVA: 0x1C66B44 Offset: 0x1C66B44 VA: 0x1C66B44
	private AggregateSymbol DelayLoadPredefSym(PredefinedType pt) { }

	// RVA: 0x1C66BE4 Offset: 0x1C66BE4 VA: 0x1C66BE4
	internal static AggregateSymbol InitializePredefinedType(AggregateSymbol sym, PredefinedType pt) { }

	// RVA: 0x1C66C30 Offset: 0x1C66C30 VA: 0x1C66C30
	public void Init(SymbolTable symtable) { }

	// RVA: 0x1C66C98 Offset: 0x1C66C98 VA: 0x1C66C98
	public AggregateSymbol GetPredefinedAggregate(PredefinedType pt) { }

	// RVA: 0x1C66D30 Offset: 0x1C66D30 VA: 0x1C66D30
	private static string GetNiceName(PredefinedType pt) { }

	// RVA: 0x1C66D94 Offset: 0x1C66D94 VA: 0x1C66D94
	public static string GetNiceName(AggregateSymbol type) { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
