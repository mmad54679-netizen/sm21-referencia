// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 244067-244097

internal class ScopeN : ScopeExpression // TypeDefIndex: 3177
{
	// Fields
	private IReadOnlyList<Expression> _body; // 0x18

	// Properties
	protected IReadOnlyList<Expression> Body { get; }
	internal override int ExpressionCount { get; }

	// Methods

	// RVA: 0x2110C28 Offset: 0x2110C28 VA: 0x2110C28
	internal void .ctor(IReadOnlyList<ParameterExpression> variables, IReadOnlyList<Expression> body) { }

	// RVA: 0x2110C60 Offset: 0x2110C60 VA: 0x2110C60
	protected IReadOnlyList<Expression> get_Body() { }

	// RVA: 0x2110C68 Offset: 0x2110C68 VA: 0x2110C68 Slot: 10
	internal override Expression GetExpression(int index) { }

	// RVA: 0x2110D28 Offset: 0x2110D28 VA: 0x2110D28 Slot: 11
	internal override int get_ExpressionCount() { }

	// RVA: 0x2110DD8 Offset: 0x2110DD8 VA: 0x2110DD8 Slot: 12
	internal override ReadOnlyCollection<Expression> GetOrMakeExpressions() { }

	// RVA: 0x2110E28 Offset: 0x2110E28 VA: 0x2110E28 Slot: 14
	internal override BlockExpression Rewrite(ReadOnlyCollection<ParameterExpression> variables, Expression[] args) { }
}

// Namespace: System.Linq.Expressions
