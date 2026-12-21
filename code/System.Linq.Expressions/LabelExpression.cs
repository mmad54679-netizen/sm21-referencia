// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 246096-246136

public sealed class LabelExpression : Expression // TypeDefIndex: 3223
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDA681C Offset: 0xDA681C VA: 0xDA681C
	private readonly LabelTarget <Target>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDA682C Offset: 0xDA682C VA: 0xDA682C
	private readonly Expression <DefaultValue>k__BackingField; // 0x18

	// Properties
	public sealed override Type Type { get; }
	public sealed override ExpressionType NodeType { get; }
	public LabelTarget Target { get; }
	public Expression DefaultValue { get; }

	// Methods

	// RVA: 0x210DC00 Offset: 0x210DC00 VA: 0x210DC00
	internal void .ctor(LabelTarget label, Expression defaultValue) { }

	// RVA: 0x210DC80 Offset: 0x210DC80 VA: 0x210DC80 Slot: 5
	public sealed override Type get_Type() { }

	// RVA: 0x210DC9C Offset: 0x210DC9C VA: 0x210DC9C Slot: 4
	public sealed override ExpressionType get_NodeType() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA9298 Offset: 0xDA9298 VA: 0xDA9298
	// RVA: 0x210DCA4 Offset: 0x210DCA4 VA: 0x210DCA4
	public LabelTarget get_Target() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA92A8 Offset: 0xDA92A8 VA: 0xDA92A8
	// RVA: 0x210DCAC Offset: 0x210DCAC VA: 0x210DCAC
	public Expression get_DefaultValue() { }

	// RVA: 0x210DCB4 Offset: 0x210DCB4 VA: 0x210DCB4 Slot: 9
	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	// RVA: 0x210DCE0 Offset: 0x210DCE0 VA: 0x210DCE0
	public LabelExpression Update(LabelTarget target, Expression defaultValue) { }
}

// Namespace: System.Linq.Expressions
