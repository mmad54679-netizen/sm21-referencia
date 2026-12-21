// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 247015-247041

internal sealed class MethodCallExpression1 : MethodCallExpression, IArgumentProvider // TypeDefIndex: 3250
{
	// Fields
	private object _arg0; // 0x18

	// Properties
	public override int ArgumentCount { get; }

	// Methods

	// RVA: 0x210EA58 Offset: 0x210EA58 VA: 0x210EA58
	public void .ctor(MethodInfo method, Expression arg0) { }

	// RVA: 0x210EA80 Offset: 0x210EA80 VA: 0x210EA80 Slot: 15
	public override Expression GetArgument(int index) { }

	// RVA: 0x210EB1C Offset: 0x210EB1C VA: 0x210EB1C Slot: 16
	public override int get_ArgumentCount() { }

	// RVA: 0x210EB24 Offset: 0x210EB24 VA: 0x210EB24 Slot: 13
	internal override ReadOnlyCollection<Expression> GetOrMakeArguments() { }

	// RVA: 0x210EB30 Offset: 0x210EB30 VA: 0x210EB30 Slot: 14
	internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }
}

// Namespace: System.Linq.Expressions
