// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 216386-216419

public sealed class RefreshPropertiesAttribute : Attribute // TypeDefIndex: 2738
{
	// Fields
	public static readonly RefreshPropertiesAttribute All; // 0x0
	public static readonly RefreshPropertiesAttribute Repaint; // 0x8
	public static readonly RefreshPropertiesAttribute Default; // 0x10
	private RefreshProperties refresh; // 0x10

	// Properties
	public RefreshProperties RefreshProperties { get; }

	// Methods

	// RVA: 0x2391E4C Offset: 0x2391E4C VA: 0x2391E4C
	public void .ctor(RefreshProperties refresh) { }

	// RVA: 0x2391E78 Offset: 0x2391E78 VA: 0x2391E78
	public RefreshProperties get_RefreshProperties() { }

	// RVA: 0x2391E80 Offset: 0x2391E80 VA: 0x2391E80 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x2391F00 Offset: 0x2391F00 VA: 0x2391F00 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x2391F08 Offset: 0x2391F08 VA: 0x2391F08 Slot: 6
	public override bool IsDefaultAttribute() { }

	// RVA: 0x2391F80 Offset: 0x2391F80 VA: 0x2391F80
	private static void .cctor() { }
}

// Namespace: System.ComponentModel
[AttributeUsageAttribute] // RVA: 0xDA3728 Offset: 0xDA3728 VA: 0xDA3728
