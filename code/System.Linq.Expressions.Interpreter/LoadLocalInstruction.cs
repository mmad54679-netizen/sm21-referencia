// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 253274-253298

internal sealed class LoadLocalInstruction : LocalAccessInstruction, IBoxableInstruction // TypeDefIndex: 3496
{
	// Properties
	public override int ProducedStack { get; }
	public override string InstructionName { get; }

	// Methods

	// RVA: 0x1F73770 Offset: 0x1F73770 VA: 0x1F73770
	internal void .ctor(int index) { }

	// RVA: 0x1F7379C Offset: 0x1F7379C VA: 0x1F7379C Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x1F737A4 Offset: 0x1F737A4 VA: 0x1F737A4 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x1F737EC Offset: 0x1F737EC VA: 0x1F737EC Slot: 8
	public override int Run(InterpretedFrame frame) { }

	// RVA: 0x1F73888 Offset: 0x1F73888 VA: 0x1F73888 Slot: 10
	public Instruction BoxIfIndexMatches(int index) { }
}

// Namespace: System.Linq.Expressions.Interpreter
