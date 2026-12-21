// namespace: (global)
// kind: class
// source: dump.cs lines 432123-432148

public class HitReaction.HitPointBone : HitReaction.HitPoint // TypeDefIndex: 8049
{
	// Fields
	[TooltipAttribute] // RVA: 0xE32DD4 Offset: 0xE32DD4 VA: 0xE32DD4
	public AnimationCurve aroundCenterOfMass; // 0x50
	[TooltipAttribute] // RVA: 0xE32E0C Offset: 0xE32E0C VA: 0xE32E0C
	public HitReaction.HitPointBone.BoneLink[] boneLinks; // 0x58
	private Rigidbody rigidbody; // 0x60

	// Methods

	// RVA: 0x23578A8 Offset: 0x23578A8 VA: 0x23578A8 Slot: 4
	protected override float GetLength() { }

	// RVA: 0x235794C Offset: 0x235794C VA: 0x235794C Slot: 5
	protected override void CrossFadeStart() { }

	// RVA: 0x23579BC Offset: 0x23579BC VA: 0x23579BC Slot: 6
	protected override void OnApply(IKSolverFullBodyBiped solver, float weight) { }

	// RVA: 0x2357D74 Offset: 0x2357D74 VA: 0x2357D74
	public void .ctor() { }
}

// Namespace: 
[Serializable]
