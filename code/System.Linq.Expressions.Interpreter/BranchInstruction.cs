// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 249301-249338

internal class BranchInstruction : OffsetInstruction // TypeDefIndex: 3320
{
	// Fields
	private static Instruction[][][] s_caches; // 0x0
	internal readonly bool _hasResult; // 0x14
	internal readonly bool _hasValue; // 0x15

	// Properties
	public override Instruction[] Cache { get; }
	public override string InstructionName { get; }
	public override int ConsumedStack { get; }
	public override int ProducedStack { get; }

	// Methods

	// RVA: 0x1D89B2C Offset: 0x1D89B2C VA: 0x1D89B2C Slot: 10
	public override Instruction[] get_Cache() { }

	// RVA: 0x1D89D48 Offset: 0x1D89D48 VA: 0x1D89D48
	internal void .ctor() { }

	// RVA: 0x1D89D70 Offset: 0x1D89D70 VA: 0x1D89D70
	public void .ctor(bool hasResult, bool hasValue) { }

	// RVA: 0x1D89DB4 Offset: 0x1D89DB4 VA: 0x1D89DB4 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x1D89DFC Offset: 0x1D89DFC VA: 0x1D89DFC Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x1D89E04 Offset: 0x1D89E04 VA: 0x1D89E04 Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x1D89E0C Offset: 0x1D89E0C VA: 0x1D89E0C Slot: 8
	public override int Run(InterpretedFrame frame) { }
}

// Namespace: System.Linq.Expressions.Interpreter
