// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 248448-248483

internal abstract class AddInstruction : Instruction // TypeDefIndex: 3278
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

	// RVA: 0x1D86430 Offset: 0x1D86430 VA: 0x1D86430 Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x1D86438 Offset: 0x1D86438 VA: 0x1D86438 Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x1D86440 Offset: 0x1D86440 VA: 0x1D86440 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x1D86488 Offset: 0x1D86488 VA: 0x1D86488
	private void .ctor() { }

	// RVA: 0x1D86498 Offset: 0x1D86498 VA: 0x1D86498
	public static Instruction Create(Type type) { }
}

// Namespace: 
