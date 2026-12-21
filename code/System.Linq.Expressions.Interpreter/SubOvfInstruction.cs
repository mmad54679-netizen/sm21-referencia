// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 255604-255637

internal abstract class SubOvfInstruction : Instruction // TypeDefIndex: 3630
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

	// RVA: 0x210AF50 Offset: 0x210AF50 VA: 0x210AF50 Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x210AF58 Offset: 0x210AF58 VA: 0x210AF58 Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x210AF60 Offset: 0x210AF60 VA: 0x210AF60 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x210AFA8 Offset: 0x210AFA8 VA: 0x210AFA8
	private void .ctor() { }

	// RVA: 0x210AFB0 Offset: 0x210AFB0 VA: 0x210AFB0
	public static Instruction Create(Type type) { }
}

// Namespace: 
