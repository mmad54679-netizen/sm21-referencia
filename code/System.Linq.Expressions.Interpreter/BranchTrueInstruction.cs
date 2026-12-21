// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 249239-249267

internal sealed class BranchTrueInstruction : OffsetInstruction // TypeDefIndex: 3318
{
	// Fields
	private static Instruction[] s_cache; // 0x0

	// Properties
	public override Instruction[] Cache { get; }
	public override string InstructionName { get; }
	public override int ConsumedStack { get; }

	// Methods

	// RVA: 0x1D8A198 Offset: 0x1D8A198 VA: 0x1D8A198 Slot: 10
	public override Instruction[] get_Cache() { }

	// RVA: 0x1D8A218 Offset: 0x1D8A218 VA: 0x1D8A218 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x1D8A260 Offset: 0x1D8A260 VA: 0x1D8A260 Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x1D8A268 Offset: 0x1D8A268 VA: 0x1D8A268 Slot: 8
	public override int Run(InterpretedFrame frame) { }

	// RVA: 0x1D8A308 Offset: 0x1D8A308 VA: 0x1D8A308
	public void .ctor() { }
}

// Namespace: System.Linq.Expressions.Interpreter
