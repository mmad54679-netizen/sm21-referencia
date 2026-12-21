// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 214134-214168

public sealed class DesignerSerializationVisibilityAttribute : Attribute // TypeDefIndex: 2661
{
	// Fields
	public static readonly DesignerSerializationVisibilityAttribute Content; // 0x0
	public static readonly DesignerSerializationVisibilityAttribute Hidden; // 0x8
	public static readonly DesignerSerializationVisibilityAttribute Visible; // 0x10
	public static readonly DesignerSerializationVisibilityAttribute Default; // 0x18
	private DesignerSerializationVisibility visibility; // 0x10

	// Properties
	public DesignerSerializationVisibility Visibility { get; }

	// Methods

	// RVA: 0x226E864 Offset: 0x226E864 VA: 0x226E864
	public void .ctor(DesignerSerializationVisibility visibility) { }

	// RVA: 0x226E890 Offset: 0x226E890 VA: 0x226E890
	public DesignerSerializationVisibility get_Visibility() { }

	// RVA: 0x226E898 Offset: 0x226E898 VA: 0x226E898 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x226E934 Offset: 0x226E934 VA: 0x226E934 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x226E93C Offset: 0x226E93C VA: 0x226E93C Slot: 6
	public override bool IsDefaultAttribute() { }

	// RVA: 0x226E9B4 Offset: 0x226E9B4 VA: 0x226E9B4
	private static void .cctor() { }
}

// Namespace: System.ComponentModel
[AttributeUsageAttribute] // RVA: 0xDA3258 Offset: 0xDA3258 VA: 0xDA3258
