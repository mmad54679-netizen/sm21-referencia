// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 248580-248613

internal abstract class AddOvfInstruction : Instruction // TypeDefIndex: 3287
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

	// RVA: 0x1D872B0 Offset: 0x1D872B0 VA: 0x1D872B0 Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x1D872B8 Offset: 0x1D872B8 VA: 0x1D872B8 Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x1D872C0 Offset: 0x1D872C0 VA: 0x1D872C0 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x1D87308 Offset: 0x1D87308 VA: 0x1D87308
	private void .ctor() { }

	// RVA: 0x1D87310 Offset: 0x1D87310 VA: 0x1D87310
	public static Instruction Create(Type type) { }
}

// Namespace: 
