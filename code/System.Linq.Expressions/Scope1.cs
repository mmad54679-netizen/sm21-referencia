// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 244037-244066

internal sealed class Scope1 : ScopeExpression // TypeDefIndex: 3176
{
	// Fields
	private object _body; // 0x18

	// Properties
	internal override int ExpressionCount { get; }

	// Methods

	// RVA: 0x2110924 Offset: 0x2110924 VA: 0x2110924
	internal void .ctor(IReadOnlyList<ParameterExpression> variables, Expression body) { }

	// RVA: 0x211095C Offset: 0x211095C VA: 0x211095C
	private void .ctor(IReadOnlyList<ParameterExpression> variables, object body) { }

	// RVA: 0x21109C0 Offset: 0x21109C0 VA: 0x21109C0 Slot: 10
	internal override Expression GetExpression(int index) { }

	// RVA: 0x2110A44 Offset: 0x2110A44 VA: 0x2110A44 Slot: 11
	internal override int get_ExpressionCount() { }

	// RVA: 0x2110A4C Offset: 0x2110A4C VA: 0x2110A4C Slot: 12
	internal override ReadOnlyCollection<Expression> GetOrMakeExpressions() { }

	// RVA: 0x2110A58 Offset: 0x2110A58 VA: 0x2110A58 Slot: 14
	internal override BlockExpression Rewrite(ReadOnlyCollection<ParameterExpression> variables, Expression[] args) { }
}

// Namespace: System.Linq.Expressions
