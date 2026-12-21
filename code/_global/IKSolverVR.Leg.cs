// namespace: (global)
// kind: class
// source: dump.cs lines 429567-429714

public class IKSolverVR.Leg : IKSolverVR.BodyPart // TypeDefIndex: 7996
{
	// Fields
	[TooltipAttribute] // RVA: 0xE313D0 Offset: 0xE313D0 VA: 0xE313D0
	public Transform target; // 0x48
	[TooltipAttribute] // RVA: 0xE31408 Offset: 0xE31408 VA: 0xE31408
	public Transform bendGoal; // 0x50
	[TooltipAttribute] // RVA: 0xE31440 Offset: 0xE31440 VA: 0xE31440
	[RangeAttribute] // RVA: 0xE31440 Offset: 0xE31440 VA: 0xE31440
	public float positionWeight; // 0x58
	[TooltipAttribute] // RVA: 0xE31494 Offset: 0xE31494 VA: 0xE31494
	[RangeAttribute] // RVA: 0xE31494 Offset: 0xE31494 VA: 0xE31494
	public float rotationWeight; // 0x5C
	[TooltipAttribute] // RVA: 0xE314E8 Offset: 0xE314E8 VA: 0xE314E8
	[RangeAttribute] // RVA: 0xE314E8 Offset: 0xE314E8 VA: 0xE314E8
	public float bendGoalWeight; // 0x60
	[TooltipAttribute] // RVA: 0xE3153C Offset: 0xE3153C VA: 0xE3153C
	[RangeAttribute] // RVA: 0xE3153C Offset: 0xE3153C VA: 0xE3153C
	public float swivelOffset; // 0x64
	[TooltipAttribute] // RVA: 0xE31598 Offset: 0xE31598 VA: 0xE31598
	[RangeAttribute] // RVA: 0xE31598 Offset: 0xE31598 VA: 0xE31598
	public float bendToTargetWeight; // 0x68
	[TooltipAttribute] // RVA: 0xE315EC Offset: 0xE315EC VA: 0xE315EC
	[RangeAttribute] // RVA: 0xE315EC Offset: 0xE315EC VA: 0xE315EC
	public float legLengthMlp; // 0x6C
	[TooltipAttribute] // RVA: 0xE31644 Offset: 0xE31644 VA: 0xE31644
	public AnimationCurve stretchCurve; // 0x70
	[HideInInspector] // RVA: 0xE3167C Offset: 0xE3167C VA: 0xE3167C
	public Vector3 IKPosition; // 0x78
	[HideInInspector] // RVA: 0xE3168C Offset: 0xE3168C VA: 0xE3168C
	public Quaternion IKRotation; // 0x84
	[HideInInspector] // RVA: 0xE3169C Offset: 0xE3169C VA: 0xE3169C
	public Vector3 footPositionOffset; // 0x94
	[HideInInspector] // RVA: 0xE316AC Offset: 0xE316AC VA: 0xE316AC
	public Vector3 heelPositionOffset; // 0xA0
	[HideInInspector] // RVA: 0xE316BC Offset: 0xE316BC VA: 0xE316BC
	public Quaternion footRotationOffset; // 0xAC
	[HideInInspector] // RVA: 0xE316CC Offset: 0xE316CC VA: 0xE316CC
	public float currentMag; // 0xBC
	[CompilerGeneratedAttribute] // RVA: 0xE316DC Offset: 0xE316DC VA: 0xE316DC
	private Vector3 <position>k__BackingField; // 0xC0
	[CompilerGeneratedAttribute] // RVA: 0xE316EC Offset: 0xE316EC VA: 0xE316EC
	private Quaternion <rotation>k__BackingField; // 0xCC
	[CompilerGeneratedAttribute] // RVA: 0xE316FC Offset: 0xE316FC VA: 0xE316FC
	private bool <hasToes>k__BackingField; // 0xDC
	[CompilerGeneratedAttribute] // RVA: 0xE3170C Offset: 0xE3170C VA: 0xE3170C
	private Vector3 <thighRelativeToPelvis>k__BackingField; // 0xE0
	private Vector3 footPosition; // 0xEC
	private Quaternion footRotation; // 0xF8
	private Vector3 bendNormal; // 0x108
	private Quaternion calfRelToThigh; // 0x114
	private Quaternion thighRelToFoot; // 0x124
	private Vector3 bendNormalRelToPelvis; // 0x134
	private Vector3 bendNormalRelToTarget; // 0x140

	// Properties
	public Vector3 position { get; set; }
	public Quaternion rotation { get; set; }
	public bool hasToes { get; set; }
	public IKSolverVR.VirtualBone thigh { get; }
	private IKSolverVR.VirtualBone calf { get; }
	private IKSolverVR.VirtualBone foot { get; }
	private IKSolverVR.VirtualBone toes { get; }
	public IKSolverVR.VirtualBone lastBone { get; }
	public Vector3 thighRelativeToPelvis { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE373A0 Offset: 0xE373A0 VA: 0xE373A0
	// RVA: 0x271535C Offset: 0x271535C VA: 0x271535C
	public Vector3 get_position() { }

	[CompilerGeneratedAttribute] // RVA: 0xE373B0 Offset: 0xE373B0 VA: 0xE373B0
	// RVA: 0x2715368 Offset: 0x2715368 VA: 0x2715368
	private void set_position(Vector3 value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE373C0 Offset: 0xE373C0 VA: 0xE373C0
	// RVA: 0x2715374 Offset: 0x2715374 VA: 0x2715374
	public Quaternion get_rotation() { }

	[CompilerGeneratedAttribute] // RVA: 0xE373D0 Offset: 0xE373D0 VA: 0xE373D0
	// RVA: 0x2715380 Offset: 0x2715380 VA: 0x2715380
	private void set_rotation(Quaternion value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE373E0 Offset: 0xE373E0 VA: 0xE373E0
	// RVA: 0x271538C Offset: 0x271538C VA: 0x271538C
	public bool get_hasToes() { }

	[CompilerGeneratedAttribute] // RVA: 0xE373F0 Offset: 0xE373F0 VA: 0xE373F0
	// RVA: 0x2715394 Offset: 0x2715394 VA: 0x2715394
	private void set_hasToes(bool value) { }

	// RVA: 0x27153A0 Offset: 0x27153A0 VA: 0x27153A0
	public IKSolverVR.VirtualBone get_thigh() { }

	// RVA: 0x27153D4 Offset: 0x27153D4 VA: 0x27153D4
	private IKSolverVR.VirtualBone get_calf() { }

	// RVA: 0x271540C Offset: 0x271540C VA: 0x271540C
	private IKSolverVR.VirtualBone get_foot() { }

	// RVA: 0x2715444 Offset: 0x2715444 VA: 0x2715444
	private IKSolverVR.VirtualBone get_toes() { }

	// RVA: 0x270F440 Offset: 0x270F440 VA: 0x270F440
	public IKSolverVR.VirtualBone get_lastBone() { }

	[CompilerGeneratedAttribute] // RVA: 0xE37400 Offset: 0xE37400 VA: 0xE37400
	// RVA: 0x271547C Offset: 0x271547C VA: 0x271547C
	public Vector3 get_thighRelativeToPelvis() { }

	[CompilerGeneratedAttribute] // RVA: 0xE37410 Offset: 0xE37410 VA: 0xE37410
	// RVA: 0x2715488 Offset: 0x2715488 VA: 0x2715488
	private void set_thighRelativeToPelvis(Vector3 value) { }

	// RVA: 0x2715494 Offset: 0x2715494 VA: 0x2715494 Slot: 4
	protected override void OnRead(Vector3[] positions, Quaternion[] rotations, bool hasChest, bool hasNeck, bool hasShoulders, bool hasToes, bool hasLegs, int rootIndex, int index) { }

	// RVA: 0x2715AB0 Offset: 0x2715AB0 VA: 0x2715AB0 Slot: 5
	public override void PreSolve() { }

	// RVA: 0x27162C0 Offset: 0x27162C0 VA: 0x27162C0 Slot: 7
	public override void ApplyOffsets() { }

	// RVA: 0x27161BC Offset: 0x27161BC VA: 0x27161BC
	private void ApplyPositionOffset(Vector3 offset, float weight) { }

	// RVA: 0x2715F84 Offset: 0x2715F84 VA: 0x2715F84
	private void ApplyRotationOffset(Quaternion offset, float weight) { }

	// RVA: 0x270F7D8 Offset: 0x270F7D8 VA: 0x270F7D8
	public void Solve(bool stretch) { }

	// RVA: 0x2716878 Offset: 0x2716878 VA: 0x2716878
	private void Stretching() { }

	// RVA: 0x2716D78 Offset: 0x2716D78 VA: 0x2716D78 Slot: 6
	public override void Write(ref Vector3[] solvedPositions, ref Quaternion[] solvedRotations) { }

	// RVA: 0x2716F94 Offset: 0x2716F94 VA: 0x2716F94 Slot: 8
	public override void ResetOffsets() { }

	// RVA: 0x2711C24 Offset: 0x2711C24 VA: 0x2711C24
	public void .ctor() { }
}

// Namespace: 
[Serializable]
