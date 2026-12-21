// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 373233-373291

internal sealed class ExprProperty : ExprWithType, IExprWithArgs // TypeDefIndex: 6646
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE11614 Offset: 0xE11614 VA: 0xE11614
	private Expr <OptionalArguments>k__BackingField; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE11624 Offset: 0xE11624 VA: 0xE11624
	private ExprMemberGroup <MemberGroup>k__BackingField; // 0x50
	[CompilerGeneratedAttribute] // RVA: 0xE11634 Offset: 0xE11634 VA: 0xE11634
	private readonly Expr <OptionalObjectThrough>k__BackingField; // 0x58
	[CompilerGeneratedAttribute] // RVA: 0xE11644 Offset: 0xE11644 VA: 0xE11644
	private readonly PropWithType <PropWithTypeSlot>k__BackingField; // 0x60
	[CompilerGeneratedAttribute] // RVA: 0xE11654 Offset: 0xE11654 VA: 0xE11654
	private readonly MethWithType <MethWithTypeSet>k__BackingField; // 0x68

	// Properties
	public Expr OptionalArguments { get; set; }
	public ExprMemberGroup MemberGroup { get; set; }
	public Expr OptionalObjectThrough { get; }
	public PropWithType PropWithTypeSlot { get; }
	public MethWithType MethWithTypeSet { get; }

	// Methods

	// RVA: 0x1CC9600 Offset: 0x1CC9600 VA: 0x1CC9600
	public void .ctor(CType type, Expr pOptionalObjectThrough, Expr pOptionalArguments, ExprMemberGroup pMemberGroup, PropWithType pwtSlot, MethWithType mwtSet) { }

	[CompilerGeneratedAttribute] // RVA: 0xE121F8 Offset: 0xE121F8 VA: 0xE121F8
	// RVA: 0x1CCB100 Offset: 0x1CCB100 VA: 0x1CCB100 Slot: 4
	public Expr get_OptionalArguments() { }

	[CompilerGeneratedAttribute] // RVA: 0xE12208 Offset: 0xE12208 VA: 0xE12208
	// RVA: 0x1CCB108 Offset: 0x1CCB108 VA: 0x1CCB108 Slot: 5
	public void set_OptionalArguments(Expr value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE12218 Offset: 0xE12218 VA: 0xE12218
	// RVA: 0x1CCB110 Offset: 0x1CCB110 VA: 0x1CCB110
	public ExprMemberGroup get_MemberGroup() { }

	[CompilerGeneratedAttribute] // RVA: 0xE12228 Offset: 0xE12228 VA: 0xE12228
	// RVA: 0x1CCB118 Offset: 0x1CCB118 VA: 0x1CCB118
	public void set_MemberGroup(ExprMemberGroup value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE12238 Offset: 0xE12238 VA: 0xE12238
	// RVA: 0x1CCB120 Offset: 0x1CCB120 VA: 0x1CCB120
	public Expr get_OptionalObjectThrough() { }

	[CompilerGeneratedAttribute] // RVA: 0xE12248 Offset: 0xE12248 VA: 0xE12248
	// RVA: 0x1CCB128 Offset: 0x1CCB128 VA: 0x1CCB128
	public PropWithType get_PropWithTypeSlot() { }

	[CompilerGeneratedAttribute] // RVA: 0xE12258 Offset: 0xE12258 VA: 0xE12258
	// RVA: 0x1CCB130 Offset: 0x1CCB130 VA: 0x1CCB130
	public MethWithType get_MethWithTypeSet() { }

	// RVA: 0x1CCB138 Offset: 0x1CCB138 VA: 0x1CCB138 Slot: 6
	private SymWithType Microsoft.CSharp.RuntimeBinder.Semantics.IExprWithArgs.GetSymWithType() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
