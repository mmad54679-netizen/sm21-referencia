// namespace: (global)
// kind: class
// source: dump.cs lines 432356-432379

public class HitReactionVRIK.RotationOffset.RotationOffsetLink // TypeDefIndex: 8056
{
	// Fields
	[TooltipAttribute] // RVA: 0xE33C94 Offset: 0xE33C94 VA: 0xE33C94
	public IKSolverVR.RotationOffset rotationOffset; // 0x10
	[TooltipAttribute] // RVA: 0xE33CCC Offset: 0xE33CCC VA: 0xE33CCC
	[RangeAttribute] // RVA: 0xE33CCC Offset: 0xE33CCC VA: 0xE33CCC
	public float weight; // 0x14
	private Quaternion lastValue; // 0x18
	private Quaternion current; // 0x28

	// Methods

	// RVA: 0x2359384 Offset: 0x2359384 VA: 0x2359384
	public void Apply(VRIK ik, Quaternion offset, float crossFader) { }

	// RVA: 0x235906C Offset: 0x235906C VA: 0x235906C
	public void CrossFadeStart() { }

	// RVA: 0x23594C0 Offset: 0x23594C0 VA: 0x23594C0
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
