// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 432173-432195

public class HitReactionVRIK : OffsetModifierVRIK // TypeDefIndex: 8051
{
	// Fields
	public AnimationCurve[] offsetCurves; // 0x30
	[TooltipAttribute] // RVA: 0xE30080 Offset: 0xE30080 VA: 0xE30080
	public HitReactionVRIK.PositionOffset[] positionOffsets; // 0x38
	[TooltipAttribute] // RVA: 0xE300B8 Offset: 0xE300B8 VA: 0xE300B8
	public HitReactionVRIK.RotationOffset[] rotationOffsets; // 0x40

	// Methods

	// RVA: 0x2358344 Offset: 0x2358344 VA: 0x2358344 Slot: 4
	protected override void OnModifyOffset() { }

	// RVA: 0x2358564 Offset: 0x2358564 VA: 0x2358564
	public void Hit(Collider collider, Vector3 force, Vector3 point) { }

	// RVA: 0x23588EC Offset: 0x23588EC VA: 0x23588EC
	public void .ctor() { }
}

// Namespace: 
[Serializable]
