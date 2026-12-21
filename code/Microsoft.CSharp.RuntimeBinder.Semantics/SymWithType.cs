// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 375087-375153

internal class SymWithType // TypeDefIndex: 6688
{
	// Fields
	private AggregateType _ats; // 0x10
	private Symbol _sym; // 0x18

	// Properties
	public AggregateType Ats { get; }
	public Symbol Sym { get; }

	// Methods

	// RVA: 0x1C67FDC Offset: 0x1C67FDC VA: 0x1C67FDC
	public void .ctor() { }

	// RVA: 0x1C67FE4 Offset: 0x1C67FE4 VA: 0x1C67FE4
	public void .ctor(Symbol sym, AggregateType ats) { }

	// RVA: 0x1C68024 Offset: 0x1C68024 VA: 0x1C68024 Slot: 4
	public virtual void Clear() { }

	// RVA: 0x1C6802C Offset: 0x1C6802C VA: 0x1C6802C
	public AggregateType get_Ats() { }

	// RVA: 0x1C68034 Offset: 0x1C68034 VA: 0x1C68034
	public Symbol get_Sym() { }

	// RVA: 0x1C6803C Offset: 0x1C6803C VA: 0x1C6803C
	public AggregateType GetType() { }

	// RVA: 0x1C68044 Offset: 0x1C68044 VA: 0x1C68044
	public static bool op_Equality(SymWithType swt1, SymWithType swt2) { }

	// RVA: 0x1C680A4 Offset: 0x1C680A4 VA: 0x1C680A4
	public static bool op_Inequality(SymWithType swt1, SymWithType swt2) { }

	[ExcludeFromCodeCoverageAttribute] // RVA: 0xE12674 Offset: 0xE12674 VA: 0xE12674
	// RVA: 0x1C680C0 Offset: 0x1C680C0 VA: 0x1C680C0 Slot: 0
	public override bool Equals(object obj) { }

	[ExcludeFromCodeCoverageAttribute] // RVA: 0xE12684 Offset: 0xE12684 VA: 0xE12684
	// RVA: 0x1C68170 Offset: 0x1C68170 VA: 0x1C68170 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1C681C4 Offset: 0x1C681C4 VA: 0x1C681C4
	public static bool op_Implicit(SymWithType swt) { }

	// RVA: 0x1C681D8 Offset: 0x1C681D8 VA: 0x1C681D8
	public MethodOrPropertySymbol MethProp() { }

	// RVA: 0x1C6825C Offset: 0x1C6825C VA: 0x1C6825C
	public MethodSymbol Meth() { }

	// RVA: 0x1C682C4 Offset: 0x1C682C4 VA: 0x1C682C4
	public PropertySymbol Prop() { }

	// RVA: 0x1C68348 Offset: 0x1C68348 VA: 0x1C68348
	public FieldSymbol Field() { }

	// RVA: 0x1C683CC Offset: 0x1C683CC VA: 0x1C683CC
	public EventSymbol Event() { }

	// RVA: 0x1C66DFC Offset: 0x1C66DFC VA: 0x1C66DFC
	public void Set(Symbol sym, AggregateType ats) { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
