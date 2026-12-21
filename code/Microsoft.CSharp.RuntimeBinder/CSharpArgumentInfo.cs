// namespace: Microsoft.CSharp.RuntimeBinder
// kind: class
// source: dump.cs lines 366729-366788

public sealed class CSharpArgumentInfo // TypeDefIndex: 6484
{
	// Fields
	internal static readonly CSharpArgumentInfo None; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xE11044 Offset: 0xE11044 VA: 0xE11044
	private readonly CSharpArgumentInfoFlags <Flags>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE11054 Offset: 0xE11054 VA: 0xE11054
	private readonly string <Name>k__BackingField; // 0x18

	// Properties
	private CSharpArgumentInfoFlags Flags { get; }
	internal string Name { get; }
	internal bool UseCompileTimeType { get; }
	internal bool LiteralConstant { get; }
	internal bool NamedArgument { get; }
	internal bool IsByRefOrOut { get; }
	internal bool IsOut { get; }
	internal bool IsStaticType { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE11744 Offset: 0xE11744 VA: 0xE11744
	// RVA: 0x1B838D4 Offset: 0x1B838D4 VA: 0x1B838D4
	private CSharpArgumentInfoFlags get_Flags() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11754 Offset: 0xE11754 VA: 0xE11754
	// RVA: 0x1B838DC Offset: 0x1B838DC VA: 0x1B838DC
	internal string get_Name() { }

	// RVA: 0x1B838E4 Offset: 0x1B838E4 VA: 0x1B838E4
	private void .ctor(CSharpArgumentInfoFlags flags, string name) { }

	// RVA: 0x1B83920 Offset: 0x1B83920 VA: 0x1B83920
	public static CSharpArgumentInfo Create(CSharpArgumentInfoFlags flags, string name) { }

	// RVA: 0x1B83568 Offset: 0x1B83568 VA: 0x1B83568
	internal bool get_UseCompileTimeType() { }

	// RVA: 0x1B82C00 Offset: 0x1B82C00 VA: 0x1B82C00
	internal bool get_LiteralConstant() { }

	// RVA: 0x1B838C8 Offset: 0x1B838C8 VA: 0x1B838C8
	internal bool get_NamedArgument() { }

	// RVA: 0x1B83994 Offset: 0x1B83994 VA: 0x1B83994
	internal bool get_IsByRefOrOut() { }

	// RVA: 0x1B839A4 Offset: 0x1B839A4 VA: 0x1B839A4
	internal bool get_IsOut() { }

	// RVA: 0x1B839B0 Offset: 0x1B839B0 VA: 0x1B839B0
	internal bool get_IsStaticType() { }

	// RVA: 0x1B839BC Offset: 0x1B839BC VA: 0x1B839BC
	private static void .cctor() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder
[EditorBrowsableAttribute] // RVA: 0xE10D34 Offset: 0xE10D34 VA: 0xE10D34
[FlagsAttribute] // RVA: 0xE10D34 Offset: 0xE10D34 VA: 0xE10D34
