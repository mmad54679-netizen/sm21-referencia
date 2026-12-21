// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 431930-431956

public class BodyTilt : OffsetModifier // TypeDefIndex: 8044
{
	// Fields
	[TooltipAttribute] // RVA: 0xE2FF30 Offset: 0xE2FF30 VA: 0xE2FF30
	public float tiltSpeed; // 0x2C
	[TooltipAttribute] // RVA: 0xE2FF68 Offset: 0xE2FF68 VA: 0xE2FF68
	public float tiltSensitivity; // 0x30
	[TooltipAttribute] // RVA: 0xE2FFA0 Offset: 0xE2FFA0 VA: 0xE2FFA0
	public OffsetPose poseLeft; // 0x38
	[TooltipAttribute] // RVA: 0xE2FFD8 Offset: 0xE2FFD8 VA: 0xE2FFD8
	public OffsetPose poseRight; // 0x40
	private float tiltAngle; // 0x48
	private Vector3 lastForward; // 0x4C

	// Methods

	// RVA: 0x2342874 Offset: 0x2342874 VA: 0x2342874 Slot: 5
	protected override void Start() { }

	// RVA: 0x23428BC Offset: 0x23428BC VA: 0x23428BC Slot: 4
	protected override void OnModifyOffset() { }

	// RVA: 0x2342AEC Offset: 0x2342AEC VA: 0x2342AEC
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
