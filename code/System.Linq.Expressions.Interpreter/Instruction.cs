// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 251238-251278

internal abstract class Instruction // TypeDefIndex: 3429
{
	// Properties
	public virtual int ConsumedStack { get; }
	public virtual int ProducedStack { get; }
	public virtual int ConsumedContinuations { get; }
	public virtual int ProducedContinuations { get; }
	public abstract string InstructionName { get; }

	// Methods

	// RVA: 0x1D978E4 Offset: 0x1D978E4 VA: 0x1D978E4 Slot: 4
	public virtual int get_ConsumedStack() { }

	// RVA: 0x1D978EC Offset: 0x1D978EC VA: 0x1D978EC Slot: 5
	public virtual int get_ProducedStack() { }

	// RVA: 0x1D978F4 Offset: 0x1D978F4 VA: 0x1D978F4 Slot: 6
	public virtual int get_ConsumedContinuations() { }

	// RVA: 0x1D978FC Offset: 0x1D978FC VA: 0x1D978FC Slot: 7
	public virtual int get_ProducedContinuations() { }

	// RVA: -1 Offset: -1 Slot: 8
	public abstract int Run(InterpretedFrame frame);

	// RVA: -1 Offset: -1 Slot: 9
	public abstract string get_InstructionName();

	// RVA: 0x1D97904 Offset: 0x1D97904 VA: 0x1D97904 Slot: 3
	public override string ToString() { }

	// RVA: 0x1D8A8CC Offset: 0x1D8A8CC VA: 0x1D8A8CC
	protected static void NullCheck(object o) { }

	// RVA: 0x1D86490 Offset: 0x1D86490 VA: 0x1D86490
	protected void .ctor() { }
}

// Namespace: System.Linq.Expressions.Interpreter
[DebuggerTypeProxyAttribute] // RVA: 0xDA5FA4 Offset: 0xDA5FA4 VA: 0xDA5FA4
