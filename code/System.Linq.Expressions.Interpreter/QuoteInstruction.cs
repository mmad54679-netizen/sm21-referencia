// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 256196-256221

internal sealed class QuoteInstruction : Instruction // TypeDefIndex: 3656
{
	// Fields
	private readonly Expression _operand; // 0x10
	private readonly Dictionary<ParameterExpression, LocalVariable> _hoistedVariables; // 0x18

	// Properties
	public override int ProducedStack { get; }
	public override string InstructionName { get; }

	// Methods

	// RVA: 0x2107FE0 Offset: 0x2107FE0 VA: 0x2107FE0
	public void .ctor(Expression operand, Dictionary<ParameterExpression, LocalVariable> hoistedVariables) { }

	// RVA: 0x2108018 Offset: 0x2108018 VA: 0x2108018 Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x2108020 Offset: 0x2108020 VA: 0x2108020 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x2108068 Offset: 0x2108068 VA: 0x2108068 Slot: 8
	public override int Run(InterpretedFrame frame) { }
}

// Namespace: 
