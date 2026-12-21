// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 248861-248889

internal sealed class NewArrayInstruction : Instruction // TypeDefIndex: 3305
{
	// Fields
	private readonly Type _elementType; // 0x10

	// Properties
	public override int ConsumedStack { get; }
	public override int ProducedStack { get; }
	public override string InstructionName { get; }

	// Methods

	// RVA: 0x2101808 Offset: 0x2101808 VA: 0x2101808
	internal void .ctor(Type elementType) { }

	// RVA: 0x2101834 Offset: 0x2101834 VA: 0x2101834 Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x210183C Offset: 0x210183C VA: 0x210183C Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x2101844 Offset: 0x2101844 VA: 0x2101844 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x210188C Offset: 0x210188C VA: 0x210188C Slot: 8
	public override int Run(InterpretedFrame frame) { }
}

// Namespace: System.Linq.Expressions.Interpreter
