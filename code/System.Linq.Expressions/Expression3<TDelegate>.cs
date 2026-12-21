// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 246461-246506

internal sealed class Expression3<TDelegate> : Expression<TDelegate> // TypeDefIndex: 3231
{
	// Fields
	private object _par0; // 0x0
	private readonly ParameterExpression _par1; // 0x0
	private readonly ParameterExpression _par2; // 0x0

	// Properties
	internal override int ParameterCount { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(Expression body, ParameterExpression par0, ParameterExpression par1, ParameterExpression par2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EA7F8 Offset: 0x22EA7F8 VA: 0x22EA7F8
	|-Expression3<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 17
	internal override int get_ParameterCount() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EA84C Offset: 0x22EA84C VA: 0x22EA84C
	|-Expression3<object>.get_ParameterCount
	*/

	// RVA: -1 Offset: -1 Slot: 16
	internal override ParameterExpression GetParameter(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EA854 Offset: 0x22EA854 VA: 0x22EA854
	|-Expression3<object>.GetParameter
	*/

	// RVA: -1 Offset: -1 Slot: 18
	internal override Expression<TDelegate> Rewrite(Expression body, ParameterExpression[] parameters) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EA8FC Offset: 0x22EA8FC VA: 0x22EA8FC
	|-Expression3<object>.Rewrite
	*/
}

// Namespace: System.Linq.Expressions
