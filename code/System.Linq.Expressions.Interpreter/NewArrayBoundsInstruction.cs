// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 248890-248919

internal sealed class NewArrayBoundsInstruction : Instruction // TypeDefIndex: 3306
{
	// Fields
	private readonly Type _elementType; // 0x10
	private readonly int _rank; // 0x18

	// Properties
	public override int ConsumedStack { get; }
	public override int ProducedStack { get; }
	public override string InstructionName { get; }

	// Methods

	// RVA: 0x2101534 Offset: 0x2101534 VA: 0x2101534
	internal void .ctor(Type elementType, int rank) { }

	// RVA: 0x2101570 Offset: 0x2101570 VA: 0x2101570 Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x2101578 Offset: 0x2101578 VA: 0x2101578 Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x2101580 Offset: 0x2101580 VA: 0x2101580 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x21015C8 Offset: 0x21015C8 VA: 0x21015C8 Slot: 8
	public override int Run(InterpretedFrame frame) { }
}

// Namespace: System.Linq.Expressions.Interpreter
