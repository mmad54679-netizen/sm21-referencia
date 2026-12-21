// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 242807-242831

internal sealed class CoalesceConversionBinaryExpression : BinaryExpression // TypeDefIndex: 3136
{
	// Fields
	private readonly LambdaExpression _conversion; // 0x20

	// Properties
	public sealed override ExpressionType NodeType { get; }
	public sealed override Type Type { get; }

	// Methods

	// RVA: 0x22C2170 Offset: 0x22C2170 VA: 0x22C2170
	internal void .ctor(Expression left, Expression right, LambdaExpression conversion) { }

	// RVA: 0x22C2198 Offset: 0x22C2198 VA: 0x22C2198 Slot: 11
	internal override LambdaExpression GetConversion() { }

	// RVA: 0x22C21A0 Offset: 0x22C21A0 VA: 0x22C21A0 Slot: 4
	public sealed override ExpressionType get_NodeType() { }

	// RVA: 0x22C21A8 Offset: 0x22C21A8 VA: 0x22C21A8 Slot: 5
	public sealed override Type get_Type() { }
}

// Namespace: System.Linq.Expressions
