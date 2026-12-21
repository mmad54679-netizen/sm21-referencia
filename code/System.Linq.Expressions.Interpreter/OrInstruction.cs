// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 255068-255104

internal abstract class OrInstruction : Instruction // TypeDefIndex: 3597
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

	// RVA: 0x2106D38 Offset: 0x2106D38 VA: 0x2106D38 Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x2106D40 Offset: 0x2106D40 VA: 0x2106D40 Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x2106D48 Offset: 0x2106D48 VA: 0x2106D48 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x2106D90 Offset: 0x2106D90 VA: 0x2106D90
	private void .ctor() { }

	// RVA: 0x2106D98 Offset: 0x2106D98 VA: 0x2106D98
	public static Instruction Create(Type type) { }
}

// Namespace: 
