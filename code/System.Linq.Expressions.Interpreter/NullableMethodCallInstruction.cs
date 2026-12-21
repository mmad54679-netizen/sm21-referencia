// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 255835-255871

internal abstract class NullableMethodCallInstruction : Instruction // TypeDefIndex: 3641
{
	// Fields
	private static NullableMethodCallInstruction s_hasValue; // 0x0
	private static NullableMethodCallInstruction s_value; // 0x8
	private static NullableMethodCallInstruction s_equals; // 0x10
	private static NullableMethodCallInstruction s_getHashCode; // 0x18
	private static NullableMethodCallInstruction s_getValueOrDefault1; // 0x20
	private static NullableMethodCallInstruction s_toString; // 0x28

	// Properties
	public override int ConsumedStack { get; }
	public override int ProducedStack { get; }
	public override string InstructionName { get; }

	// Methods

	// RVA: 0x2104908 Offset: 0x2104908 VA: 0x2104908 Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x2104910 Offset: 0x2104910 VA: 0x2104910 Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x2104918 Offset: 0x2104918 VA: 0x2104918 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x2104960 Offset: 0x2104960 VA: 0x2104960
	private void .ctor() { }

	// RVA: 0x2104968 Offset: 0x2104968 VA: 0x2104968
	public static Instruction Create(string method, int argCount, MethodInfo mi) { }

	// RVA: 0x2104CAC Offset: 0x2104CAC VA: 0x2104CAC
	public static Instruction CreateGetValue() { }
}

// Namespace: 
