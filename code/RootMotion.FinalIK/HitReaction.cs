// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 431957-431984

public class HitReaction : OffsetModifier // TypeDefIndex: 8045
{
	// Fields
	[TooltipAttribute] // RVA: 0xE30010 Offset: 0xE30010 VA: 0xE30010
	public HitReaction.HitPointEffector[] effectorHitPoints; // 0x30
	[TooltipAttribute] // RVA: 0xE30048 Offset: 0xE30048 VA: 0xE30048
	public HitReaction.HitPointBone[] boneHitPoints; // 0x38

	// Properties
	public bool inProgress { get; }

	// Methods

	// RVA: 0x23571E0 Offset: 0x23571E0 VA: 0x23571E0
	public bool get_inProgress() { }

	// RVA: 0x23572B0 Offset: 0x23572B0 VA: 0x23572B0 Slot: 4
	protected override void OnModifyOffset() { }

	// RVA: 0x23574D0 Offset: 0x23574D0 VA: 0x23574D0
	public void Hit(Collider collider, Vector3 force, Vector3 point) { }

	// RVA: 0x235783C Offset: 0x235783C VA: 0x235783C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
