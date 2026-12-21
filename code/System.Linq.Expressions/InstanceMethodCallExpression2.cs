// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 247211-247238

internal sealed class InstanceMethodCallExpression2 : InstanceMethodCallExpression, IArgumentProvider // TypeDefIndex: 3257
{
	// Fields
	private object _arg0; // 0x20
	private readonly Expression _arg1; // 0x28

	// Properties
	public override int ArgumentCount { get; }

	// Methods

	// RVA: 0x1D85BF4 Offset: 0x1D85BF4 VA: 0x1D85BF4
	public void .ctor(MethodInfo method, Expression instance, Expression arg0, Expression arg1) { }

	// RVA: 0x1D85C34 Offset: 0x1D85C34 VA: 0x1D85C34 Slot: 15
	public override Expression GetArgument(int index) { }

	// RVA: 0x1D85CE4 Offset: 0x1D85CE4 VA: 0x1D85CE4 Slot: 16
	public override int get_ArgumentCount() { }

	// RVA: 0x1D85CEC Offset: 0x1D85CEC VA: 0x1D85CEC Slot: 13
	internal override ReadOnlyCollection<Expression> GetOrMakeArguments() { }

	// RVA: 0x1D85CF8 Offset: 0x1D85CF8 VA: 0x1D85CF8 Slot: 14
	internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }
}

// Namespace: System.Linq.Expressions
