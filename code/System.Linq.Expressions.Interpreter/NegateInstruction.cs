// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 254219-254251

internal abstract class NegateInstruction : Instruction // TypeDefIndex: 3545
{
	// Fields
	private static Instruction s_Int16; // 0x0
	private static Instruction s_Int32; // 0x8
	private static Instruction s_Int64; // 0x10
	private static Instruction s_Single; // 0x18
	private static Instruction s_Double; // 0x20

	// Properties
	public override int ConsumedStack { get; }
	public override int ProducedStack { get; }
	public override string InstructionName { get; }

	// Methods

	// RVA: 0x2101114 Offset: 0x2101114 VA: 0x2101114 Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x210111C Offset: 0x210111C VA: 0x210111C Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x2101124 Offset: 0x2101124 VA: 0x2101124 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x210116C Offset: 0x210116C VA: 0x210116C
	private void .ctor() { }

	// RVA: 0x2100B90 Offset: 0x2100B90 VA: 0x2100B90
	public static Instruction Create(Type type) { }
}

// Namespace: 
