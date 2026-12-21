// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 252029-252064

internal abstract class LeftShiftInstruction : Instruction // TypeDefIndex: 3441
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

	// Properties
	public override int ConsumedStack { get; }
	public override int ProducedStack { get; }
	public override string InstructionName { get; }

	// Methods

	// RVA: 0x1F611F4 Offset: 0x1F611F4 VA: 0x1F611F4 Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x1F611FC Offset: 0x1F611FC VA: 0x1F611FC Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x1F61204 Offset: 0x1F61204 VA: 0x1F61204 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x1F6124C Offset: 0x1F6124C VA: 0x1F6124C
	private void .ctor() { }

	// RVA: 0x1F61254 Offset: 0x1F61254 VA: 0x1F61254
	public static Instruction Create(Type type) { }
}

// Namespace: 
