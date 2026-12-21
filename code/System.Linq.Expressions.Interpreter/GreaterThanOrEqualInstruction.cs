// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 250923-250973

internal abstract class GreaterThanOrEqualInstruction : Instruction // TypeDefIndex: 3408
{
	// Fields
	private readonly object _nullValue; // 0x10
	private static Instruction s_SByte; // 0x0
	private static Instruction s_Int16; // 0x8
	private static Instruction s_Char; // 0x10
	private static Instruction s_Int32; // 0x18
	private static Instruction s_Int64; // 0x20
	private static Instruction s_Byte; // 0x28
	private static Instruction s_UInt16; // 0x30
	private static Instruction s_UInt32; // 0x38
	private static Instruction s_UInt64; // 0x40
	private static Instruction s_Single; // 0x48
	private static Instruction s_Double; // 0x50
	private static Instruction s_liftedToNullSByte; // 0x58
	private static Instruction s_liftedToNullInt16; // 0x60
	private static Instruction s_liftedToNullChar; // 0x68
	private static Instruction s_liftedToNullInt32; // 0x70
	private static Instruction s_liftedToNullInt64; // 0x78
	private static Instruction s_liftedToNullByte; // 0x80
	private static Instruction s_liftedToNullUInt16; // 0x88
	private static Instruction s_liftedToNullUInt32; // 0x90
	private static Instruction s_liftedToNullUInt64; // 0x98
	private static Instruction s_liftedToNullSingle; // 0xA0
	private static Instruction s_liftedToNullDouble; // 0xA8

	// Properties
	public override int ConsumedStack { get; }
	public override int ProducedStack { get; }
	public override string InstructionName { get; }

	// Methods

	// RVA: 0x1D947F4 Offset: 0x1D947F4 VA: 0x1D947F4 Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x1D947FC Offset: 0x1D947FC VA: 0x1D947FC Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x1D94804 Offset: 0x1D94804 VA: 0x1D94804 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x1D9484C Offset: 0x1D9484C VA: 0x1D9484C
	private void .ctor(object nullValue) { }

	// RVA: 0x1D94878 Offset: 0x1D94878 VA: 0x1D94878
	public static Instruction Create(Type type, bool liftedToNull = False) { }
}

// Namespace: 
