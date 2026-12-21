// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 254776-254812

internal abstract class NotInstruction : Instruction // TypeDefIndex: 3582
{
	// Fields
	public static Instruction s_Boolean; // 0x0
	public static Instruction s_Int64; // 0x8
	public static Instruction s_Int32; // 0x10
	public static Instruction s_Int16; // 0x18
	public static Instruction s_UInt64; // 0x20
	public static Instruction s_UInt32; // 0x28
	public static Instruction s_UInt16; // 0x30
	public static Instruction s_Byte; // 0x38
	public static Instruction s_SByte; // 0x40

	// Properties
	public override int ConsumedStack { get; }
	public override int ProducedStack { get; }
	public override string InstructionName { get; }

	// Methods

	// RVA: 0x2103DA8 Offset: 0x2103DA8 VA: 0x2103DA8
	private void .ctor() { }

	// RVA: 0x2103DB0 Offset: 0x2103DB0 VA: 0x2103DB0 Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x2103DB8 Offset: 0x2103DB8 VA: 0x2103DB8 Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x2103DC0 Offset: 0x2103DC0 VA: 0x2103DC0 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x2103E08 Offset: 0x2103E08 VA: 0x2103E08
	public static Instruction Create(Type type) { }
}

// Namespace: 
