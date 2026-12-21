// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 246619-246666

public sealed class LoopExpression : Expression // TypeDefIndex: 3235
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDA689C Offset: 0xDA689C VA: 0xDA689C
	private readonly Expression <Body>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDA68AC Offset: 0xDA68AC VA: 0xDA68AC
	private readonly LabelTarget <BreakLabel>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDA68BC Offset: 0xDA68BC VA: 0xDA68BC
	private readonly LabelTarget <ContinueLabel>k__BackingField; // 0x20

	// Properties
	public sealed override Type Type { get; }
	public sealed override ExpressionType NodeType { get; }
	public Expression Body { get; }
	public LabelTarget BreakLabel { get; }
	public LabelTarget ContinueLabel { get; }

	// Methods

	// RVA: 0x210E128 Offset: 0x210E128 VA: 0x210E128
	internal void .ctor(Expression body, LabelTarget break, LabelTarget continue) { }

	// RVA: 0x210E1B8 Offset: 0x210E1B8 VA: 0x210E1B8 Slot: 5
	public sealed override Type get_Type() { }

	// RVA: 0x210E244 Offset: 0x210E244 VA: 0x210E244 Slot: 4
	public sealed override ExpressionType get_NodeType() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9348 Offset: 0xDA9348 VA: 0xDA9348
	// RVA: 0x210E24C Offset: 0x210E24C VA: 0x210E24C
	public Expression get_Body() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9358 Offset: 0xDA9358 VA: 0xDA9358
	// RVA: 0x210E254 Offset: 0x210E254 VA: 0x210E254
	public LabelTarget get_BreakLabel() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9368 Offset: 0xDA9368 VA: 0xDA9368
	// RVA: 0x210E25C Offset: 0x210E25C VA: 0x210E25C
	public LabelTarget get_ContinueLabel() { }

	// RVA: 0x210E264 Offset: 0x210E264 VA: 0x210E264 Slot: 9
	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	// RVA: 0x210E290 Offset: 0x210E290 VA: 0x210E290
	public LoopExpression Update(LabelTarget breakLabel, LabelTarget continueLabel, Expression body) { }
}

// Namespace: System.Linq.Expressions
