// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 251848-251900

internal sealed class Interpreter // TypeDefIndex: 3436
{
	// Fields
	internal static readonly object NoValue; // 0x0
	private readonly InstructionArray _instructions; // 0x10
	internal readonly object[] _objects; // 0x38
	internal readonly RuntimeLabel[] _labels; // 0x40
	internal readonly DebugInfo[] _debugInfos; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xDA6B0C Offset: 0xDA6B0C VA: 0xDA6B0C
	private readonly string <Name>k__BackingField; // 0x50
	[CompilerGeneratedAttribute] // RVA: 0xDA6B1C Offset: 0xDA6B1C VA: 0xDA6B1C
	private readonly int <LocalCount>k__BackingField; // 0x58
	[CompilerGeneratedAttribute] // RVA: 0xDA6B2C Offset: 0xDA6B2C VA: 0xDA6B2C
	private readonly Dictionary<ParameterExpression, LocalVariable> <ClosureVariables>k__BackingField; // 0x60

	// Properties
	internal string Name { get; }
	internal int LocalCount { get; }
	internal int ClosureSize { get; }
	internal InstructionArray Instructions { get; }
	internal Dictionary<ParameterExpression, LocalVariable> ClosureVariables { get; }

	// Methods

	// RVA: 0x1F5FE34 Offset: 0x1F5FE34 VA: 0x1F5FE34
	internal void .ctor(string name, LocalVariables locals, InstructionArray instructions, DebugInfo[] debugInfos) { }

	[CompilerGeneratedAttribute] // RVA: 0xDA96FC Offset: 0xDA96FC VA: 0xDA96FC
	// RVA: 0x1F5FEB4 Offset: 0x1F5FEB4 VA: 0x1F5FEB4
	internal string get_Name() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA970C Offset: 0xDA970C VA: 0xDA970C
	// RVA: 0x1F5FEBC Offset: 0x1F5FEBC VA: 0x1F5FEBC
	internal int get_LocalCount() { }

	// RVA: 0x1F5FEC4 Offset: 0x1F5FEC4 VA: 0x1F5FEC4
	internal int get_ClosureSize() { }

	// RVA: 0x1F5FF24 Offset: 0x1F5FF24 VA: 0x1F5FF24
	internal InstructionArray get_Instructions() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA971C Offset: 0xDA971C VA: 0xDA971C
	// RVA: 0x1F5FF38 Offset: 0x1F5FF38 VA: 0x1F5FF38
	internal Dictionary<ParameterExpression, LocalVariable> get_ClosureVariables() { }

	// RVA: 0x1F5FF40 Offset: 0x1F5FF40 VA: 0x1F5FF40
	public void Run(InterpretedFrame frame) { }

	// RVA: 0x1F5FFC0 Offset: 0x1F5FFC0 VA: 0x1F5FFC0
	private static void .cctor() { }
}

// Namespace: System.Linq.Expressions.Interpreter
