// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 249357-249394

internal sealed class GotoInstruction : IndexedBranchInstruction // TypeDefIndex: 3322
{
	// Fields
	private static readonly GotoInstruction[] s_cache; // 0x0
	private readonly bool _hasResult; // 0x14
	private readonly bool _hasValue; // 0x15
	private readonly bool _labelTargetGetsValue; // 0x16

	// Properties
	public override string InstructionName { get; }
	public override int ConsumedStack { get; }
	public override int ProducedStack { get; }

	// Methods

	// RVA: 0x1D92DCC Offset: 0x1D92DCC VA: 0x1D92DCC Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x1D92E14 Offset: 0x1D92E14 VA: 0x1D92E14 Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x1D92E1C Offset: 0x1D92E1C VA: 0x1D92E1C Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x1D92E24 Offset: 0x1D92E24 VA: 0x1D92E24
	private void .ctor(int targetIndex, bool hasResult, bool hasValue, bool labelTargetGetsValue) { }

	// RVA: 0x1D92E84 Offset: 0x1D92E84 VA: 0x1D92E84
	internal static GotoInstruction Create(int labelIndex, bool hasResult, bool hasValue, bool labelTargetGetsValue) { }

	// RVA: 0x1D93040 Offset: 0x1D93040 VA: 0x1D93040 Slot: 8
	public override int Run(InterpretedFrame frame) { }

	// RVA: 0x1D93128 Offset: 0x1D93128 VA: 0x1D93128
	private static void .cctor() { }
}

// Namespace: System.Linq.Expressions.Interpreter
