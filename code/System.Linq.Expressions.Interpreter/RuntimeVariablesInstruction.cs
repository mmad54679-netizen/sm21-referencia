// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 253702-253730

internal sealed class RuntimeVariablesInstruction : Instruction // TypeDefIndex: 3515
{
	// Fields
	private readonly int _count; // 0x10

	// Properties
	public override int ProducedStack { get; }
	public override int ConsumedStack { get; }
	public override string InstructionName { get; }

	// Methods

	// RVA: 0x21093F4 Offset: 0x21093F4 VA: 0x21093F4
	public void .ctor(int count) { }

	// RVA: 0x2109420 Offset: 0x2109420 VA: 0x2109420 Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x2109428 Offset: 0x2109428 VA: 0x2109428 Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x2109430 Offset: 0x2109430 VA: 0x2109430 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x2109478 Offset: 0x2109478 VA: 0x2109478 Slot: 8
	public override int Run(InterpretedFrame frame) { }
}

// Namespace: System.Linq.Expressions.Interpreter
