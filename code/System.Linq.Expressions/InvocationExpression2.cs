// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 245989-246013

internal sealed class InvocationExpression2 : InvocationExpression // TypeDefIndex: 3219
{
	// Fields
	private object _arg0; // 0x20
	private readonly Expression _arg1; // 0x28

	// Properties
	public override int ArgumentCount { get; }

	// Methods

	// RVA: 0x210D15C Offset: 0x210D15C VA: 0x210D15C
	public void .ctor(Expression lambda, Type returnType, Expression arg0, Expression arg1) { }

	// RVA: 0x210D190 Offset: 0x210D190 VA: 0x210D190 Slot: 12
	public override Expression GetArgument(int index) { }

	// RVA: 0x210D240 Offset: 0x210D240 VA: 0x210D240 Slot: 13
	public override int get_ArgumentCount() { }

	// RVA: 0x210D248 Offset: 0x210D248 VA: 0x210D248 Slot: 14
	internal override InvocationExpression Rewrite(Expression lambda, Expression[] arguments) { }
}

// Namespace: System.Linq.Expressions
