// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 215328-215360

public sealed class ReadOnlyAttribute : Attribute // TypeDefIndex: 2704
{
	// Fields
	private bool isReadOnly; // 0x10
	public static readonly ReadOnlyAttribute Yes; // 0x0
	public static readonly ReadOnlyAttribute No; // 0x8
	public static readonly ReadOnlyAttribute Default; // 0x10

	// Properties
	public bool IsReadOnly { get; }

	// Methods

	// RVA: 0x227887C Offset: 0x227887C VA: 0x227887C
	public void .ctor(bool isReadOnly) { }

	// RVA: 0x22788AC Offset: 0x22788AC VA: 0x22788AC
	public bool get_IsReadOnly() { }

	// RVA: 0x22788B4 Offset: 0x22788B4 VA: 0x22788B4 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x227895C Offset: 0x227895C VA: 0x227895C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x2278964 Offset: 0x2278964 VA: 0x2278964 Slot: 6
	public override bool IsDefaultAttribute() { }

	// RVA: 0x22789F4 Offset: 0x22789F4 VA: 0x22789F4
	private static void .cctor() { }
}

// Namespace: System.ComponentModel
