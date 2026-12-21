// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 243815-243867

public class BlockExpression : Expression // TypeDefIndex: 3169
{
	// Properties
	public ReadOnlyCollection<Expression> Expressions { get; }
	public ReadOnlyCollection<ParameterExpression> Variables { get; }
	public sealed override ExpressionType NodeType { get; }
	public override Type Type { get; }
	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDAA5A4 Offset: 0xDAA5A4 VA: 0xDAA5A4
	internal virtual int ExpressionCount { get; }

	// Methods

	// RVA: 0x22C0A78 Offset: 0x22C0A78 VA: 0x22C0A78
	public ReadOnlyCollection<Expression> get_Expressions() { }

	// RVA: 0x22C0A84 Offset: 0x22C0A84 VA: 0x22C0A84
	public ReadOnlyCollection<ParameterExpression> get_Variables() { }

	// RVA: 0x22C021C Offset: 0x22C021C VA: 0x22C021C
	internal void .ctor() { }

	// RVA: 0x22C0A94 Offset: 0x22C0A94 VA: 0x22C0A94 Slot: 9
	protected internal override Expression Accept(ExpressionVisitor visitor) { }

	// RVA: 0x22C0ABC Offset: 0x22C0ABC VA: 0x22C0ABC Slot: 4
	public sealed override ExpressionType get_NodeType() { }

	// RVA: 0x22C0AC4 Offset: 0x22C0AC4 VA: 0x22C0AC4 Slot: 5
	public override Type get_Type() { }

	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDA7F24 Offset: 0xDA7F24 VA: 0xDA7F24
	// RVA: 0x22C0B10 Offset: 0x22C0B10 VA: 0x22C0B10 Slot: 10
	internal virtual Expression GetExpression(int index) { }

	// RVA: 0x22C0B54 Offset: 0x22C0B54 VA: 0x22C0B54 Slot: 11
	internal virtual int get_ExpressionCount() { }

	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDA7F34 Offset: 0xDA7F34 VA: 0xDA7F34
	// RVA: 0x22C0B98 Offset: 0x22C0B98 VA: 0x22C0B98 Slot: 12
	internal virtual ReadOnlyCollection<Expression> GetOrMakeExpressions() { }

	// RVA: 0x22C0BDC Offset: 0x22C0BDC VA: 0x22C0BDC Slot: 13
	internal virtual ReadOnlyCollection<ParameterExpression> GetOrMakeVariables() { }

	[ExcludeFromCodeCoverageAttribute] // RVA: 0xDA7F44 Offset: 0xDA7F44 VA: 0xDA7F44
	// RVA: 0x22C0C44 Offset: 0x22C0C44 VA: 0x22C0C44 Slot: 14
	internal virtual BlockExpression Rewrite(ReadOnlyCollection<ParameterExpression> variables, Expression[] args) { }

	// RVA: 0x22C038C Offset: 0x22C038C VA: 0x22C038C
	internal static ReadOnlyCollection<Expression> ReturnReadOnlyExpressions(BlockExpression provider, ref object collection) { }
}

// Namespace: System.Linq.Expressions
