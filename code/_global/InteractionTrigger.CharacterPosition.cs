// namespace: (global)
// kind: class
// source: dump.cs lines 430968-431008

public class InteractionTrigger.CharacterPosition // TypeDefIndex: 8018
{
	// Fields
	[TooltipAttribute] // RVA: 0xE326C4 Offset: 0xE326C4 VA: 0xE326C4
	public bool use; // 0x10
	[TooltipAttribute] // RVA: 0xE326FC Offset: 0xE326FC VA: 0xE326FC
	public Vector2 offset; // 0x14
	[TooltipAttribute] // RVA: 0xE32734 Offset: 0xE32734 VA: 0xE32734
	[RangeAttribute] // RVA: 0xE32734 Offset: 0xE32734 VA: 0xE32734
	public float angleOffset; // 0x1C
	[TooltipAttribute] // RVA: 0xE32790 Offset: 0xE32790 VA: 0xE32790
	[RangeAttribute] // RVA: 0xE32790 Offset: 0xE32790 VA: 0xE32790
	public float maxAngle; // 0x20
	[TooltipAttribute] // RVA: 0xE327E8 Offset: 0xE327E8 VA: 0xE327E8
	public float radius; // 0x24
	[TooltipAttribute] // RVA: 0xE32820 Offset: 0xE32820 VA: 0xE32820
	public bool orbit; // 0x28
	[TooltipAttribute] // RVA: 0xE32858 Offset: 0xE32858 VA: 0xE32858
	public bool fixYAxis; // 0x29

	// Properties
	public Vector3 offset3D { get; }
	public Vector3 direction3D { get; }

	// Methods

	// RVA: 0x1F30CF4 Offset: 0x1F30CF4 VA: 0x1F30CF4
	public Vector3 get_offset3D() { }

	// RVA: 0x1F30D30 Offset: 0x1F30D30 VA: 0x1F30D30
	public Vector3 get_direction3D() { }

	// RVA: 0x1F30E28 Offset: 0x1F30E28 VA: 0x1F30E28
	public bool IsInRange(Transform character, Transform trigger, out float error) { }

	// RVA: 0x1F314A4 Offset: 0x1F314A4 VA: 0x1F314A4
	public void .ctor() { }
}

// Namespace: 
[Serializable]
