// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 247184-247210

internal sealed class InstanceMethodCallExpression1 : InstanceMethodCallExpression, IArgumentProvider // TypeDefIndex: 3256
{
	// Fields
	private object _arg0; // 0x20

	// Properties
	public override int ArgumentCount { get; }

	// Methods

	// RVA: 0x1D859F8 Offset: 0x1D859F8 VA: 0x1D859F8
	public void .ctor(MethodInfo method, Expression instance, Expression arg0) { }

	// RVA: 0x1D85A30 Offset: 0x1D85A30 VA: 0x1D85A30 Slot: 15
	public override Expression GetArgument(int index) { }

	// RVA: 0x1D85ACC Offset: 0x1D85ACC VA: 0x1D85ACC Slot: 16
	public override int get_ArgumentCount() { }

	// RVA: 0x1D85AD4 Offset: 0x1D85AD4 VA: 0x1D85AD4 Slot: 13
	internal override ReadOnlyCollection<Expression> GetOrMakeArguments() { }

	// RVA: 0x1D85AE0 Offset: 0x1D85AE0 VA: 0x1D85AE0 Slot: 14
	internal override MethodCallExpression Rewrite(Expression instance, IReadOnlyList<Expression> args) { }
}

// Namespace: System.Linq.Expressions
