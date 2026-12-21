// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 253394-253418

internal sealed class StoreLocalInstruction : LocalAccessInstruction, IBoxableInstruction // TypeDefIndex: 3501
{
	// Properties
	public override int ConsumedStack { get; }
	public override string InstructionName { get; }

	// Methods

	// RVA: 0x2109D6C Offset: 0x2109D6C VA: 0x2109D6C
	internal void .ctor(int index) { }

	// RVA: 0x2109D74 Offset: 0x2109D74 VA: 0x2109D74 Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x2109D7C Offset: 0x2109D7C VA: 0x2109D7C Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x2109DC4 Offset: 0x2109DC4 VA: 0x2109DC4 Slot: 8
	public override int Run(InterpretedFrame frame) { }

	// RVA: 0x2109E50 Offset: 0x2109E50 VA: 0x2109E50 Slot: 10
	public Instruction BoxIfIndexMatches(int index) { }
}

// Namespace: System.Linq.Expressions.Interpreter
