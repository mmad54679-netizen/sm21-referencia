// namespace: System
// kind: class
// source: dump.cs lines 44373-44408

public sealed class AttributeUsageAttribute : Attribute // TypeDefIndex: 176
{
	// Fields
	internal AttributeTargets m_attributeTarget; // 0x10
	internal bool m_allowMultiple; // 0x14
	internal bool m_inherited; // 0x15
	internal static AttributeUsageAttribute Default; // 0x0

	// Properties
	public bool AllowMultiple { get; set; }
	public bool Inherited { get; set; }

	// Methods

	// RVA: 0x1FFABC4 Offset: 0x1FFABC4 VA: 0x1FFABC4
	public void .ctor(AttributeTargets validOn) { }

	// RVA: 0x1FFAC00 Offset: 0x1FFAC00 VA: 0x1FFAC00
	public bool get_AllowMultiple() { }

	// RVA: 0x1FFAC08 Offset: 0x1FFAC08 VA: 0x1FFAC08
	public void set_AllowMultiple(bool value) { }

	// RVA: 0x1FFAC14 Offset: 0x1FFAC14 VA: 0x1FFAC14
	public bool get_Inherited() { }

	// RVA: 0x1FFAC1C Offset: 0x1FFAC1C VA: 0x1FFAC1C
	public void set_Inherited(bool value) { }

	// RVA: 0x1FFAC28 Offset: 0x1FFAC28 VA: 0x1FFAC28
	private static void .cctor() { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8D914 Offset: 0xD8D914 VA: 0xD8D914
[Serializable]
