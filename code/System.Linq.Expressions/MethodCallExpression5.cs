// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 247129-247159

internal sealed class MethodCallExpression5 : MethodCallExpression, IArgumentProvider // TypeDefIndex: 3254
{
	// Fields
	private object _arg0; // 0x18
	private readonly Expression _arg1; // 0x20
	private readonly Expression _arg2; // 0x28
	private readonly Expression _arg3; // 0x30
	private readonly Expression _arg4; // 0x38

	// Properties
	public override int ArgumentCount { get; }

	// Methods

	// RVA: 0x210F588 Offset: 0x210F588 VA: 0x210F588
	public void .ctor(MethodInfo method, Expression arg0, Expression arg1, Expression arg2, Expression arg3, Expression arg4) { }

	// RVA: 0x210F5D8 Offset: 0x210F5D8 VA: 0x210F5D8 Slot: 15
	public override Expression GetArgument(int index) { }

	// RVA: 0x210F6B4 Offset: 0x210F6B4 VA: 0x210F6B4 Slot: 16
	public override int get_ArgumentCount() { }

	// RVA: 0x210F6BC Offset: 0x210F6BC VA: 0x210F6BC Slot: 13
	internal override ReadOnlyCollection<Expression> GetOrMakeArguments() { }

	// RVA: 0x210F6C8 Offset: 0x210F6C8 VA: 0x210F6C8 Slot: 14
	internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }
}

// Namespace: System.Linq.Expressions
