// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 251106-251141

internal abstract class IncrementInstruction : Instruction // TypeDefIndex: 3420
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

	// RVA: 0x1D95E5C Offset: 0x1D95E5C VA: 0x1D95E5C Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x1D95E64 Offset: 0x1D95E64 VA: 0x1D95E64 Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x1D95E6C Offset: 0x1D95E6C VA: 0x1D95E6C Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x1D95EB4 Offset: 0x1D95EB4 VA: 0x1D95EB4
	private void .ctor() { }

	// RVA: 0x1D95EBC Offset: 0x1D95EBC VA: 0x1D95EBC
	public static Instruction Create(Type type) { }
}

// Namespace: 
