// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 213985-214018

public sealed class DesignOnlyAttribute : Attribute // TypeDefIndex: 2656
{
	// Fields
	private bool isDesignOnly; // 0x10
	public static readonly DesignOnlyAttribute Yes; // 0x0
	public static readonly DesignOnlyAttribute No; // 0x8
	public static readonly DesignOnlyAttribute Default; // 0x10

	// Properties
	public bool IsDesignOnly { get; }

	// Methods

	// RVA: 0x226DE24 Offset: 0x226DE24 VA: 0x226DE24
	public void .ctor(bool isDesignOnly) { }

	// RVA: 0x226DE54 Offset: 0x226DE54 VA: 0x226DE54
	public bool get_IsDesignOnly() { }

	// RVA: 0x226DE5C Offset: 0x226DE5C VA: 0x226DE5C Slot: 6
	public override bool IsDefaultAttribute() { }

	// RVA: 0x226DEEC Offset: 0x226DEEC VA: 0x226DEEC Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x226DF94 Offset: 0x226DF94 VA: 0x226DF94 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x226DFA0 Offset: 0x226DFA0 VA: 0x226DFA0
	private static void .cctor() { }
}

// Namespace: System.ComponentModel
[AttributeUsageAttribute] // RVA: 0xDA31AC Offset: 0xDA31AC VA: 0xDA31AC
