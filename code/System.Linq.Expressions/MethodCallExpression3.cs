// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 247070-247098

internal sealed class MethodCallExpression3 : MethodCallExpression, IArgumentProvider // TypeDefIndex: 3252
{
	// Fields
	private object _arg0; // 0x18
	private readonly Expression _arg1; // 0x20
	private readonly Expression _arg2; // 0x28

	// Properties
	public override int ArgumentCount { get; }

	// Methods

	// RVA: 0x210EEBC Offset: 0x210EEBC VA: 0x210EEBC
	public void .ctor(MethodInfo method, Expression arg0, Expression arg1, Expression arg2) { }

	// RVA: 0x210EEF8 Offset: 0x210EEF8 VA: 0x210EEF8 Slot: 15
	public override Expression GetArgument(int index) { }

	// RVA: 0x210EFB8 Offset: 0x210EFB8 VA: 0x210EFB8 Slot: 16
	public override int get_ArgumentCount() { }

	// RVA: 0x210EFC0 Offset: 0x210EFC0 VA: 0x210EFC0 Slot: 13
	internal override ReadOnlyCollection<Expression> GetOrMakeArguments() { }

	// RVA: 0x210EFCC Offset: 0x210EFCC VA: 0x210EFCC Slot: 14
	internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }
}

// Namespace: System.Linq.Expressions
