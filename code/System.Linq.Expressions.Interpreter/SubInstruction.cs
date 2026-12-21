// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 255472-255507

internal abstract class SubInstruction : Instruction // TypeDefIndex: 3621
{
	// Fields
	private static Instruction s_Int16; // 0x0
	private static Instruction s_Int32; // 0x8
	private static Instruction s_Int64; // 0x10
	private static Instruction s_UInt16; // 0x18
	private static Instruction s_UInt32; // 0x20
	private static Instruction s_UInt64; // 0x28
	private static Instruction s_Single; // 0x30
	private static Instruction s_Double; // 0x38

	// Properties
	public override int ConsumedStack { get; }
	public override int ProducedStack { get; }
	public override string InstructionName { get; }

	// Methods

	// RVA: 0x210A0DC Offset: 0x210A0DC VA: 0x210A0DC Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x210A0E4 Offset: 0x210A0E4 VA: 0x210A0E4 Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x210A0EC Offset: 0x210A0EC VA: 0x210A0EC Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x210A134 Offset: 0x210A134 VA: 0x210A134
	private void .ctor() { }

	// RVA: 0x210A13C Offset: 0x210A13C VA: 0x210A13C
	public static Instruction Create(Type type) { }
}

// Namespace: 
