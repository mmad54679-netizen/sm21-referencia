// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 246040-246066

internal sealed class InvocationExpression4 : InvocationExpression // TypeDefIndex: 3221
{
	// Fields
	private object _arg0; // 0x20
	private readonly Expression _arg1; // 0x28
	private readonly Expression _arg2; // 0x30
	private readonly Expression _arg3; // 0x38

	// Properties
	public override int ArgumentCount { get; }

	// Methods

	// RVA: 0x210D534 Offset: 0x210D534 VA: 0x210D534
	public void .ctor(Expression lambda, Type returnType, Expression arg0, Expression arg1, Expression arg2, Expression arg3) { }

	// RVA: 0x210D57C Offset: 0x210D57C VA: 0x210D57C Slot: 12
	public override Expression GetArgument(int index) { }

	// RVA: 0x210D650 Offset: 0x210D650 VA: 0x210D650 Slot: 13
	public override int get_ArgumentCount() { }

	// RVA: 0x210D658 Offset: 0x210D658 VA: 0x210D658 Slot: 14
	internal override InvocationExpression Rewrite(Expression lambda, Expression[] arguments) { }
}

// Namespace: System.Linq.Expressions
