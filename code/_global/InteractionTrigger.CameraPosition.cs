// namespace: (global)
// kind: class
// source: dump.cs lines 431009-431037

public class InteractionTrigger.CameraPosition // TypeDefIndex: 8019
{
	// Fields
	[TooltipAttribute] // RVA: 0xE32890 Offset: 0xE32890 VA: 0xE32890
	public Collider lookAtTarget; // 0x10
	[TooltipAttribute] // RVA: 0xE328C8 Offset: 0xE328C8 VA: 0xE328C8
	public Vector3 direction; // 0x18
	[TooltipAttribute] // RVA: 0xE32900 Offset: 0xE32900 VA: 0xE32900
	public float maxDistance; // 0x24
	[TooltipAttribute] // RVA: 0xE32938 Offset: 0xE32938 VA: 0xE32938
	[RangeAttribute] // RVA: 0xE32938 Offset: 0xE32938 VA: 0xE32938
	public float maxAngle; // 0x28
	[TooltipAttribute] // RVA: 0xE32990 Offset: 0xE32990 VA: 0xE32990
	public bool fixYAxis; // 0x2C

	// Methods

	// RVA: 0x1F307E0 Offset: 0x1F307E0 VA: 0x1F307E0
	public Quaternion GetRotation() { }

	// RVA: 0x1F30988 Offset: 0x1F30988 VA: 0x1F30988
	public bool IsInRange(Transform raycastFrom, RaycastHit hit, Transform trigger, out float error) { }

	// RVA: 0x1F30C68 Offset: 0x1F30C68 VA: 0x1F30C68
	public void .ctor() { }
}

// Namespace: 
[Serializable]
