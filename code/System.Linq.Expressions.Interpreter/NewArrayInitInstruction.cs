// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 248831-248860

internal sealed class NewArrayInitInstruction : Instruction // TypeDefIndex: 3304
{
	// Fields
	private readonly Type _elementType; // 0x10
	private readonly int _elementCount; // 0x18

	// Properties
	public override int ConsumedStack { get; }
	public override int ProducedStack { get; }
	public override string InstructionName { get; }

	// Methods

	// RVA: 0x21016E0 Offset: 0x21016E0 VA: 0x21016E0
	internal void .ctor(Type elementType, int elementCount) { }

	// RVA: 0x210171C Offset: 0x210171C VA: 0x210171C Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x2101724 Offset: 0x2101724 VA: 0x2101724 Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x210172C Offset: 0x210172C VA: 0x210172C Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x2101774 Offset: 0x2101774 VA: 0x2101774 Slot: 8
	public override int Run(InterpretedFrame frame) { }
}

// Namespace: System.Linq.Expressions.Interpreter
