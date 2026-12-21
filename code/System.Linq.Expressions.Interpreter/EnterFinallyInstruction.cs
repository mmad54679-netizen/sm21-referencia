// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 249461-249495

internal sealed class EnterFinallyInstruction : IndexedBranchInstruction // TypeDefIndex: 3325
{
	// Fields
	private static readonly EnterFinallyInstruction[] s_cache; // 0x0

	// Properties
	public override string InstructionName { get; }
	public override int ProducedStack { get; }
	public override int ConsumedContinuations { get; }

	// Methods

	// RVA: 0x1D8EDC0 Offset: 0x1D8EDC0 VA: 0x1D8EDC0
	private void .ctor(int labelIndex) { }

	// RVA: 0x1D8EDEC Offset: 0x1D8EDEC VA: 0x1D8EDEC Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x1D8EE34 Offset: 0x1D8EE34 VA: 0x1D8EE34 Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x1D8EE3C Offset: 0x1D8EE3C VA: 0x1D8EE3C Slot: 6
	public override int get_ConsumedContinuations() { }

	// RVA: 0x1D8EE44 Offset: 0x1D8EE44 VA: 0x1D8EE44
	internal static EnterFinallyInstruction Create(int labelIndex) { }

	// RVA: 0x1D8EF84 Offset: 0x1D8EF84 VA: 0x1D8EF84 Slot: 8
	public override int Run(InterpretedFrame frame) { }

	// RVA: 0x1D8EFF4 Offset: 0x1D8EFF4 VA: 0x1D8EFF4
	private static void .cctor() { }
}

// Namespace: System.Linq.Expressions.Interpreter
