// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 249395-249432

internal sealed class EnterTryCatchFinallyInstruction : IndexedBranchInstruction // TypeDefIndex: 3323
{
	// Fields
	private readonly bool _hasFinally; // 0x14
	private TryCatchFinallyHandler _tryHandler; // 0x18

	// Properties
	public override int ProducedContinuations { get; }
	public override string InstructionName { get; }

	// Methods

	// RVA: 0x1D8F058 Offset: 0x1D8F058 VA: 0x1D8F058
	internal void SetTryHandler(TryCatchFinallyHandler tryHandler) { }

	// RVA: 0x1D8F060 Offset: 0x1D8F060 VA: 0x1D8F060 Slot: 7
	public override int get_ProducedContinuations() { }

	// RVA: 0x1D8F068 Offset: 0x1D8F068 VA: 0x1D8F068
	private void .ctor(int targetIndex, bool hasFinally) { }

	// RVA: 0x1D8F0A8 Offset: 0x1D8F0A8 VA: 0x1D8F0A8
	internal static EnterTryCatchFinallyInstruction CreateTryFinally(int labelIndex) { }

	// RVA: 0x1D8F114 Offset: 0x1D8F114 VA: 0x1D8F114
	internal static EnterTryCatchFinallyInstruction CreateTryCatch() { }

	// RVA: 0x1D8F17C Offset: 0x1D8F17C VA: 0x1D8F17C Slot: 8
	public override int Run(InterpretedFrame frame) { }

	// RVA: 0x1D8F688 Offset: 0x1D8F688 VA: 0x1D8F688 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x1D8F6E8 Offset: 0x1D8F6E8 VA: 0x1D8F6E8 Slot: 3
	public override string ToString() { }
}

// Namespace: System.Linq.Expressions.Interpreter
