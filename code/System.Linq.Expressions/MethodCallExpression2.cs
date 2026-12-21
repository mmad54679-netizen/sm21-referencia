// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 247042-247069

internal sealed class MethodCallExpression2 : MethodCallExpression, IArgumentProvider // TypeDefIndex: 3251
{
	// Fields
	private object _arg0; // 0x18
	private readonly Expression _arg1; // 0x20

	// Properties
	public override int ArgumentCount { get; }

	// Methods

	// RVA: 0x210EC3C Offset: 0x210EC3C VA: 0x210EC3C
	public void .ctor(MethodInfo method, Expression arg0, Expression arg1) { }

	// RVA: 0x210EC70 Offset: 0x210EC70 VA: 0x210EC70 Slot: 15
	public override Expression GetArgument(int index) { }

	// RVA: 0x210ED20 Offset: 0x210ED20 VA: 0x210ED20 Slot: 16
	public override int get_ArgumentCount() { }

	// RVA: 0x210ED28 Offset: 0x210ED28 VA: 0x210ED28 Slot: 13
	internal override ReadOnlyCollection<Expression> GetOrMakeArguments() { }

	// RVA: 0x210ED34 Offset: 0x210ED34 VA: 0x210ED34 Slot: 14
	internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }
}

// Namespace: System.Linq.Expressions
