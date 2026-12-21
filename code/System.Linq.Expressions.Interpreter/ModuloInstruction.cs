// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 253849-253884

internal abstract class ModuloInstruction : Instruction // TypeDefIndex: 3520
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

	// RVA: 0x1F743FC Offset: 0x1F743FC VA: 0x1F743FC Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x1F74404 Offset: 0x1F74404 VA: 0x1F74404 Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x1F7440C Offset: 0x1F7440C VA: 0x1F7440C Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x1F74454 Offset: 0x1F74454 VA: 0x1F74454
	private void .ctor() { }

	// RVA: 0x1F7445C Offset: 0x1F7445C VA: 0x1F7445C
	public static Instruction Create(Type type) { }
}

// Namespace: 
