// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 249210-249238

internal sealed class BranchFalseInstruction : OffsetInstruction // TypeDefIndex: 3317
{
	// Fields
	private static Instruction[] s_cache; // 0x0

	// Properties
	public override Instruction[] Cache { get; }
	public override string InstructionName { get; }
	public override int ConsumedStack { get; }

	// Methods

	// RVA: 0x1D899B4 Offset: 0x1D899B4 VA: 0x1D899B4 Slot: 10
	public override Instruction[] get_Cache() { }

	// RVA: 0x1D89A34 Offset: 0x1D89A34 VA: 0x1D89A34 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x1D89A7C Offset: 0x1D89A7C VA: 0x1D89A7C Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x1D89A84 Offset: 0x1D89A84 VA: 0x1D89A84 Slot: 8
	public override int Run(InterpretedFrame frame) { }

	// RVA: 0x1D89B24 Offset: 0x1D89B24 VA: 0x1D89B24
	public void .ctor() { }
}

// Namespace: System.Linq.Expressions.Interpreter
