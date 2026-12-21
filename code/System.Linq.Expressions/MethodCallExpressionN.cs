// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 246937-246963

internal sealed class MethodCallExpressionN : MethodCallExpression, IArgumentProvider // TypeDefIndex: 3247
{
	// Fields
	private IReadOnlyList<Expression> _arguments; // 0x18

	// Properties
	public override int ArgumentCount { get; }

	// Methods

	// RVA: 0x210F9D0 Offset: 0x210F9D0 VA: 0x210F9D0
	public void .ctor(MethodInfo method, IReadOnlyList<Expression> args) { }

	// RVA: 0x210F9F8 Offset: 0x210F9F8 VA: 0x210F9F8 Slot: 15
	public override Expression GetArgument(int index) { }

	// RVA: 0x210FAB8 Offset: 0x210FAB8 VA: 0x210FAB8 Slot: 16
	public override int get_ArgumentCount() { }

	// RVA: 0x210FB68 Offset: 0x210FB68 VA: 0x210FB68 Slot: 13
	internal override ReadOnlyCollection<Expression> GetOrMakeArguments() { }

	// RVA: 0x210FBB8 Offset: 0x210FBB8 VA: 0x210FBB8 Slot: 14
	internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }
}

// Namespace: System.Linq.Expressions
