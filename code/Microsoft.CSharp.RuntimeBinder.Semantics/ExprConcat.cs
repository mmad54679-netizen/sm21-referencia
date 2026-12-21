// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 372715-372752

internal sealed class ExprConcat : ExprWithType // TypeDefIndex: 6631
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE11424 Offset: 0xE11424 VA: 0xE11424
	private Expr <FirstArgument>k__BackingField; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE11434 Offset: 0xE11434 VA: 0xE11434
	private Expr <SecondArgument>k__BackingField; // 0x50

	// Properties
	public Expr FirstArgument { get; set; }
	public Expr SecondArgument { get; set; }

	// Methods

	// RVA: 0x1CC90F4 Offset: 0x1CC90F4 VA: 0x1CC90F4
	public void .ctor(Expr first, Expr second) { }

	// RVA: 0x1CC914C Offset: 0x1CC914C VA: 0x1CC914C
	private static CType TypeFromOperands(Expr first, Expr second) { }

	[CompilerGeneratedAttribute] // RVA: 0xE11F18 Offset: 0xE11F18 VA: 0xE11F18
	// RVA: 0x1CC9194 Offset: 0x1CC9194 VA: 0x1CC9194
	public Expr get_FirstArgument() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11F28 Offset: 0xE11F28 VA: 0xE11F28
	// RVA: 0x1CC919C Offset: 0x1CC919C VA: 0x1CC919C
	public void set_FirstArgument(Expr value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE11F38 Offset: 0xE11F38 VA: 0xE11F38
	// RVA: 0x1CC91A4 Offset: 0x1CC91A4 VA: 0x1CC91A4
	public Expr get_SecondArgument() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11F48 Offset: 0xE11F48 VA: 0xE11F48
	// RVA: 0x1CC91AC Offset: 0x1CC91AC VA: 0x1CC91AC
	public void set_SecondArgument(Expr value) { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
