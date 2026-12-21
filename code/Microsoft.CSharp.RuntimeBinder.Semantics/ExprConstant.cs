// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 372753-372795

internal sealed class ExprConstant : ExprWithType // TypeDefIndex: 6632
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE11444 Offset: 0xE11444 VA: 0xE11444
	private Expr <OptionalConstructorCall>k__BackingField; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE11454 Offset: 0xE11454 VA: 0xE11454
	private readonly ConstVal <Val>k__BackingField; // 0x50

	// Properties
	public Expr OptionalConstructorCall { get; set; }
	public bool IsZero { get; }
	public ConstVal Val { get; }
	public ulong UInt64Value { get; }
	public long Int64Value { get; }

	// Methods

	// RVA: 0x1CC91B4 Offset: 0x1CC91B4 VA: 0x1CC91B4
	public void .ctor(CType type, ConstVal value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE11F58 Offset: 0xE11F58 VA: 0xE11F58
	// RVA: 0x1CC91F8 Offset: 0x1CC91F8 VA: 0x1CC91F8
	public Expr get_OptionalConstructorCall() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11F68 Offset: 0xE11F68 VA: 0xE11F68
	// RVA: 0x1CC9200 Offset: 0x1CC9200 VA: 0x1CC9200
	public void set_OptionalConstructorCall(Expr value) { }

	// RVA: 0x1CC870C Offset: 0x1CC870C VA: 0x1CC870C
	public bool get_IsZero() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11F78 Offset: 0xE11F78 VA: 0xE11F78
	// RVA: 0x1CC9208 Offset: 0x1CC9208 VA: 0x1CC9208
	public ConstVal get_Val() { }

	// RVA: 0x1CC9210 Offset: 0x1CC9210 VA: 0x1CC9210
	public ulong get_UInt64Value() { }

	// RVA: 0x1CC9238 Offset: 0x1CC9238 VA: 0x1CC9238
	public long get_Int64Value() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
