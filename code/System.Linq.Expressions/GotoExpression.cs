// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 245741-245791

public sealed class GotoExpression : Expression // TypeDefIndex: 3211
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDA679C Offset: 0xDA679C VA: 0xDA679C
	private readonly Type <Type>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDA67AC Offset: 0xDA67AC VA: 0xDA67AC
	private readonly Expression <Value>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDA67BC Offset: 0xDA67BC VA: 0xDA67BC
	private readonly LabelTarget <Target>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xDA67CC Offset: 0xDA67CC VA: 0xDA67CC
	private readonly GotoExpressionKind <Kind>k__BackingField; // 0x28

	// Properties
	public sealed override Type Type { get; }
	public sealed override ExpressionType NodeType { get; }
	public Expression Value { get; }
	public LabelTarget Target { get; }
	public GotoExpressionKind Kind { get; }

	// Methods

	// RVA: 0x1D85494 Offset: 0x1D85494 VA: 0x1D85494
	internal void .ctor(GotoExpressionKind kind, LabelTarget target, Expression value, Type type) { }

	[CompilerGeneratedAttribute] // RVA: 0xDA91F8 Offset: 0xDA91F8 VA: 0xDA91F8
	// RVA: 0x1D8552C Offset: 0x1D8552C VA: 0x1D8552C Slot: 5
	public sealed override Type get_Type() { }

	// RVA: 0x1D85534 Offset: 0x1D85534 VA: 0x1D85534 Slot: 4
	public sealed override ExpressionType get_NodeType() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9208 Offset: 0xDA9208 VA: 0xDA9208
	// RVA: 0x1D8553C Offset: 0x1D8553C VA: 0x1D8553C
	public Expression get_Value() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9218 Offset: 0xDA9218 VA: 0xDA9218
	// RVA: 0x1D85544 Offset: 0x1D85544 VA: 0x1D85544
	public LabelTarget get_Target() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9228 Offset: 0xDA9228 VA: 0xDA9228
	// RVA: 0x1D8554C Offset: 0x1D8554C VA: 0x1D8554C
	public GotoExpressionKind get_Kind() { }

	// RVA: 0x1D85554 Offset: 0x1D85554 VA: 0x1D85554 Slot: 9
	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	// RVA: 0x1D84A78 Offset: 0x1D84A78 VA: 0x1D84A78
	public GotoExpression Update(LabelTarget target, Expression value) { }
}

// Namespace: System.Linq.Expressions
