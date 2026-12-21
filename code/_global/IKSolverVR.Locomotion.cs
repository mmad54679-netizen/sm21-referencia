// namespace: (global)
// kind: class
// source: dump.cs lines 429715-429831

public class IKSolverVR.Locomotion // TypeDefIndex: 7997
{
	// Fields
	[TooltipAttribute] // RVA: 0xE3171C Offset: 0xE3171C VA: 0xE3171C
	[RangeAttribute] // RVA: 0xE3171C Offset: 0xE3171C VA: 0xE3171C
	public float weight; // 0x10
	[TooltipAttribute] // RVA: 0xE31770 Offset: 0xE31770 VA: 0xE31770
	public float footDistance; // 0x14
	[TooltipAttribute] // RVA: 0xE317A8 Offset: 0xE317A8 VA: 0xE317A8
	public float stepThreshold; // 0x18
	[TooltipAttribute] // RVA: 0xE317E0 Offset: 0xE317E0 VA: 0xE317E0
	public float angleThreshold; // 0x1C
	[TooltipAttribute] // RVA: 0xE31818 Offset: 0xE31818 VA: 0xE31818
	public float comAngleMlp; // 0x20
	[TooltipAttribute] // RVA: 0xE31850 Offset: 0xE31850 VA: 0xE31850
	public float maxVelocity; // 0x24
	[TooltipAttribute] // RVA: 0xE31888 Offset: 0xE31888 VA: 0xE31888
	public float velocityFactor; // 0x28
	[TooltipAttribute] // RVA: 0xE318C0 Offset: 0xE318C0 VA: 0xE318C0
	[RangeAttribute] // RVA: 0xE318C0 Offset: 0xE318C0 VA: 0xE318C0
	public float maxLegStretch; // 0x2C
	[TooltipAttribute] // RVA: 0xE31918 Offset: 0xE31918 VA: 0xE31918
	public float rootSpeed; // 0x30
	[TooltipAttribute] // RVA: 0xE31950 Offset: 0xE31950 VA: 0xE31950
	public float stepSpeed; // 0x34
	[TooltipAttribute] // RVA: 0xE31988 Offset: 0xE31988 VA: 0xE31988
	public AnimationCurve stepHeight; // 0x38
	[TooltipAttribute] // RVA: 0xE319C0 Offset: 0xE319C0 VA: 0xE319C0
	public AnimationCurve heelHeight; // 0x40
	[TooltipAttribute] // RVA: 0xE319F8 Offset: 0xE319F8 VA: 0xE319F8
	[RangeAttribute] // RVA: 0xE319F8 Offset: 0xE319F8 VA: 0xE319F8
	public float relaxLegTwistMinAngle; // 0x48
	[TooltipAttribute] // RVA: 0xE31A50 Offset: 0xE31A50 VA: 0xE31A50
	public float relaxLegTwistSpeed; // 0x4C
	[TooltipAttribute] // RVA: 0xE31A88 Offset: 0xE31A88 VA: 0xE31A88
	public InterpolationMode stepInterpolation; // 0x50
	[TooltipAttribute] // RVA: 0xE31AC0 Offset: 0xE31AC0 VA: 0xE31AC0
	public Vector3 offset; // 0x54
	[HideInInspector] // RVA: 0xE31AF8 Offset: 0xE31AF8 VA: 0xE31AF8
	public bool blockingEnabled; // 0x60
	[HideInInspector] // RVA: 0xE31B08 Offset: 0xE31B08 VA: 0xE31B08
	public LayerMask blockingLayers; // 0x64
	[HideInInspector] // RVA: 0xE31B18 Offset: 0xE31B18 VA: 0xE31B18
	public float raycastRadius; // 0x68
	[HideInInspector] // RVA: 0xE31B28 Offset: 0xE31B28 VA: 0xE31B28
	public float raycastHeight; // 0x6C
	[TooltipAttribute] // RVA: 0xE31B38 Offset: 0xE31B38 VA: 0xE31B38
	public UnityEvent onLeftFootstep; // 0x70
	[TooltipAttribute] // RVA: 0xE31B70 Offset: 0xE31B70 VA: 0xE31B70
	public UnityEvent onRightFootstep; // 0x78
	[CompilerGeneratedAttribute] // RVA: 0xE31BA8 Offset: 0xE31BA8 VA: 0xE31BA8
	private Vector3 <centerOfMass>k__BackingField; // 0x80
	private IKSolverVR.Footstep[] footsteps; // 0x90
	private Vector3 lastComPosition; // 0x98
	private Vector3 comVelocity; // 0xA4
	private int leftFootIndex; // 0xB0
	private int rightFootIndex; // 0xB4

	// Properties
	public Vector3 centerOfMass { get; set; }
	public Vector3 leftFootstepPosition { get; }
	public Vector3 rightFootstepPosition { get; }
	public Quaternion leftFootstepRotation { get; }
	public Quaternion rightFootstepRotation { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE37420 Offset: 0xE37420 VA: 0xE37420
	// RVA: 0x2717044 Offset: 0x2717044 VA: 0x2717044
	public Vector3 get_centerOfMass() { }

	[CompilerGeneratedAttribute] // RVA: 0xE37430 Offset: 0xE37430 VA: 0xE37430
	// RVA: 0x2717050 Offset: 0x2717050 VA: 0x2717050
	private void set_centerOfMass(Vector3 value) { }

	// RVA: 0x270D72C Offset: 0x270D72C VA: 0x270D72C
	public void Initiate(Vector3[] positions, Quaternion[] rotations, bool hasToes) { }

	// RVA: 0x270B530 Offset: 0x270B530 VA: 0x270B530
	public void Reset(Vector3[] positions, Quaternion[] rotations) { }

	// RVA: 0x270A940 Offset: 0x270A940 VA: 0x270A940
	public void AddDeltaRotation(Quaternion delta, Vector3 pivot) { }

	// RVA: 0x270A790 Offset: 0x270A790 VA: 0x270A790
	public void AddDeltaPosition(Vector3 delta) { }

	// RVA: 0x270DF80 Offset: 0x270DF80 VA: 0x270DF80
	public void Solve(IKSolverVR.VirtualBone rootBone, IKSolverVR.Spine spine, IKSolverVR.Leg leftLeg, IKSolverVR.Leg rightLeg, IKSolverVR.Arm leftArm, IKSolverVR.Arm rightArm, int supportLegIndex, out Vector3 leftFootPosition, out Vector3 rightFootPosition, out Quaternion leftFootRotation, out Quaternion rightFootRotation, out float leftFootOffset, out float rightFootOffset, out float leftHeelOffset, out float rightHeelOffset) { }

	// RVA: 0x2717490 Offset: 0x2717490 VA: 0x2717490
	public Vector3 get_leftFootstepPosition() { }

	// RVA: 0x27174D0 Offset: 0x27174D0 VA: 0x27174D0
	public Vector3 get_rightFootstepPosition() { }

	// RVA: 0x2717514 Offset: 0x2717514 VA: 0x2717514
	public Quaternion get_leftFootstepRotation() { }

	// RVA: 0x2717554 Offset: 0x2717554 VA: 0x2717554
	public Quaternion get_rightFootstepRotation() { }

	// RVA: 0x271709C Offset: 0x271709C VA: 0x271709C
	private bool StepBlocked(Vector3 fromPosition, Vector3 toPosition, Vector3 rootPosition) { }

	// RVA: 0x2717240 Offset: 0x2717240 VA: 0x2717240
	private bool CanStep() { }

	// RVA: 0x27172C4 Offset: 0x27172C4 VA: 0x27172C4
	private static bool GetLineSphereCollision(Vector3 lineStart, Vector3 lineEnd, Vector3 sphereCenter, float sphereRadius) { }

	// RVA: 0x2711D18 Offset: 0x2711D18 VA: 0x2711D18
	public void .ctor() { }
}

// Namespace: 
[Serializable]
