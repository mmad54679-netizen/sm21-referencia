// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 214080-214122

public sealed class DesignerCategoryAttribute : Attribute // TypeDefIndex: 2659
{
	// Fields
	private string category; // 0x10
	private string typeId; // 0x18
	public static readonly DesignerCategoryAttribute Component; // 0x0
	public static readonly DesignerCategoryAttribute Default; // 0x8
	public static readonly DesignerCategoryAttribute Form; // 0x10
	public static readonly DesignerCategoryAttribute Generic; // 0x18

	// Properties
	public string Category { get; }
	public override object TypeId { get; }

	// Methods

	// RVA: 0x226E538 Offset: 0x226E538 VA: 0x226E538
	public void .ctor() { }

	// RVA: 0x226E59C Offset: 0x226E59C VA: 0x226E59C
	public void .ctor(string category) { }

	// RVA: 0x226E5C8 Offset: 0x226E5C8 VA: 0x226E5C8
	public string get_Category() { }

	// RVA: 0x226E5D0 Offset: 0x226E5D0 VA: 0x226E5D0 Slot: 4
	public override object get_TypeId() { }

	// RVA: 0x226E628 Offset: 0x226E628 VA: 0x226E628 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x226E6CC Offset: 0x226E6CC VA: 0x226E6CC Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x226E6EC Offset: 0x226E6EC VA: 0x226E6EC Slot: 6
	public override bool IsDefaultAttribute() { }

	// RVA: 0x226E774 Offset: 0x226E774 VA: 0x226E774
	private static void .cctor() { }
}

// Namespace: System.ComponentModel
[ComVisibleAttribute] // RVA: 0xDA3230 Offset: 0xDA3230 VA: 0xDA3230
