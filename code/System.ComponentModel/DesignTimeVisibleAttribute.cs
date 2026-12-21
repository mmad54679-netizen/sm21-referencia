// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 214019-214052

public sealed class DesignTimeVisibleAttribute : Attribute // TypeDefIndex: 2657
{
	// Fields
	private bool visible; // 0x10
	public static readonly DesignTimeVisibleAttribute Yes; // 0x0
	public static readonly DesignTimeVisibleAttribute No; // 0x8
	public static readonly DesignTimeVisibleAttribute Default; // 0x10

	// Properties
	public bool Visible { get; }

	// Methods

	// RVA: 0x226E03C Offset: 0x226E03C VA: 0x226E03C
	public void .ctor(bool visible) { }

	// RVA: 0x226E06C Offset: 0x226E06C VA: 0x226E06C
	public bool get_Visible() { }

	// RVA: 0x226E074 Offset: 0x226E074 VA: 0x226E074 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x226E11C Offset: 0x226E11C VA: 0x226E11C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x226E1B4 Offset: 0x226E1B4 VA: 0x226E1B4 Slot: 6
	public override bool IsDefaultAttribute() { }

	// RVA: 0x226E244 Offset: 0x226E244 VA: 0x226E244
	private static void .cctor() { }
}

// Namespace: System.ComponentModel
[AttributeUsageAttribute] // RVA: 0xDA31C0 Offset: 0xDA31C0 VA: 0xDA31C0
