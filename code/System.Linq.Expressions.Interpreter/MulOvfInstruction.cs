// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 254113-254146

internal abstract class MulOvfInstruction : Instruction // TypeDefIndex: 3538
{
	// Fields
	private static Instruction s_Int16; // 0x0
	private static Instruction s_Int32; // 0x8
	private static Instruction s_Int64; // 0x10
	private static Instruction s_UInt16; // 0x18
	private static Instruction s_UInt32; // 0x20
	private static Instruction s_UInt64; // 0x28

	// Properties
	public override int ConsumedStack { get; }
	public override int ProducedStack { get; }
	public override string InstructionName { get; }

	// Methods

	// RVA: 0x20FFA1C Offset: 0x20FFA1C VA: 0x20FFA1C Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x20FFA24 Offset: 0x20FFA24 VA: 0x20FFA24 Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x20FFA2C Offset: 0x20FFA2C VA: 0x20FFA2C Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x20FFA74 Offset: 0x20FFA74 VA: 0x20FFA74
	private void .ctor() { }

	// RVA: 0x20FFA7C Offset: 0x20FFA7C VA: 0x20FFA7C
	public static Instruction Create(Type type) { }
}

// Namespace: 
