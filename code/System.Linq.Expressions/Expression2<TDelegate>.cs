// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 246416-246460

internal sealed class Expression2<TDelegate> : Expression<TDelegate> // TypeDefIndex: 3230
{
	// Fields
	private object _par0; // 0x0
	private readonly ParameterExpression _par1; // 0x0

	// Properties
	internal override int ParameterCount { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(Expression body, ParameterExpression par0, ParameterExpression par1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EA5D0 Offset: 0x22EA5D0 VA: 0x22EA5D0
	|-Expression2<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 17
	internal override int get_ParameterCount() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EA61C Offset: 0x22EA61C VA: 0x22EA61C
	|-Expression2<object>.get_ParameterCount
	*/

	// RVA: -1 Offset: -1 Slot: 16
	internal override ParameterExpression GetParameter(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EA624 Offset: 0x22EA624 VA: 0x22EA624
	|-Expression2<object>.GetParameter
	*/

	// RVA: -1 Offset: -1 Slot: 18
	internal override Expression<TDelegate> Rewrite(Expression body, ParameterExpression[] parameters) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EA6BC Offset: 0x22EA6BC VA: 0x22EA6BC
	|-Expression2<object>.Rewrite
	*/
}

// Namespace: System.Linq.Expressions
