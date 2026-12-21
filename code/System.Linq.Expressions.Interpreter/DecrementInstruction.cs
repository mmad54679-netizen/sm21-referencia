// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 249843-249878

internal abstract class DecrementInstruction : Instruction // TypeDefIndex: 3336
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

	// RVA: 0x1D8C9E8 Offset: 0x1D8C9E8 VA: 0x1D8C9E8 Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x1D8C9F0 Offset: 0x1D8C9F0 VA: 0x1D8C9F0 Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x1D8C9F8 Offset: 0x1D8C9F8 VA: 0x1D8C9F8 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x1D8CA40 Offset: 0x1D8CA40 VA: 0x1D8CA40
	private void .ctor() { }

	// RVA: 0x1D8CA48 Offset: 0x1D8CA48 VA: 0x1D8CA48
	public static Instruction Create(Type type) { }
}

// Namespace: 
