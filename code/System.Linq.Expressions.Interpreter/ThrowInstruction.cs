// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 249716-249759

internal sealed class ThrowInstruction : Instruction // TypeDefIndex: 3333
{
	// Fields
	internal static readonly ThrowInstruction Throw; // 0x0
	internal static readonly ThrowInstruction VoidThrow; // 0x8
	internal static readonly ThrowInstruction Rethrow; // 0x10
	internal static readonly ThrowInstruction VoidRethrow; // 0x18
	private static ConstructorInfo _runtimeWrappedExceptionCtor; // 0x20
	private readonly bool _hasResult; // 0x10
	private readonly bool _rethrow; // 0x11

	// Properties
	public override string InstructionName { get; }
	public override int ProducedStack { get; }
	public override int ConsumedStack { get; }

	// Methods

	// RVA: 0x210BECC Offset: 0x210BECC VA: 0x210BECC
	private void .ctor(bool hasResult, bool isRethrow) { }

	// RVA: 0x210BF10 Offset: 0x210BF10 VA: 0x210BF10 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x210BF58 Offset: 0x210BF58 VA: 0x210BF58 Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x210BF60 Offset: 0x210BF60 VA: 0x210BF60 Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x210BF68 Offset: 0x210BF68 VA: 0x210BF68 Slot: 8
	public override int Run(InterpretedFrame frame) { }

	// RVA: 0x210C02C Offset: 0x210C02C VA: 0x210C02C
	private static Exception WrapThrownObject(object thrown) { }

	// RVA: 0x210C0D4 Offset: 0x210C0D4 VA: 0x210C0D4
	private static RuntimeWrappedException RuntimeWrap(object thrown) { }

	// RVA: 0x210C2D0 Offset: 0x210C2D0 VA: 0x210C2D0
	private static void .cctor() { }
}

// Namespace: System.Linq.Expressions.Interpreter
