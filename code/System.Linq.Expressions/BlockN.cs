// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 243986-244012

internal class BlockN : BlockExpression // TypeDefIndex: 3174
{
	// Fields
	private IReadOnlyList<Expression> _expressions; // 0x10

	// Properties
	internal override int ExpressionCount { get; }

	// Methods

	// RVA: 0x22C1320 Offset: 0x22C1320 VA: 0x22C1320
	internal void .ctor(IReadOnlyList<Expression> expressions) { }

	// RVA: 0x22C1348 Offset: 0x22C1348 VA: 0x22C1348 Slot: 10
	internal override Expression GetExpression(int index) { }

	// RVA: 0x22C1408 Offset: 0x22C1408 VA: 0x22C1408 Slot: 11
	internal override int get_ExpressionCount() { }

	// RVA: 0x22C14B8 Offset: 0x22C14B8 VA: 0x22C14B8 Slot: 12
	internal override ReadOnlyCollection<Expression> GetOrMakeExpressions() { }

	// RVA: 0x22C1508 Offset: 0x22C1508 VA: 0x22C1508 Slot: 14
	internal override BlockExpression Rewrite(ReadOnlyCollection<ParameterExpression> variables, Expression[] args) { }
}

// Namespace: System.Linq.Expressions
