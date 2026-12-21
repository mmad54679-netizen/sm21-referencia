// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 254953-254989

internal abstract class NumericConvertInstruction : Instruction // TypeDefIndex: 3593
{
	// Fields
	internal readonly TypeCode _from; // 0x10
	internal readonly TypeCode _to; // 0x14
	private readonly bool _isLiftedToNull; // 0x18

	// Properties
	public override string InstructionName { get; }
	public override int ConsumedStack { get; }
	public override int ProducedStack { get; }

	// Methods

	// RVA: 0x2105080 Offset: 0x2105080 VA: 0x2105080
	protected void .ctor(TypeCode from, TypeCode to, bool isLiftedToNull) { }

	// RVA: 0x21050C4 Offset: 0x21050C4 VA: 0x21050C4 Slot: 8
	public sealed override int Run(InterpretedFrame frame) { }

	// RVA: -1 Offset: -1 Slot: 10
	protected abstract object Convert(object obj);

	// RVA: 0x210519C Offset: 0x210519C VA: 0x210519C Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x21051E4 Offset: 0x21051E4 VA: 0x21051E4 Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x21051EC Offset: 0x21051EC VA: 0x21051EC Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x21051F4 Offset: 0x21051F4 VA: 0x21051F4 Slot: 3
	public override string ToString() { }
}

// Namespace: 
