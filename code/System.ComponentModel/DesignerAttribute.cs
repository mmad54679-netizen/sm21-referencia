// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 214053-214079

public sealed class DesignerAttribute : Attribute // TypeDefIndex: 2658
{
	// Fields
	private readonly string designerTypeName; // 0x10
	private readonly string designerBaseTypeName; // 0x18
	private string typeId; // 0x20

	// Properties
	public override object TypeId { get; }

	// Methods

	// RVA: 0x226E2E0 Offset: 0x226E2E0 VA: 0x226E2E0
	public void .ctor(string designerTypeName, Type designerBaseType) { }

	// RVA: 0x226E39C Offset: 0x226E39C VA: 0x226E39C Slot: 4
	public override object get_TypeId() { }

	// RVA: 0x226E42C Offset: 0x226E42C VA: 0x226E42C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x226E4E4 Offset: 0x226E4E4 VA: 0x226E4E4 Slot: 2
	public override int GetHashCode() { }
}

// Namespace: System.ComponentModel
[AttributeUsageAttribute] // RVA: 0xDA31F8 Offset: 0xDA31F8 VA: 0xDA31F8
