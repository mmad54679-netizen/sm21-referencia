// namespace: (global)
// kind: class
// source: dump.cs lines 432149-432172

public class HitReaction.HitPointBone.BoneLink // TypeDefIndex: 8050
{
	// Fields
	[TooltipAttribute] // RVA: 0xE33B98 Offset: 0xE33B98 VA: 0xE33B98
	public Transform bone; // 0x10
	[TooltipAttribute] // RVA: 0xE33BD0 Offset: 0xE33BD0 VA: 0xE33BD0
	[RangeAttribute] // RVA: 0xE33BD0 Offset: 0xE33BD0 VA: 0xE33BD0
	public float weight; // 0x18
	private Quaternion lastValue; // 0x1C
	private Quaternion current; // 0x2C

	// Methods

	// RVA: 0x2357C18 Offset: 0x2357C18 VA: 0x2357C18
	public void Apply(IKSolverFullBodyBiped solver, Quaternion offset, float crossFader) { }

	// RVA: 0x23579B0 Offset: 0x23579B0 VA: 0x23579B0
	public void CrossFadeStart() { }

	// RVA: 0x2357D88 Offset: 0x2357D88 VA: 0x2357D88
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
