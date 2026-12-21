// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 246964-246990

internal sealed class InstanceMethodCallExpressionN : InstanceMethodCallExpression, IArgumentProvider // TypeDefIndex: 3248
{
	// Fields
	private IReadOnlyList<Expression> _arguments; // 0x20

	// Properties
	public override int ArgumentCount { get; }

	// Methods

	// RVA: 0x1D861AC Offset: 0x1D861AC VA: 0x1D861AC
	public void .ctor(MethodInfo method, Expression instance, IReadOnlyList<Expression> args) { }

	// RVA: 0x1D861E4 Offset: 0x1D861E4 VA: 0x1D861E4 Slot: 15
	public override Expression GetArgument(int index) { }

	// RVA: 0x1D862A4 Offset: 0x1D862A4 VA: 0x1D862A4 Slot: 16
	public override int get_ArgumentCount() { }

	// RVA: 0x1D86354 Offset: 0x1D86354 VA: 0x1D86354 Slot: 13
	internal override ReadOnlyCollection<Expression> GetOrMakeArguments() { }

	// RVA: 0x1D863A4 Offset: 0x1D863A4 VA: 0x1D863A4 Slot: 14
	internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }
}

// Namespace: System.Linq.Expressions
