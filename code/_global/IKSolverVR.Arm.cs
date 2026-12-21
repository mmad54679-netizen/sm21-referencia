// namespace: (global)
// kind: class
// source: dump.cs lines 429287-429418

public class IKSolverVR.Arm : IKSolverVR.BodyPart // TypeDefIndex: 7992
{
	// Fields
	[TooltipAttribute] // RVA: 0xE30F88 Offset: 0xE30F88 VA: 0xE30F88
	public Transform target; // 0x48
	[TooltipAttribute] // RVA: 0xE30FC0 Offset: 0xE30FC0 VA: 0xE30FC0
	public Transform bendGoal; // 0x50
	[TooltipAttribute] // RVA: 0xE30FF8 Offset: 0xE30FF8 VA: 0xE30FF8
	[RangeAttribute] // RVA: 0xE30FF8 Offset: 0xE30FF8 VA: 0xE30FF8
	public float positionWeight; // 0x58
	[TooltipAttribute] // RVA: 0xE3104C Offset: 0xE3104C VA: 0xE3104C
	[RangeAttribute] // RVA: 0xE3104C Offset: 0xE3104C VA: 0xE3104C
	public float rotationWeight; // 0x5C
	[TooltipAttribute] // RVA: 0xE310A0 Offset: 0xE310A0 VA: 0xE310A0
	public IKSolverVR.Arm.ShoulderRotationMode shoulderRotationMode; // 0x60
	[TooltipAttribute] // RVA: 0xE310D8 Offset: 0xE310D8 VA: 0xE310D8
	[RangeAttribute] // RVA: 0xE310D8 Offset: 0xE310D8 VA: 0xE310D8
	public float shoulderRotationWeight; // 0x64
	[TooltipAttribute] // RVA: 0xE3112C Offset: 0xE3112C VA: 0xE3112C
	[RangeAttribute] // RVA: 0xE3112C Offset: 0xE3112C VA: 0xE3112C
	public float shoulderTwistWeight; // 0x68
	[TooltipAttribute] // RVA: 0xE31180 Offset: 0xE31180 VA: 0xE31180
	[RangeAttribute] // RVA: 0xE31180 Offset: 0xE31180 VA: 0xE31180
	public float bendGoalWeight; // 0x6C
	[TooltipAttribute] // RVA: 0xE311D4 Offset: 0xE311D4 VA: 0xE311D4
	[RangeAttribute] // RVA: 0xE311D4 Offset: 0xE311D4 VA: 0xE311D4
	public float swivelOffset; // 0x70
	[TooltipAttribute] // RVA: 0xE31230 Offset: 0xE31230 VA: 0xE31230
	public Vector3 wristToPalmAxis; // 0x74
	[TooltipAttribute] // RVA: 0xE31268 Offset: 0xE31268 VA: 0xE31268
	public Vector3 palmToThumbAxis; // 0x80
	[TooltipAttribute] // RVA: 0xE312A0 Offset: 0xE312A0 VA: 0xE312A0
	[RangeAttribute] // RVA: 0xE312A0 Offset: 0xE312A0 VA: 0xE312A0
	public float armLengthMlp; // 0x8C
	[TooltipAttribute] // RVA: 0xE312F8 Offset: 0xE312F8 VA: 0xE312F8
	public AnimationCurve stretchCurve; // 0x90
	[HideInInspector] // RVA: 0xE31330 Offset: 0xE31330 VA: 0xE31330
	public Vector3 IKPosition; // 0x98
	[HideInInspector] // RVA: 0xE31340 Offset: 0xE31340 VA: 0xE31340
	public Quaternion IKRotation; // 0xA4
	[HideInInspector] // RVA: 0xE31350 Offset: 0xE31350 VA: 0xE31350
	public Vector3 bendDirection; // 0xB4
	[HideInInspector] // RVA: 0xE31360 Offset: 0xE31360 VA: 0xE31360
	public Vector3 handPositionOffset; // 0xC0
	[CompilerGeneratedAttribute] // RVA: 0xE31370 Offset: 0xE31370 VA: 0xE31370
	private Vector3 <position>k__BackingField; // 0xCC
	[CompilerGeneratedAttribute] // RVA: 0xE31380 Offset: 0xE31380 VA: 0xE31380
	private Quaternion <rotation>k__BackingField; // 0xD8
	private bool hasShoulder; // 0xE8
	private Vector3 chestForwardAxis; // 0xEC
	private Vector3 chestUpAxis; // 0xF8
	private Quaternion chestRotation; // 0x104
	private Vector3 chestForward; // 0x114
	private Vector3 chestUp; // 0x120
	private Quaternion forearmRelToUpperArm; // 0x12C
	private const float yawOffsetAngle = 45;
	private const float pitchOffsetAngle = -30;

	// Properties
	public Vector3 position { get; set; }
	public Quaternion rotation { get; set; }
	private IKSolverVR.VirtualBone shoulder { get; }
	private IKSolverVR.VirtualBone upperArm { get; }
	private IKSolverVR.VirtualBone forearm { get; }
	private IKSolverVR.VirtualBone hand { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE37300 Offset: 0xE37300 VA: 0xE37300
	// RVA: 0x2711DFC Offset: 0x2711DFC VA: 0x2711DFC
	public Vector3 get_position() { }

	[CompilerGeneratedAttribute] // RVA: 0xE37310 Offset: 0xE37310 VA: 0xE37310
	// RVA: 0x2711E08 Offset: 0x2711E08 VA: 0x2711E08
	private void set_position(Vector3 value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE37320 Offset: 0xE37320 VA: 0xE37320
	// RVA: 0x2711E14 Offset: 0x2711E14 VA: 0x2711E14
	public Quaternion get_rotation() { }

	[CompilerGeneratedAttribute] // RVA: 0xE37330 Offset: 0xE37330 VA: 0xE37330
	// RVA: 0x2711E20 Offset: 0x2711E20 VA: 0x2711E20
	private void set_rotation(Quaternion value) { }

	// RVA: 0x2711E2C Offset: 0x2711E2C VA: 0x2711E2C
	private IKSolverVR.VirtualBone get_shoulder() { }

	// RVA: 0x2711E60 Offset: 0x2711E60 VA: 0x2711E60
	private IKSolverVR.VirtualBone get_upperArm() { }

	// RVA: 0x2711EA0 Offset: 0x2711EA0 VA: 0x2711EA0
	private IKSolverVR.VirtualBone get_forearm() { }

	// RVA: 0x2711EEC Offset: 0x2711EEC VA: 0x2711EEC
	private IKSolverVR.VirtualBone get_hand() { }

	// RVA: 0x2711F38 Offset: 0x2711F38 VA: 0x2711F38 Slot: 4
	protected override void OnRead(Vector3[] positions, Quaternion[] rotations, bool hasChest, bool hasNeck, bool hasShoulders, bool hasToes, bool hasLegs, int rootIndex, int index) { }

	// RVA: 0x27126A0 Offset: 0x27126A0 VA: 0x27126A0 Slot: 5
	public override void PreSolve() { }

	// RVA: 0x2712894 Offset: 0x2712894 VA: 0x2712894 Slot: 7
	public override void ApplyOffsets() { }

	// RVA: 0x2712940 Offset: 0x2712940 VA: 0x2712940
	private void Stretching() { }

	// RVA: 0x270FE00 Offset: 0x270FE00 VA: 0x270FE00
	public void Solve(bool isLeft) { }

	// RVA: 0x2713D68 Offset: 0x2713D68 VA: 0x2713D68 Slot: 8
	public override void ResetOffsets() { }

	// RVA: 0x2713DD8 Offset: 0x2713DD8 VA: 0x2713DD8 Slot: 6
	public override void Write(ref Vector3[] solvedPositions, ref Quaternion[] solvedRotations) { }

	// RVA: 0x2712D58 Offset: 0x2712D58 VA: 0x2712D58
	private float DamperValue(float value, float min, float max, float weight = 1) { }

	// RVA: 0x2713064 Offset: 0x2713064 VA: 0x2713064
	private Vector3 GetBendNormal(Vector3 dir) { }

	// RVA: 0x2713FF8 Offset: 0x2713FF8 VA: 0x2713FF8
	private void Visualize(IKSolverVR.VirtualBone bone1, IKSolverVR.VirtualBone bone2, IKSolverVR.VirtualBone bone3, Color color) { }

	// RVA: 0x2711AFC Offset: 0x2711AFC VA: 0x2711AFC
	public void .ctor() { }
}

// Namespace: 
[Serializable]
