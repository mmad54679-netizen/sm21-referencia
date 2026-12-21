// namespace: Microsoft.CSharp.RuntimeBinder.Syntax
// kind: class
// source: dump.cs lines 368090-368121

internal class NameManager // TypeDefIndex: 6521
{
	// Fields
	private static readonly Name[] s_predefinedNames; // 0x0
	private static readonly NameTable s_knownNames; // 0x8
	private readonly NameTable _names; // 0x10

	// Methods

	// RVA: 0x2BB792C Offset: 0x2BB792C VA: 0x2BB792C
	private static NameTable GetKnownNames() { }

	// RVA: 0x2BB7AB4 Offset: 0x2BB7AB4 VA: 0x2BB7AB4
	internal Name Add(string key) { }

	// RVA: 0x2BB7D28 Offset: 0x2BB7D28 VA: 0x2BB7D28
	internal Name Add(string key, int length) { }

	// RVA: 0x2BB7FC0 Offset: 0x2BB7FC0 VA: 0x2BB7FC0
	internal Name Lookup(string key) { }

	// RVA: 0x2BB8084 Offset: 0x2BB8084 VA: 0x2BB8084
	internal static Name GetPredefinedName(PredefinedName id) { }

	// RVA: 0x2BB8118 Offset: 0x2BB8118 VA: 0x2BB8118
	public void .ctor() { }

	// RVA: 0x2BB817C Offset: 0x2BB817C VA: 0x2BB817C
	private static void .cctor() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Syntax
