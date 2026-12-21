// namespace: (global)
// kind: class
// source: dump.cs lines 429832-430020

public class IKSolverVR.Spine : IKSolverVR.BodyPart // TypeDefIndex: 7998
{
	// Fields
	[TooltipAttribute] // RVA: 0xE31BB8 Offset: 0xE31BB8 VA: 0xE31BB8
	public Transform headTarget; // 0x48
	[TooltipAttribute] // RVA: 0xE31BF0 Offset: 0xE31BF0 VA: 0xE31BF0
	public Transform pelvisTarget; // 0x50
	[TooltipAttribute] // RVA: 0xE31C28 Offset: 0xE31C28 VA: 0xE31C28
	[RangeAttribute] // RVA: 0xE31C28 Offset: 0xE31C28 VA: 0xE31C28
	public float positionWeight; // 0x58
	[TooltipAttribute] // RVA: 0xE31C7C Offset: 0xE31C7C VA: 0xE31C7C
	[RangeAttribute] // RVA: 0xE31C7C Offset: 0xE31C7C VA: 0xE31C7C
	public float rotationWeight; // 0x5C
	[TooltipAttribute] // RVA: 0xE31CD0 Offset: 0xE31CD0 VA: 0xE31CD0
	[RangeAttribute] // RVA: 0xE31CD0 Offset: 0xE31CD0 VA: 0xE31CD0
	public float pelvisPositionWeight; // 0x60
	[TooltipAttribute] // RVA: 0xE31D24 Offset: 0xE31D24 VA: 0xE31D24
	[RangeAttribute] // RVA: 0xE31D24 Offset: 0xE31D24 VA: 0xE31D24
	public float pelvisRotationWeight; // 0x64
	[TooltipAttribute] // RVA: 0xE31D78 Offset: 0xE31D78 VA: 0xE31D78
	public Transform chestGoal; // 0x68
	[TooltipAttribute] // RVA: 0xE31DB0 Offset: 0xE31DB0 VA: 0xE31DB0
	[RangeAttribute] // RVA: 0xE31DB0 Offset: 0xE31DB0 VA: 0xE31DB0
	public float chestGoalWeight; // 0x70
	[TooltipAttribute] // RVA: 0xE31E04 Offset: 0xE31E04 VA: 0xE31E04
	public float minHeadHeight; // 0x74
	[TooltipAttribute] // RVA: 0xE31E3C Offset: 0xE31E3C VA: 0xE31E3C
	[RangeAttribute] // RVA: 0xE31E3C Offset: 0xE31E3C VA: 0xE31E3C
	public float bodyPosStiffness; // 0x78
	[TooltipAttribute] // RVA: 0xE31E90 Offset: 0xE31E90 VA: 0xE31E90
	[RangeAttribute] // RVA: 0xE31E90 Offset: 0xE31E90 VA: 0xE31E90
	public float bodyRotStiffness; // 0x7C
	[TooltipAttribute] // RVA: 0xE31EE4 Offset: 0xE31EE4 VA: 0xE31EE4
	[FormerlySerializedAsAttribute] // RVA: 0xE31EE4 Offset: 0xE31EE4 VA: 0xE31EE4
	[RangeAttribute] // RVA: 0xE31EE4 Offset: 0xE31EE4 VA: 0xE31EE4
	public float neckStiffness; // 0x80
	[TooltipAttribute] // RVA: 0xE31F5C Offset: 0xE31F5C VA: 0xE31F5C
	[RangeAttribute] // RVA: 0xE31F5C Offset: 0xE31F5C VA: 0xE31F5C
	public float rotateChestByHands; // 0x84
	[TooltipAttribute] // RVA: 0xE31FB0 Offset: 0xE31FB0 VA: 0xE31FB0
	[RangeAttribute] // RVA: 0xE31FB0 Offset: 0xE31FB0 VA: 0xE31FB0
	public float chestClampWeight; // 0x88
	[TooltipAttribute] // RVA: 0xE32004 Offset: 0xE32004 VA: 0xE32004
	[RangeAttribute] // RVA: 0xE32004 Offset: 0xE32004 VA: 0xE32004
	public float headClampWeight; // 0x8C
	[TooltipAttribute] // RVA: 0xE32058 Offset: 0xE32058 VA: 0xE32058
	public float moveBodyBackWhenCrouching; // 0x90
	[TooltipAttribute] // RVA: 0xE32090 Offset: 0xE32090 VA: 0xE32090
	[RangeAttribute] // RVA: 0xE32090 Offset: 0xE32090 VA: 0xE32090
	public float maintainPelvisPosition; // 0x94
	[TooltipAttribute] // RVA: 0xE320E4 Offset: 0xE320E4 VA: 0xE320E4
	[RangeAttribute] // RVA: 0xE320E4 Offset: 0xE320E4 VA: 0xE320E4
	public float maxRootAngle; // 0x98
	[HideInInspector] // RVA: 0xE3213C Offset: 0xE3213C VA: 0xE3213C
	public Vector3 IKPositionHead; // 0x9C
	[HideInInspector] // RVA: 0xE3214C Offset: 0xE3214C VA: 0xE3214C
	public Quaternion IKRotationHead; // 0xA8
	[HideInInspector] // RVA: 0xE3215C Offset: 0xE3215C VA: 0xE3215C
	public Vector3 IKPositionPelvis; // 0xB8
	[HideInInspector] // RVA: 0xE3216C Offset: 0xE3216C VA: 0xE3216C
	public Quaternion IKRotationPelvis; // 0xC4
	[HideInInspector] // RVA: 0xE3217C Offset: 0xE3217C VA: 0xE3217C
	public Vector3 goalPositionChest; // 0xD4
	[HideInInspector] // RVA: 0xE3218C Offset: 0xE3218C VA: 0xE3218C
	public Vector3 pelvisPositionOffset; // 0xE0
	[HideInInspector] // RVA: 0xE3219C Offset: 0xE3219C VA: 0xE3219C
	public Vector3 chestPositionOffset; // 0xEC
	[HideInInspector] // RVA: 0xE321AC Offset: 0xE321AC VA: 0xE321AC
	public Vector3 headPositionOffset; // 0xF8
	[HideInInspector] // RVA: 0xE321BC Offset: 0xE321BC VA: 0xE321BC
	public Quaternion pelvisRotationOffset; // 0x104
	[HideInInspector] // RVA: 0xE321CC Offset: 0xE321CC VA: 0xE321CC
	public Quaternion chestRotationOffset; // 0x114
	[HideInInspector] // RVA: 0xE321DC Offset: 0xE321DC VA: 0xE321DC
	public Quaternion headRotationOffset; // 0x124
	[HideInInspector] // RVA: 0xE321EC Offset: 0xE321EC VA: 0xE321EC
	public Vector3 faceDirection; // 0x134
	[HideInInspector] // RVA: 0xE321FC Offset: 0xE321FC VA: 0xE321FC
	public Vector3 locomotionHeadPositionOffset; // 0x140
	[HideInInspector] // RVA: 0xE3220C Offset: 0xE3220C VA: 0xE3220C
	public Vector3 headPosition; // 0x14C
	[CompilerGeneratedAttribute] // RVA: 0xE3221C Offset: 0xE3221C VA: 0xE3221C
	private Quaternion <anchorRotation>k__BackingField; // 0x158
	private Quaternion headRotation; // 0x168
	private Quaternion pelvisRotation; // 0x178
	private Quaternion anchorRelativeToHead; // 0x188
	private Quaternion anchorRelativeToPelvis; // 0x198
	private Quaternion pelvisRelativeRotation; // 0x1A8
	private Quaternion chestRelativeRotation; // 0x1B8
	private Vector3 headDeltaPosition; // 0x1C8
	private Quaternion pelvisDeltaRotation; // 0x1D4
	private Quaternion chestTargetRotation; // 0x1E4
	private int pelvisIndex; // 0x1F4
	private int spineIndex; // 0x1F8
	private int chestIndex; // 0x1FC
	private int neckIndex; // 0x200
	private int headIndex; // 0x204
	private float length; // 0x208
	private bool hasChest; // 0x20C
	private bool hasNeck; // 0x20D
	private bool hasLegs; // 0x20E
	private float headHeight; // 0x210
	private float sizeMlp; // 0x214
	private Vector3 chestForward; // 0x218

	// Properties
	public IKSolverVR.VirtualBone pelvis { get; }
	public IKSolverVR.VirtualBone firstSpineBone { get; }
	public IKSolverVR.VirtualBone chest { get; }
	private IKSolverVR.VirtualBone neck { get; }
	public IKSolverVR.VirtualBone head { get; }
	public Quaternion anchorRotation { get; set; }

	// Methods

	// RVA: 0x270B7A4 Offset: 0x270B7A4 VA: 0x270B7A4
	public IKSolverVR.VirtualBone get_pelvis() { }

	// RVA: 0x2717598 Offset: 0x2717598 VA: 0x2717598
	public IKSolverVR.VirtualBone get_firstSpineBone() { }

	// RVA: 0x270FDAC Offset: 0x270FDAC VA: 0x270FDAC
	public IKSolverVR.VirtualBone get_chest() { }

	// RVA: 0x27175D8 Offset: 0x27175D8 VA: 0x27175D8
	private IKSolverVR.VirtualBone get_neck() { }

	// RVA: 0x271705C Offset: 0x271705C VA: 0x271705C
	public IKSolverVR.VirtualBone get_head() { }

	[CompilerGeneratedAttribute] // RVA: 0xE37440 Offset: 0xE37440 VA: 0xE37440
	// RVA: 0x2717618 Offset: 0x2717618 VA: 0x2717618
	public Quaternion get_anchorRotation() { }

	[CompilerGeneratedAttribute] // RVA: 0xE37450 Offset: 0xE37450 VA: 0xE37450
	// RVA: 0x271762C Offset: 0x271762C VA: 0x271762C
	private void set_anchorRotation(Quaternion value) { }

	// RVA: 0x2717640 Offset: 0x2717640 VA: 0x2717640 Slot: 4
	protected override void OnRead(Vector3[] positions, Quaternion[] rotations, bool hasChest, bool hasNeck, bool hasShoulders, bool hasToes, bool hasLegs, int rootIndex, int index) { }

	// RVA: 0x2718100 Offset: 0x2718100 VA: 0x2718100 Slot: 5
	public override void PreSolve() { }

	// RVA: 0x2718310 Offset: 0x2718310 VA: 0x2718310 Slot: 7
	public override void ApplyOffsets() { }

	// RVA: 0x27188C8 Offset: 0x27188C8 VA: 0x27188C8
	private void CalculateChestTargetRotation(IKSolverVR.VirtualBone rootBone, IKSolverVR.Arm[] arms) { }

	// RVA: 0x270DA24 Offset: 0x270DA24 VA: 0x270DA24
	public void Solve(IKSolverVR.VirtualBone rootBone, IKSolverVR.Leg[] legs, IKSolverVR.Arm[] arms) { }

	// RVA: 0x2719284 Offset: 0x2719284 VA: 0x2719284
	private void FABRIKPass(Vector3 animatedPelvisPos, Vector3 rootUp) { }

	// RVA: 0x2719930 Offset: 0x2719930 VA: 0x2719930
	private void SolvePelvis() { }

	// RVA: 0x271A100 Offset: 0x271A100 VA: 0x271A100 Slot: 6
	public override void Write(ref Vector3[] solvedPositions, ref Quaternion[] solvedRotations) { }

	// RVA: 0x271A2DC Offset: 0x271A2DC VA: 0x271A2DC Slot: 8
	public override void ResetOffsets() { }

	// RVA: 0x2718AF8 Offset: 0x2718AF8 VA: 0x2718AF8
	private void AdjustChestByHands(ref Quaternion chestTargetRotation, IKSolverVR.Arm[] arms) { }

	// RVA: 0x270F480 Offset: 0x270F480 VA: 0x270F480
	public void InverseTranslateToHead(IKSolverVR.Leg[] legs, bool limited, bool useCurrentLegMag, Vector3 offset, float w) { }

	// RVA: 0x2718E7C Offset: 0x2718E7C VA: 0x2718E7C
	private void TranslatePelvis(IKSolverVR.Leg[] legs, Vector3 deltaPosition, Quaternion deltaRotation) { }

	// RVA: 0x271A3D4 Offset: 0x271A3D4 VA: 0x271A3D4
	private Vector3 LimitPelvisPosition(IKSolverVR.Leg[] legs, Vector3 pelvisPosition, bool useCurrentLegMag, int it = 2) { }

	// RVA: 0x27196E4 Offset: 0x27196E4 VA: 0x27196E4
	private void Bend(IKSolverVR.VirtualBone[] bones, int firstIndex, int lastIndex, Quaternion targetRotation, float clampWeight, bool uniformWeight, float w) { }

	// RVA: 0x2719430 Offset: 0x2719430 VA: 0x2719430
	private void Bend(IKSolverVR.VirtualBone[] bones, int firstIndex, int lastIndex, Quaternion targetRotation, Quaternion rotationOffset, float clampWeight, bool uniformWeight, float w) { }

	// RVA: 0x2711930 Offset: 0x2711930 VA: 0x2711930
	public void .ctor() { }
}

// Namespace: 
[Serializable]
