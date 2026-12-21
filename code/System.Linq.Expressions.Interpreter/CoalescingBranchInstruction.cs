// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 249268-249300

internal sealed class CoalescingBranchInstruction : OffsetInstruction // TypeDefIndex: 3319
{
	// Fields
	private static Instruction[] s_cache; // 0x0

	// Properties
	public override Instruction[] Cache { get; }
	public override string InstructionName { get; }
	public override int ConsumedStack { get; }
	public override int ProducedStack { get; }

	// Methods

	// RVA: 0x1D8C224 Offset: 0x1D8C224 VA: 0x1D8C224 Slot: 10
	public override Instruction[] get_Cache() { }

	// RVA: 0x1D8C2A4 Offset: 0x1D8C2A4 VA: 0x1D8C2A4 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x1D8C2EC Offset: 0x1D8C2EC VA: 0x1D8C2EC Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x1D8C2F4 Offset: 0x1D8C2F4 VA: 0x1D8C2F4 Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x1D8C2FC Offset: 0x1D8C2FC VA: 0x1D8C2FC Slot: 8
	public override int Run(InterpretedFrame frame) { }

	// RVA: 0x1D8C33C Offset: 0x1D8C33C VA: 0x1D8C33C
	public void .ctor() { }
}

// Namespace: System.Linq.Expressions.Interpreter
