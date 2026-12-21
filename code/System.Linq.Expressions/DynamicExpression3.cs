// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 244742-244770

internal class DynamicExpression3 : DynamicExpression, IArgumentProvider // TypeDefIndex: 3199
{
	// Fields
	private object _arg0; // 0x20
	private readonly Expression _arg1; // 0x28
	private readonly Expression _arg2; // 0x30

	// Properties
	private int System.Linq.Expressions.IArgumentProvider.ArgumentCount { get; }

	// Methods

	// RVA: 0x22C3BDC Offset: 0x22C3BDC VA: 0x22C3BDC
	internal void .ctor(Type delegateType, CallSiteBinder binder, Expression arg0, Expression arg1, Expression arg2) { }

	// RVA: 0x22C41C0 Offset: 0x22C41C0 VA: 0x22C41C0 Slot: 10
	private Expression System.Linq.Expressions.IArgumentProvider.GetArgument(int index) { }

	// RVA: 0x22C4280 Offset: 0x22C4280 VA: 0x22C4280 Slot: 11
	private int System.Linq.Expressions.IArgumentProvider.get_ArgumentCount() { }

	// RVA: 0x22C4288 Offset: 0x22C4288 VA: 0x22C4288 Slot: 13
	internal override ReadOnlyCollection<Expression> GetOrMakeArguments() { }

	// RVA: 0x22C4290 Offset: 0x22C4290 VA: 0x22C4290 Slot: 14
	internal override DynamicExpression Rewrite(Expression[] args) { }
}

// Namespace: System.Linq.Expressions
