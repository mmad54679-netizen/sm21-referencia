// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 253365-253393

internal sealed class AssignLocalInstruction : LocalAccessInstruction, IBoxableInstruction // TypeDefIndex: 3500
{
	// Properties
	public override int ConsumedStack { get; }
	public override int ProducedStack { get; }
	public override string InstructionName { get; }

	// Methods

	// RVA: 0x1D894DC Offset: 0x1D894DC VA: 0x1D894DC
	internal void .ctor(int index) { }

	// RVA: 0x1D894E4 Offset: 0x1D894E4 VA: 0x1D894E4 Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x1D894EC Offset: 0x1D894EC VA: 0x1D894EC Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x1D894F4 Offset: 0x1D894F4 VA: 0x1D894F4 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x1D8953C Offset: 0x1D8953C VA: 0x1D8953C Slot: 8
	public override int Run(InterpretedFrame frame) { }

	// RVA: 0x1D895C8 Offset: 0x1D895C8 VA: 0x1D895C8 Slot: 10
	public Instruction BoxIfIndexMatches(int index) { }
}

// Namespace: System.Linq.Expressions.Interpreter
