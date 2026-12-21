// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 249524-249554

internal sealed class EnterFaultInstruction : IndexedBranchInstruction // TypeDefIndex: 3327
{
	// Fields
	private static readonly EnterFaultInstruction[] s_cache; // 0x0

	// Properties
	public override string InstructionName { get; }
	public override int ProducedStack { get; }

	// Methods

	// RVA: 0x1D8EACC Offset: 0x1D8EACC VA: 0x1D8EACC
	private void .ctor(int labelIndex) { }

	// RVA: 0x1D8EB24 Offset: 0x1D8EB24 VA: 0x1D8EB24 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x1D8EB6C Offset: 0x1D8EB6C VA: 0x1D8EB6C Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x1D8EB74 Offset: 0x1D8EB74 VA: 0x1D8EB74
	internal static EnterFaultInstruction Create(int labelIndex) { }

	// RVA: 0x1D8ECB4 Offset: 0x1D8ECB4 VA: 0x1D8ECB4 Slot: 8
	public override int Run(InterpretedFrame frame) { }

	// RVA: 0x1D8ED5C Offset: 0x1D8ED5C VA: 0x1D8ED5C
	private static void .cctor() { }
}

// Namespace: System.Linq.Expressions.Interpreter
