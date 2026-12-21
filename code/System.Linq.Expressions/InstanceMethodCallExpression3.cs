// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 247239-247268

internal sealed class InstanceMethodCallExpression3 : InstanceMethodCallExpression, IArgumentProvider // TypeDefIndex: 3258
{
	// Fields
	private object _arg0; // 0x20
	private readonly Expression _arg1; // 0x28
	private readonly Expression _arg2; // 0x30

	// Properties
	public override int ArgumentCount { get; }

	// Methods

	// RVA: 0x1D85E88 Offset: 0x1D85E88 VA: 0x1D85E88
	public void .ctor(MethodInfo method, Expression instance, Expression arg0, Expression arg1, Expression arg2) { }

	// RVA: 0x1D85ED4 Offset: 0x1D85ED4 VA: 0x1D85ED4 Slot: 15
	public override Expression GetArgument(int index) { }

	// RVA: 0x1D85F94 Offset: 0x1D85F94 VA: 0x1D85F94 Slot: 16
	public override int get_ArgumentCount() { }

	// RVA: 0x1D85F9C Offset: 0x1D85F9C VA: 0x1D85F9C Slot: 13
	internal override ReadOnlyCollection<Expression> GetOrMakeArguments() { }

	// RVA: 0x1D85FA8 Offset: 0x1D85FA8 VA: 0x1D85FA8 Slot: 14
	internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }
}

// Namespace: System.Linq.Expressions
[DebuggerTypeProxyAttribute] // RVA: 0xDA5C10 Offset: 0xDA5C10 VA: 0xDA5C10
