// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 250003-250038

internal abstract class DivInstruction : Instruction // TypeDefIndex: 3346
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

	// RVA: 0x1D8D98C Offset: 0x1D8D98C VA: 0x1D8D98C Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x1D8D994 Offset: 0x1D8D994 VA: 0x1D8D994 Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x1D8D99C Offset: 0x1D8D99C VA: 0x1D8D99C Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x1D8D9E4 Offset: 0x1D8D9E4 VA: 0x1D8D9E4
	private void .ctor() { }

	// RVA: 0x1D8D9EC Offset: 0x1D8D9EC VA: 0x1D8D9EC
	public static Instruction Create(Type type) { }
}

// Namespace: 
