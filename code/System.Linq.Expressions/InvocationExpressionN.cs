// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 245920-245943

internal sealed class InvocationExpressionN : InvocationExpression // TypeDefIndex: 3216
{
	// Fields
	private IReadOnlyList<Expression> _arguments; // 0x20

	// Properties
	public override int ArgumentCount { get; }

	// Methods

	// RVA: 0x210D9E0 Offset: 0x210D9E0 VA: 0x210D9E0
	public void .ctor(Expression lambda, IReadOnlyList<Expression> arguments, Type returnType) { }

	// RVA: 0x210DA0C Offset: 0x210DA0C VA: 0x210DA0C Slot: 12
	public override Expression GetArgument(int index) { }

	// RVA: 0x210DACC Offset: 0x210DACC VA: 0x210DACC Slot: 13
	public override int get_ArgumentCount() { }

	// RVA: 0x210DB7C Offset: 0x210DB7C VA: 0x210DB7C Slot: 14
	internal override InvocationExpression Rewrite(Expression lambda, Expression[] arguments) { }
}

// Namespace: System.Linq.Expressions
