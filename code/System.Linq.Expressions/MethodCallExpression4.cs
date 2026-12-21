// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 247099-247128

internal sealed class MethodCallExpression4 : MethodCallExpression, IArgumentProvider // TypeDefIndex: 3253
{
	// Fields
	private object _arg0; // 0x18
	private readonly Expression _arg1; // 0x20
	private readonly Expression _arg2; // 0x28
	private readonly Expression _arg3; // 0x30

	// Properties
	public override int ArgumentCount { get; }

	// Methods

	// RVA: 0x210F1C0 Offset: 0x210F1C0 VA: 0x210F1C0
	public void .ctor(MethodInfo method, Expression arg0, Expression arg1, Expression arg2, Expression arg3) { }

	// RVA: 0x210F208 Offset: 0x210F208 VA: 0x210F208 Slot: 15
	public override Expression GetArgument(int index) { }

	// RVA: 0x210F2DC Offset: 0x210F2DC VA: 0x210F2DC Slot: 16
	public override int get_ArgumentCount() { }

	// RVA: 0x210F2E4 Offset: 0x210F2E4 VA: 0x210F2E4 Slot: 13
	internal override ReadOnlyCollection<Expression> GetOrMakeArguments() { }

	// RVA: 0x210F2F0 Offset: 0x210F2F0 VA: 0x210F2F0 Slot: 14
	internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }
}

// Namespace: System.Linq.Expressions
