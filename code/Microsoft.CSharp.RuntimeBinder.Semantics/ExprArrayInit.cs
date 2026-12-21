// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 372339-372398

internal sealed class ExprArrayInit : ExprWithType // TypeDefIndex: 6621
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE112C4 Offset: 0xE112C4 VA: 0xE112C4
	private Expr <OptionalArguments>k__BackingField; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE112D4 Offset: 0xE112D4 VA: 0xE112D4
	private Expr <OptionalArgumentDimensions>k__BackingField; // 0x50
	[CompilerGeneratedAttribute] // RVA: 0xE112E4 Offset: 0xE112E4 VA: 0xE112E4
	private readonly int[] <DimensionSizes>k__BackingField; // 0x58
	[CompilerGeneratedAttribute] // RVA: 0xE112F4 Offset: 0xE112F4 VA: 0xE112F4
	private int <DimensionSize>k__BackingField; // 0x60
	[CompilerGeneratedAttribute] // RVA: 0xE11304 Offset: 0xE11304 VA: 0xE11304
	private bool <GeneratedForParamArray>k__BackingField; // 0x64

	// Properties
	public Expr OptionalArguments { get; set; }
	public Expr OptionalArgumentDimensions { get; set; }
	public int[] DimensionSizes { get; }
	public int DimensionSize { set; }
	public bool GeneratedForParamArray { get; set; }

	// Methods

	// RVA: 0x1CC8C18 Offset: 0x1CC8C18 VA: 0x1CC8C18
	public void .ctor(CType type, Expr arguments, Expr argumentDimensions, int[] dimensionSizes, int dimensionSize) { }

	[CompilerGeneratedAttribute] // RVA: 0xE11C98 Offset: 0xE11C98 VA: 0xE11C98
	// RVA: 0x1CC8C78 Offset: 0x1CC8C78 VA: 0x1CC8C78
	public Expr get_OptionalArguments() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11CA8 Offset: 0xE11CA8 VA: 0xE11CA8
	// RVA: 0x1CC8C80 Offset: 0x1CC8C80 VA: 0x1CC8C80
	public void set_OptionalArguments(Expr value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE11CB8 Offset: 0xE11CB8 VA: 0xE11CB8
	// RVA: 0x1CC8C88 Offset: 0x1CC8C88 VA: 0x1CC8C88
	public Expr get_OptionalArgumentDimensions() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11CC8 Offset: 0xE11CC8 VA: 0xE11CC8
	// RVA: 0x1CC8C90 Offset: 0x1CC8C90 VA: 0x1CC8C90
	public void set_OptionalArgumentDimensions(Expr value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE11CD8 Offset: 0xE11CD8 VA: 0xE11CD8
	// RVA: 0x1CC8C98 Offset: 0x1CC8C98 VA: 0x1CC8C98
	public int[] get_DimensionSizes() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11CE8 Offset: 0xE11CE8 VA: 0xE11CE8
	// RVA: 0x1CC8CA0 Offset: 0x1CC8CA0 VA: 0x1CC8CA0
	public void set_DimensionSize(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE11CF8 Offset: 0xE11CF8 VA: 0xE11CF8
	// RVA: 0x1CC8CA8 Offset: 0x1CC8CA8 VA: 0x1CC8CA8
	public bool get_GeneratedForParamArray() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11D08 Offset: 0xE11D08 VA: 0xE11D08
	// RVA: 0x1CC8CB0 Offset: 0x1CC8CB0 VA: 0x1CC8CB0
	public void set_GeneratedForParamArray(bool value) { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
