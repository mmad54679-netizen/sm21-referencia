// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 372431-372468

internal sealed class ExprBinOp : ExprOperator // TypeDefIndex: 6623
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE11324 Offset: 0xE11324 VA: 0xE11324
	private Expr <OptionalLeftChild>k__BackingField; // 0x60
	[CompilerGeneratedAttribute] // RVA: 0xE11334 Offset: 0xE11334 VA: 0xE11334
	private Expr <OptionalRightChild>k__BackingField; // 0x68

	// Properties
	public Expr OptionalLeftChild { get; set; }
	public Expr OptionalRightChild { get; set; }

	// Methods

	// RVA: 0x1CC8D50 Offset: 0x1CC8D50 VA: 0x1CC8D50
	public void .ctor(ExpressionKind kind, CType type, Expr left, Expr right) { }

	[CompilerGeneratedAttribute] // RVA: 0xE11D38 Offset: 0xE11D38 VA: 0xE11D38
	// RVA: 0x1CC8DE0 Offset: 0x1CC8DE0 VA: 0x1CC8DE0
	public Expr get_OptionalLeftChild() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11D48 Offset: 0xE11D48 VA: 0xE11D48
	// RVA: 0x1CC8DE8 Offset: 0x1CC8DE8 VA: 0x1CC8DE8
	public void set_OptionalLeftChild(Expr value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE11D58 Offset: 0xE11D58 VA: 0xE11D58
	// RVA: 0x1CC8DF0 Offset: 0x1CC8DF0 VA: 0x1CC8DF0
	public Expr get_OptionalRightChild() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11D68 Offset: 0xE11D68 VA: 0xE11D68
	// RVA: 0x1CC8DF8 Offset: 0x1CC8DF8 VA: 0x1CC8DF8
	public void set_OptionalRightChild(Expr value) { }

	// RVA: 0x1CC8E00 Offset: 0x1CC8E00 VA: 0x1CC8E00
	public void SetAssignment() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
