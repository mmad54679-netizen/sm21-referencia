// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 253981-254016

internal abstract class MulInstruction : Instruction // TypeDefIndex: 3529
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

	// RVA: 0x20FEA38 Offset: 0x20FEA38 VA: 0x20FEA38 Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x20FEA40 Offset: 0x20FEA40 VA: 0x20FEA40 Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x20FEA48 Offset: 0x20FEA48 VA: 0x20FEA48 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x20FEA90 Offset: 0x20FEA90 VA: 0x20FEA90
	private void .ctor() { }

	// RVA: 0x20FEA98 Offset: 0x20FEA98 VA: 0x20FEA98
	public static Instruction Create(Type type) { }
}

// Namespace: 
