// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 253793-253832

internal sealed class LocalVariables // TypeDefIndex: 3518
{
	// Fields
	private readonly HybridReferenceDictionary<ParameterExpression, LocalVariables.VariableScope> _variables; // 0x10
	private Dictionary<ParameterExpression, LocalVariable> _closureVariables; // 0x18
	private int _localCount; // 0x20
	private int _maxLocalCount; // 0x24

	// Properties
	public int LocalCount { get; }
	internal Dictionary<ParameterExpression, LocalVariable> ClosureVariables { get; }

	// Methods

	// RVA: 0x1F64C54 Offset: 0x1F64C54 VA: 0x1F64C54
	public LocalDefinition DefineLocal(ParameterExpression variable, int start) { }

	// RVA: 0x1F662A0 Offset: 0x1F662A0 VA: 0x1F662A0
	public void UndefineLocal(LocalDefinition definition, int end) { }

	// RVA: 0x1F65550 Offset: 0x1F65550 VA: 0x1F65550
	internal void Box(ParameterExpression variable, InstructionList instructions) { }

	// RVA: 0x1F73DD4 Offset: 0x1F73DD4 VA: 0x1F73DD4
	public int get_LocalCount() { }

	// RVA: 0x1F6546C Offset: 0x1F6546C VA: 0x1F6546C
	public bool TryGetLocalOrClosure(ParameterExpression var, out LocalVariable local) { }

	// RVA: 0x1F73DDC Offset: 0x1F73DDC VA: 0x1F73DDC
	internal Dictionary<ParameterExpression, LocalVariable> get_ClosureVariables() { }

	// RVA: 0x1F656C4 Offset: 0x1F656C4 VA: 0x1F656C4
	internal LocalVariable AddClosureVariable(ParameterExpression variable) { }

	// RVA: 0x1F649C8 Offset: 0x1F649C8 VA: 0x1F649C8
	public void .ctor() { }
}

// Namespace: 
