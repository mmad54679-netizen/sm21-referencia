// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 244647-244673

internal class DynamicExpression1 : DynamicExpression, IArgumentProvider // TypeDefIndex: 3195
{
	// Fields
	private object _arg0; // 0x20

	// Properties
	private int System.Linq.Expressions.IArgumentProvider.ArgumentCount { get; }

	// Methods

	// RVA: 0x22C395C Offset: 0x22C395C VA: 0x22C395C
	internal void .ctor(Type delegateType, CallSiteBinder binder, Expression arg0) { }

	// RVA: 0x22C3FD4 Offset: 0x22C3FD4 VA: 0x22C3FD4 Slot: 10
	private Expression System.Linq.Expressions.IArgumentProvider.GetArgument(int index) { }

	// RVA: 0x22C4070 Offset: 0x22C4070 VA: 0x22C4070 Slot: 11
	private int System.Linq.Expressions.IArgumentProvider.get_ArgumentCount() { }

	// RVA: 0x22C4078 Offset: 0x22C4078 VA: 0x22C4078 Slot: 13
	internal override ReadOnlyCollection<Expression> GetOrMakeArguments() { }

	// RVA: 0x22C4080 Offset: 0x22C4080 VA: 0x22C4080 Slot: 14
	internal override DynamicExpression Rewrite(Expression[] args) { }
}

// Namespace: System.Linq.Expressions
