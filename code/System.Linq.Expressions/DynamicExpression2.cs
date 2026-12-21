// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 244694-244721

internal class DynamicExpression2 : DynamicExpression, IArgumentProvider // TypeDefIndex: 3197
{
	// Fields
	private object _arg0; // 0x20
	private readonly Expression _arg1; // 0x28

	// Properties
	private int System.Linq.Expressions.IArgumentProvider.ArgumentCount { get; }

	// Methods

	// RVA: 0x22C3A8C Offset: 0x22C3A8C VA: 0x22C3A8C
	internal void .ctor(Type delegateType, CallSiteBinder binder, Expression arg0, Expression arg1) { }

	// RVA: 0x22C40BC Offset: 0x22C40BC VA: 0x22C40BC Slot: 10
	private Expression System.Linq.Expressions.IArgumentProvider.GetArgument(int index) { }

	// RVA: 0x22C416C Offset: 0x22C416C VA: 0x22C416C Slot: 11
	private int System.Linq.Expressions.IArgumentProvider.get_ArgumentCount() { }

	// RVA: 0x22C4174 Offset: 0x22C4174 VA: 0x22C4174 Slot: 13
	internal override ReadOnlyCollection<Expression> GetOrMakeArguments() { }

	// RVA: 0x22C417C Offset: 0x22C417C VA: 0x22C417C Slot: 14
	internal override DynamicExpression Rewrite(Expression[] args) { }
}

// Namespace: System.Linq.Expressions
