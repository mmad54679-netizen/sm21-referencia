// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 248686-248722

internal abstract class AndInstruction : Instruction // TypeDefIndex: 3294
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

	// RVA: 0x1D88208 Offset: 0x1D88208 VA: 0x1D88208 Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x1D88210 Offset: 0x1D88210 VA: 0x1D88210 Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x1D88218 Offset: 0x1D88218 VA: 0x1D88218 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x1D88260 Offset: 0x1D88260 VA: 0x1D88260
	private void .ctor() { }

	// RVA: 0x1D88268 Offset: 0x1D88268 VA: 0x1D88268
	public static Instruction Create(Type type) { }
}

// Namespace: 
