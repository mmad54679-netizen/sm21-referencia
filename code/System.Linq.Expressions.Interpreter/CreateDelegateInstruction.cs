// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 255710-255738

internal sealed class CreateDelegateInstruction : Instruction // TypeDefIndex: 3637
{
	// Fields
	private readonly LightDelegateCreator _creator; // 0x10

	// Properties
	public override int ConsumedStack { get; }
	public override int ProducedStack { get; }
	public override string InstructionName { get; }

	// Methods

	// RVA: 0x1D8C3F0 Offset: 0x1D8C3F0 VA: 0x1D8C3F0
	internal void .ctor(LightDelegateCreator delegateCreator) { }

	// RVA: 0x1D8C41C Offset: 0x1D8C41C VA: 0x1D8C41C Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x1D8C444 Offset: 0x1D8C444 VA: 0x1D8C444 Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x1D8C44C Offset: 0x1D8C44C VA: 0x1D8C44C Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x1D8C494 Offset: 0x1D8C494 VA: 0x1D8C494 Slot: 8
	public override int Run(InterpretedFrame frame) { }
}

// Namespace: System.Linq.Expressions.Interpreter
