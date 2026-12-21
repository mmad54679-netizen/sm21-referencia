// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 246507-246550

internal class ExpressionN<TDelegate> : Expression<TDelegate> // TypeDefIndex: 3232
{
	// Fields
	private IReadOnlyList<ParameterExpression> _parameters; // 0x0

	// Properties
	internal override int ParameterCount { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(Expression body, IReadOnlyList<ParameterExpression> parameters) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EAEE8 Offset: 0x22EAEE8 VA: 0x22EAEE8
	|-ExpressionN<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 17
	internal override int get_ParameterCount() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EAF28 Offset: 0x22EAF28 VA: 0x22EAF28
	|-ExpressionN<object>.get_ParameterCount
	*/

	// RVA: -1 Offset: -1 Slot: 16
	internal override ParameterExpression GetParameter(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EAFD8 Offset: 0x22EAFD8 VA: 0x22EAFD8
	|-ExpressionN<object>.GetParameter
	*/

	// RVA: -1 Offset: -1 Slot: 18
	internal override Expression<TDelegate> Rewrite(Expression body, ParameterExpression[] parameters) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EB098 Offset: 0x22EB098 VA: 0x22EB098
	|-ExpressionN<object>.Rewrite
	*/
}

// Namespace: System.Linq.Expressions
