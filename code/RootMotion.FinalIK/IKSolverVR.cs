// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 429140-429286

public class IKSolverVR : IKSolver // TypeDefIndex: 7991
{
	// Fields
	private Transform[] solverTransforms; // 0x58
	private bool hasChest; // 0x60
	private bool hasNeck; // 0x61
	private bool hasShoulders; // 0x62
	private bool hasToes; // 0x63
	private bool hasLegs; // 0x64
	private Vector3[] readPositions; // 0x68
	private Quaternion[] readRotations; // 0x70
	private Vector3[] solvedPositions; // 0x78
	private Quaternion[] solvedRotations; // 0x80
	private Quaternion[] defaultLocalRotations; // 0x88
	private Vector3[] defaultLocalPositions; // 0x90
	private Vector3 rootV; // 0x98
	private Vector3 rootVelocity; // 0xA4
	private Vector3 bodyOffset; // 0xB0
	private int supportLegIndex; // 0xBC
	[TooltipAttribute] // RVA: 0xE2EDF0 Offset: 0xE2EDF0 VA: 0xE2EDF0
	public bool plantFeet; // 0xC0
	[CompilerGeneratedAttribute] // RVA: 0xE2EE28 Offset: 0xE2EE28 VA: 0xE2EE28
	private IKSolverVR.VirtualBone <rootBone>k__BackingField; // 0xC8
	[TooltipAttribute] // RVA: 0xE2EE38 Offset: 0xE2EE38 VA: 0xE2EE38
	public IKSolverVR.Spine spine; // 0xD0
	[TooltipAttribute] // RVA: 0xE2EE70 Offset: 0xE2EE70 VA: 0xE2EE70
	public IKSolverVR.Arm leftArm; // 0xD8
	[TooltipAttribute] // RVA: 0xE2EEA8 Offset: 0xE2EEA8 VA: 0xE2EEA8
	public IKSolverVR.Arm rightArm; // 0xE0
	[TooltipAttribute] // RVA: 0xE2EEE0 Offset: 0xE2EEE0 VA: 0xE2EEE0
	public IKSolverVR.Leg leftLeg; // 0xE8
	[TooltipAttribute] // RVA: 0xE2EF18 Offset: 0xE2EF18 VA: 0xE2EF18
	public IKSolverVR.Leg rightLeg; // 0xF0
	[TooltipAttribute] // RVA: 0xE2EF50 Offset: 0xE2EF50 VA: 0xE2EF50
	public IKSolverVR.Locomotion locomotion; // 0xF8
	private IKSolverVR.Leg[] legs; // 0x100
	private IKSolverVR.Arm[] arms; // 0x108
	private Vector3 headPosition; // 0x110
	private Vector3 headDeltaPosition; // 0x11C
	private Vector3 raycastOriginPelvis; // 0x128
	private Vector3 lastOffset; // 0x134
	private Vector3 debugPos1; // 0x140
	private Vector3 debugPos2; // 0x14C
	private Vector3 debugPos3; // 0x158
	private Vector3 debugPos4; // 0x164

	// Properties
	[HideInInspector] // RVA: 0xE37764 Offset: 0xE37764 VA: 0xE37764
	public IKSolverVR.VirtualBone rootBone { get; set; }

	// Methods

	// RVA: 0x27092D0 Offset: 0x27092D0 VA: 0x27092D0
	public void SetToReferences(VRIK.References references) { }

	// RVA: 0x270970C Offset: 0x270970C VA: 0x270970C
	public void GuessHandOrientations(VRIK.References references, bool onlyIfZero) { }

	// RVA: 0x27095B4 Offset: 0x27095B4 VA: 0x27095B4
	public void DefaultAnimationCurves() { }

	// RVA: 0x270A0F8 Offset: 0x270A0F8 VA: 0x270A0F8
	public void AddPositionOffset(IKSolverVR.PositionOffset positionOffset, Vector3 value) { }

	// RVA: 0x270A3D4 Offset: 0x270A3D4 VA: 0x270A3D4
	public void AddRotationOffset(IKSolverVR.RotationOffset rotationOffset, Vector3 value) { }

	// RVA: 0x270A478 Offset: 0x270A478 VA: 0x270A478
	public void AddRotationOffset(IKSolverVR.RotationOffset rotationOffset, Quaternion value) { }

	// RVA: 0x270A60C Offset: 0x270A60C VA: 0x270A60C
	public void AddPlatformMotion(Vector3 deltaPosition, Quaternion deltaRotation, Vector3 platformPivot) { }

	// RVA: 0x270AD18 Offset: 0x270AD18 VA: 0x270AD18
	public void Reset() { }

	// RVA: 0x270B7E4 Offset: 0x270B7E4 VA: 0x270B7E4 Slot: 9
	public override void StoreDefaultLocalState() { }

	// RVA: 0x270B958 Offset: 0x270B958 VA: 0x270B958 Slot: 8
	public override void FixTransforms() { }

	// RVA: 0x270BAFC Offset: 0x270BAFC VA: 0x270BAFC Slot: 6
	public override IKSolver.Point[] GetPoints() { }

	// RVA: 0x270BB70 Offset: 0x270BB70 VA: 0x270BB70 Slot: 7
	public override IKSolver.Point GetPoint(Transform transform) { }

	// RVA: 0x270BBE4 Offset: 0x270BBE4 VA: 0x270BBE4 Slot: 4
	public override bool IsValid(ref string message) { }

	// RVA: 0x270BDF8 Offset: 0x270BDF8 VA: 0x270BDF8
	private Vector3 GetNormal(Transform[] transforms) { }

	// RVA: 0x27099AC Offset: 0x27099AC VA: 0x27099AC
	private Vector3 GuessWristToPalmAxis(Transform hand, Transform forearm) { }

	// RVA: 0x2709B84 Offset: 0x2709B84 VA: 0x2709B84
	private Vector3 GuessPalmToThumbAxis(Transform hand, Transform forearm) { }

	// RVA: 0x2709FD4 Offset: 0x2709FD4 VA: 0x2709FD4
	private static Keyframe[] GetSineKeyframes(float mag) { }

	// RVA: 0x270AE88 Offset: 0x270AE88 VA: 0x270AE88
	private void UpdateSolverTransforms() { }

	// RVA: 0x270C0D8 Offset: 0x270C0D8 VA: 0x270C0D8 Slot: 10
	protected override void OnInitiate() { }

	// RVA: 0x270C120 Offset: 0x270C120 VA: 0x270C120 Slot: 11
	protected override void OnUpdate() { }

	// RVA: 0x270D2D8 Offset: 0x270D2D8 VA: 0x270D2D8
	private void WriteTransforms() { }

	// RVA: 0x270AFF0 Offset: 0x270AFF0 VA: 0x270AFF0
	private void Read(Vector3[] positions, Quaternion[] rotations, bool hasChest, bool hasNeck, bool hasShoulders, bool hasToes, bool hasLegs) { }

	// RVA: 0x270C18C Offset: 0x270C18C VA: 0x270C18C
	private void Solve() { }

	// RVA: 0x270D534 Offset: 0x270D534 VA: 0x270D534
	private Vector3 GetPosition(int index) { }

	// RVA: 0x270D57C Offset: 0x270D57C VA: 0x270D57C
	private Quaternion GetRotation(int index) { }

	[CompilerGeneratedAttribute] // RVA: 0xE35E70 Offset: 0xE35E70 VA: 0xE35E70
	// RVA: 0x2711778 Offset: 0x2711778 VA: 0x2711778
	public IKSolverVR.VirtualBone get_rootBone() { }

	[CompilerGeneratedAttribute] // RVA: 0xE35E80 Offset: 0xE35E80 VA: 0xE35E80
	// RVA: 0x2711780 Offset: 0x2711780 VA: 0x2711780
	private void set_rootBone(IKSolverVR.VirtualBone value) { }

	// RVA: 0x270D188 Offset: 0x270D188 VA: 0x270D188
	private void Write() { }

	// RVA: 0x2711190 Offset: 0x2711190 VA: 0x2711190
	private Vector3 GetPelvisOffset() { }

	// RVA: 0x2711788 Offset: 0x2711788 VA: 0x2711788
	public void .ctor() { }
}

// Namespace: 
[Serializable]
