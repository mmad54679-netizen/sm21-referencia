// namespace: (global)
// kind: class
// source: dump.cs lines 252984-253021

private sealed class LightCompiler.QuoteVisitor : ExpressionVisitor // TypeDefIndex: 3483
{
	// Fields
	private readonly Dictionary<ParameterExpression, int> _definedParameters; // 0x10
	public readonly HashSet<ParameterExpression> _hoistedParameters; // 0x18

	// Methods

	// RVA: 0x1F70F7C Offset: 0x1F70F7C VA: 0x1F70F7C Slot: 22
	protected internal override Expression VisitParameter(ParameterExpression node) { }

	// RVA: 0x1F7100C Offset: 0x1F7100C VA: 0x1F7100C Slot: 6
	protected internal override Expression VisitBlock(BlockExpression node) { }

	// RVA: 0x1F71640 Offset: 0x1F71640 VA: 0x1F71640 Slot: 23
	protected override CatchBlock VisitCatchBlock(CatchBlock node) { }

	// RVA: -1 Offset: -1 Slot: 15
	protected internal override Expression VisitLambda<T>(Expression<T> node) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB8BEC Offset: 0x1FB8BEC VA: 0x1FB8BEC
	|-LightCompiler.QuoteVisitor.VisitLambda<object>
	*/

	// RVA: 0x1F71078 Offset: 0x1F71078 VA: 0x1F71078
	private void PushParameters(IEnumerable<ParameterExpression> parameters) { }

	// RVA: 0x1F71360 Offset: 0x1F71360 VA: 0x1F71360
	private void PopParameters(IEnumerable<ParameterExpression> parameters) { }

	// RVA: 0x1F70060 Offset: 0x1F70060 VA: 0x1F70060
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA608C Offset: 0xDA608C VA: 0xDA608C
[Serializable]
