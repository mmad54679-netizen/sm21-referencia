// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 250488-250524

internal abstract class ExclusiveOrInstruction : Instruction // TypeDefIndex: 3381
{
	// Fields
	private static Instruction s_SByte; // 0x0
	private static Instruction s_Int16; // 0x8
	private static Instruction s_Int32; // 0x10
	private static Instruction s_Int64; // 0x18
	private static Instruction s_Byte; // 0x20
	private static Instruction s_UInt16; // 0x28
	private static Instruction s_UInt32; // 0x30
	private static Instruction s_UInt64; // 0x38
	private static Instruction s_Boolean; // 0x40

	// Properties
	public override int ConsumedStack { get; }
	public override int ProducedStack { get; }
	public override string InstructionName { get; }

	// Methods

	// RVA: 0x1D91C5C Offset: 0x1D91C5C VA: 0x1D91C5C Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x1D91C64 Offset: 0x1D91C64 VA: 0x1D91C64 Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x1D91C6C Offset: 0x1D91C6C VA: 0x1D91C6C Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x1D91CB4 Offset: 0x1D91CB4 VA: 0x1D91CB4
	private void .ctor() { }

	// RVA: 0x1D91CBC Offset: 0x1D91CBC VA: 0x1D91CBC
	public static Instruction Create(Type type) { }
}

// Namespace: 
