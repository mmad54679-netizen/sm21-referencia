// namespace: System.Linq.Expressions
// kind: interface
// source: dump.cs lines 245807-245822

internal interface IParameterProvider // TypeDefIndex: 3213
{
	// Properties
	public abstract int ParameterCount { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract ParameterExpression GetParameter(int index);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract int get_ParameterCount();
}

// Namespace: System.Linq.Expressions
[DebuggerTypeProxyAttribute] // RVA: 0xDA588C Offset: 0xDA588C VA: 0xDA588C
