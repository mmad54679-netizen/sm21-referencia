// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 244791-244820

internal class DynamicExpression4 : DynamicExpression, IArgumentProvider // TypeDefIndex: 3201
{
	// Fields
	private object _arg0; // 0x20
	private readonly Expression _arg1; // 0x28
	private readonly Expression _arg2; // 0x30
	private readonly Expression _arg3; // 0x38

	// Properties
	private int System.Linq.Expressions.IArgumentProvider.ArgumentCount { get; }

	// Methods

	// RVA: 0x22C3D44 Offset: 0x22C3D44 VA: 0x22C3D44
	internal void .ctor(Type delegateType, CallSiteBinder binder, Expression arg0, Expression arg1, Expression arg2, Expression arg3) { }

	// RVA: 0x22C42E0 Offset: 0x22C42E0 VA: 0x22C42E0 Slot: 10
	private Expression System.Linq.Expressions.IArgumentProvider.GetArgument(int index) { }

	// RVA: 0x22C43B4 Offset: 0x22C43B4 VA: 0x22C43B4 Slot: 11
	private int System.Linq.Expressions.IArgumentProvider.get_ArgumentCount() { }

	// RVA: 0x22C43BC Offset: 0x22C43BC VA: 0x22C43BC Slot: 13
	internal override ReadOnlyCollection<Expression> GetOrMakeArguments() { }

	// RVA: 0x22C43C4 Offset: 0x22C43C4 VA: 0x22C43C4 Slot: 14
	internal override DynamicExpression Rewrite(Expression[] args) { }
}

// Namespace: System.Linq.Expressions
