// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 244013-244036

internal class ScopeExpression : BlockExpression // TypeDefIndex: 3175
{
	// Fields
	private IReadOnlyList<ParameterExpression> _variables; // 0x10

	// Properties
	protected IReadOnlyList<ParameterExpression> VariablesList { get; }

	// Methods

	// RVA: 0x2110994 Offset: 0x2110994 VA: 0x2110994
	internal void .ctor(IReadOnlyList<ParameterExpression> variables) { }

	// RVA: 0x2110BD0 Offset: 0x2110BD0 VA: 0x2110BD0 Slot: 13
	internal override ReadOnlyCollection<ParameterExpression> GetOrMakeVariables() { }

	// RVA: 0x2110C20 Offset: 0x2110C20 VA: 0x2110C20
	protected IReadOnlyList<ParameterExpression> get_VariablesList() { }

	// RVA: 0x2110B38 Offset: 0x2110B38 VA: 0x2110B38
	internal IReadOnlyList<ParameterExpression> ReuseOrValidateVariables(ReadOnlyCollection<ParameterExpression> variables) { }
}

// Namespace: System.Linq.Expressions
