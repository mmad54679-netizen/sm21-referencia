// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 244600-244626

internal class DynamicExpressionN : DynamicExpression, IArgumentProvider // TypeDefIndex: 3193
{
	// Fields
	private IReadOnlyList<Expression> _arguments; // 0x20

	// Properties
	private int System.Linq.Expressions.IArgumentProvider.ArgumentCount { get; }

	// Methods

	// RVA: 0x22C3834 Offset: 0x22C3834 VA: 0x22C3834
	internal void .ctor(Type delegateType, CallSiteBinder binder, IReadOnlyList<Expression> arguments) { }

	// RVA: 0x22C441C Offset: 0x22C441C VA: 0x22C441C Slot: 10
	private Expression System.Linq.Expressions.IArgumentProvider.GetArgument(int index) { }

	// RVA: 0x22C44DC Offset: 0x22C44DC VA: 0x22C44DC Slot: 11
	private int System.Linq.Expressions.IArgumentProvider.get_ArgumentCount() { }

	// RVA: 0x22C458C Offset: 0x22C458C VA: 0x22C458C Slot: 13
	internal override ReadOnlyCollection<Expression> GetOrMakeArguments() { }

	// RVA: 0x22C45DC Offset: 0x22C45DC VA: 0x22C45DC Slot: 14
	internal override DynamicExpression Rewrite(Expression[] args) { }
}

// Namespace: System.Linq.Expressions
