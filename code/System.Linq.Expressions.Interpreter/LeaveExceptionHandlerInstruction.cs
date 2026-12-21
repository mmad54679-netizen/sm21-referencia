// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 249680-249715

internal sealed class LeaveExceptionHandlerInstruction : IndexedBranchInstruction // TypeDefIndex: 3332
{
	// Fields
	private static readonly LeaveExceptionHandlerInstruction[] s_cache; // 0x0
	private readonly bool _hasValue; // 0x14

	// Properties
	public override string InstructionName { get; }
	public override int ConsumedStack { get; }
	public override int ProducedStack { get; }

	// Methods

	// RVA: 0x1F60D78 Offset: 0x1F60D78 VA: 0x1F60D78
	private void .ctor(int labelIndex, bool hasValue) { }

	// RVA: 0x1F60DA8 Offset: 0x1F60DA8 VA: 0x1F60DA8 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x1F60DF0 Offset: 0x1F60DF0 VA: 0x1F60DF0 Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x1F60DF8 Offset: 0x1F60DF8 VA: 0x1F60DF8 Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x1F60E00 Offset: 0x1F60E00 VA: 0x1F60E00
	internal static LeaveExceptionHandlerInstruction Create(int labelIndex, bool hasValue) { }

	// RVA: 0x1F60F70 Offset: 0x1F60F70 VA: 0x1F60F70 Slot: 8
	public override int Run(InterpretedFrame frame) { }

	// RVA: 0x1F60FA4 Offset: 0x1F60FA4 VA: 0x1F60FA4
	private static void .cctor() { }
}

// Namespace: System.Linq.Expressions.Interpreter
