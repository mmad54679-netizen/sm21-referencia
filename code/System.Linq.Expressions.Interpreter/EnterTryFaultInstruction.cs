// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 249433-249460

internal sealed class EnterTryFaultInstruction : IndexedBranchInstruction // TypeDefIndex: 3324
{
	// Fields
	private TryFaultHandler _tryHandler; // 0x18

	// Properties
	public override string InstructionName { get; }
	public override int ProducedContinuations { get; }

	// Methods

	// RVA: 0x1D8F78C Offset: 0x1D8F78C VA: 0x1D8F78C
	internal void .ctor(int targetIndex) { }

	// RVA: 0x1D8F7B8 Offset: 0x1D8F7B8 VA: 0x1D8F7B8 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x1D8F800 Offset: 0x1D8F800 VA: 0x1D8F800 Slot: 7
	public override int get_ProducedContinuations() { }

	// RVA: 0x1D8F808 Offset: 0x1D8F808 VA: 0x1D8F808
	internal void SetTryHandler(TryFaultHandler tryHandler) { }

	// RVA: 0x1D8F810 Offset: 0x1D8F810 VA: 0x1D8F810 Slot: 8
	public override int Run(InterpretedFrame frame) { }
}

// Namespace: System.Linq.Expressions.Interpreter
