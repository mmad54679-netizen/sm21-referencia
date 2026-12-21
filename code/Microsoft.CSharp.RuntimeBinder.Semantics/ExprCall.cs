// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 372528-372620

internal sealed class ExprCall : ExprWithType, IExprWithArgs // TypeDefIndex: 6626
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE11374 Offset: 0xE11374 VA: 0xE11374
	private Expr <OptionalArguments>k__BackingField; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE11384 Offset: 0xE11384 VA: 0xE11384
	private ExprMemberGroup <MemberGroup>k__BackingField; // 0x50
	[CompilerGeneratedAttribute] // RVA: 0xE11394 Offset: 0xE11394 VA: 0xE11394
	private MethWithInst <MethWithInst>k__BackingField; // 0x58
	[CompilerGeneratedAttribute] // RVA: 0xE113A4 Offset: 0xE113A4 VA: 0xE113A4
	private PREDEFMETH <PredefinedMethod>k__BackingField; // 0x60
	[CompilerGeneratedAttribute] // RVA: 0xE113B4 Offset: 0xE113B4 VA: 0xE113B4
	private NullableCallLiftKind <NullableCallLiftKind>k__BackingField; // 0x64
	[CompilerGeneratedAttribute] // RVA: 0xE113C4 Offset: 0xE113C4 VA: 0xE113C4
	private Expr <PConversions>k__BackingField; // 0x68
	[CompilerGeneratedAttribute] // RVA: 0xE113D4 Offset: 0xE113D4 VA: 0xE113D4
	private Expr <CastOfNonLiftedResultToLiftedType>k__BackingField; // 0x70

	// Properties
	public Expr OptionalArguments { get; set; }
	public ExprMemberGroup MemberGroup { get; set; }
	public MethWithInst MethWithInst { get; set; }
	public PREDEFMETH PredefinedMethod { get; set; }
	public NullableCallLiftKind NullableCallLiftKind { get; set; }
	public Expr PConversions { get; set; }
	public Expr CastOfNonLiftedResultToLiftedType { get; set; }

	// Methods

	// RVA: 0x1CC8F40 Offset: 0x1CC8F40 VA: 0x1CC8F40
	public void .ctor(CType type, EXPRFLAG flags, Expr arguments, ExprMemberGroup member, MethWithInst method) { }

	[CompilerGeneratedAttribute] // RVA: 0xE11DC8 Offset: 0xE11DC8 VA: 0xE11DC8
	// RVA: 0x1CC8FA8 Offset: 0x1CC8FA8 VA: 0x1CC8FA8 Slot: 4
	public Expr get_OptionalArguments() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11DD8 Offset: 0xE11DD8 VA: 0xE11DD8
	// RVA: 0x1CC8FB0 Offset: 0x1CC8FB0 VA: 0x1CC8FB0 Slot: 5
	public void set_OptionalArguments(Expr value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE11DE8 Offset: 0xE11DE8 VA: 0xE11DE8
	// RVA: 0x1CC8FB8 Offset: 0x1CC8FB8 VA: 0x1CC8FB8
	public ExprMemberGroup get_MemberGroup() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11DF8 Offset: 0xE11DF8 VA: 0xE11DF8
	// RVA: 0x1CC8FC0 Offset: 0x1CC8FC0 VA: 0x1CC8FC0
	public void set_MemberGroup(ExprMemberGroup value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE11E08 Offset: 0xE11E08 VA: 0xE11E08
	// RVA: 0x1CC8FC8 Offset: 0x1CC8FC8 VA: 0x1CC8FC8
	public MethWithInst get_MethWithInst() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11E18 Offset: 0xE11E18 VA: 0xE11E18
	// RVA: 0x1CC8FD0 Offset: 0x1CC8FD0 VA: 0x1CC8FD0
	public void set_MethWithInst(MethWithInst value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE11E28 Offset: 0xE11E28 VA: 0xE11E28
	// RVA: 0x1CC8FD8 Offset: 0x1CC8FD8 VA: 0x1CC8FD8
	public PREDEFMETH get_PredefinedMethod() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11E38 Offset: 0xE11E38 VA: 0xE11E38
	// RVA: 0x1CC8FE0 Offset: 0x1CC8FE0 VA: 0x1CC8FE0
	public void set_PredefinedMethod(PREDEFMETH value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE11E48 Offset: 0xE11E48 VA: 0xE11E48
	// RVA: 0x1CC8FE8 Offset: 0x1CC8FE8 VA: 0x1CC8FE8
	public NullableCallLiftKind get_NullableCallLiftKind() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11E58 Offset: 0xE11E58 VA: 0xE11E58
	// RVA: 0x1CC8FF0 Offset: 0x1CC8FF0 VA: 0x1CC8FF0
	public void set_NullableCallLiftKind(NullableCallLiftKind value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE11E68 Offset: 0xE11E68 VA: 0xE11E68
	// RVA: 0x1CC8FF8 Offset: 0x1CC8FF8 VA: 0x1CC8FF8
	public Expr get_PConversions() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11E78 Offset: 0xE11E78 VA: 0xE11E78
	// RVA: 0x1CC9000 Offset: 0x1CC9000 VA: 0x1CC9000
	public void set_PConversions(Expr value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE11E88 Offset: 0xE11E88 VA: 0xE11E88
	// RVA: 0x1CC9008 Offset: 0x1CC9008 VA: 0x1CC9008
	public Expr get_CastOfNonLiftedResultToLiftedType() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11E98 Offset: 0xE11E98 VA: 0xE11E98
	// RVA: 0x1CC9010 Offset: 0x1CC9010 VA: 0x1CC9010
	public void set_CastOfNonLiftedResultToLiftedType(Expr value) { }

	// RVA: 0x1CC9018 Offset: 0x1CC9018 VA: 0x1CC9018 Slot: 6
	private SymWithType Microsoft.CSharp.RuntimeBinder.Semantics.IExprWithArgs.GetSymWithType() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
