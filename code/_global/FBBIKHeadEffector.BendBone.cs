// namespace: (global)
// kind: class
// source: dump.cs lines 427201-427227

public class FBBIKHeadEffector.BendBone // TypeDefIndex: 7955
{
	// Fields
	[TooltipAttribute] // RVA: 0xE30EA4 Offset: 0xE30EA4 VA: 0xE30EA4
	public Transform transform; // 0x10
	[TooltipAttribute] // RVA: 0xE30EDC Offset: 0xE30EDC VA: 0xE30EDC
	[RangeAttribute] // RVA: 0xE30EDC Offset: 0xE30EDC VA: 0xE30EDC
	public float weight; // 0x18
	private Quaternion defaultLocalRotation; // 0x1C

	// Methods

	// RVA: 0x2347AC0 Offset: 0x2347AC0 VA: 0x2347AC0
	public void .ctor() { }

	// RVA: 0x2347B40 Offset: 0x2347B40 VA: 0x2347B40
	public void .ctor(Transform transform, float weight) { }

	// RVA: 0x2345250 Offset: 0x2345250 VA: 0x2345250
	public void StoreDefaultLocalState() { }

	// RVA: 0x2345654 Offset: 0x2345654 VA: 0x2345654
	public void FixTransforms() { }
}

// Namespace: RootMotion.FinalIK
[Serializable]
