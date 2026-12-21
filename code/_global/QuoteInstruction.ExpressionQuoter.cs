// namespace: (global)
// kind: class
// source: dump.cs lines 256222-256255

private sealed class QuoteInstruction.ExpressionQuoter : ExpressionVisitor // TypeDefIndex: 3657
{
	// Fields
	private readonly Dictionary<ParameterExpression, LocalVariable> _variables; // 0x10
	private readonly InterpretedFrame _frame; // 0x18
	private readonly Stack<HashSet<ParameterExpression>> _shadowedVars; // 0x20

	// Methods

	// RVA: 0x2108114 Offset: 0x2108114 VA: 0x2108114
	internal void .ctor(Dictionary<ParameterExpression, LocalVariable> hoistedVariables, InterpretedFrame frame) { }

	// RVA: -1 Offset: -1 Slot: 15
	protected internal override Expression VisitLambda<T>(Expression<T> node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB8DAC Offset: 0x1FB8DAC VA: 0x1FB8DAC
	|-QuoteInstruction.ExpressionQuoter.VisitLambda<object>
	*/

	// RVA: 0x210819C Offset: 0x210819C VA: 0x210819C Slot: 6
	protected internal override Expression VisitBlock(BlockExpression node) { }

	// RVA: 0x2108308 Offset: 0x2108308 VA: 0x2108308 Slot: 23
	protected override CatchBlock VisitCatchBlock(CatchBlock node) { }

	// RVA: 0x2108478 Offset: 0x2108478 VA: 0x2108478 Slot: 22
	protected internal override Expression VisitParameter(ParameterExpression node) { }

	// RVA: 0x210854C Offset: 0x210854C VA: 0x210854C
	private IStrongBox GetBox(ParameterExpression variable) { }
}

// Namespace: System.Linq.Expressions.Interpreter
