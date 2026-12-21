// namespace: Cinemachine
// kind: class
// source: dump.cs lines 357868-357967

public class CinemachineOrbitalTransposer : CinemachineTransposer // TypeDefIndex: 6196
{
	// Fields
	[SpaceAttribute] // RVA: 0xE09B1C Offset: 0xE09B1C VA: 0xE09B1C
	[OrbitalTransposerHeadingPropertyAttribute] // RVA: 0xE09B1C Offset: 0xE09B1C VA: 0xE09B1C
	[TooltipAttribute] // RVA: 0xE09B1C Offset: 0xE09B1C VA: 0xE09B1C
	public CinemachineOrbitalTransposer.Heading m_Heading; // 0xB8
	[TooltipAttribute] // RVA: 0xE09B78 Offset: 0xE09B78 VA: 0xE09B78
	public AxisState.Recentering m_RecenterToTargetHeading; // 0xC4
	[TooltipAttribute] // RVA: 0xE09BB0 Offset: 0xE09BB0 VA: 0xE09BB0
	[AxisStatePropertyAttribute] // RVA: 0xE09BB0 Offset: 0xE09BB0 VA: 0xE09BB0
	public AxisState m_XAxis; // 0xE0
	[SerializeField] // RVA: 0xE09BFC Offset: 0xE09BFC VA: 0xE09BFC
	[HideInInspector] // RVA: 0xE09BFC Offset: 0xE09BFC VA: 0xE09BFC
	[FormerlySerializedAsAttribute] // RVA: 0xE09BFC Offset: 0xE09BFC VA: 0xE09BFC
	private float m_LegacyRadius; // 0x138
	[SerializeField] // RVA: 0xE09C58 Offset: 0xE09C58 VA: 0xE09C58
	[HideInInspector] // RVA: 0xE09C58 Offset: 0xE09C58 VA: 0xE09C58
	[FormerlySerializedAsAttribute] // RVA: 0xE09C58 Offset: 0xE09C58 VA: 0xE09C58
	private float m_LegacyHeightOffset; // 0x13C
	[SerializeField] // RVA: 0xE09CB4 Offset: 0xE09CB4 VA: 0xE09CB4
	[HideInInspector] // RVA: 0xE09CB4 Offset: 0xE09CB4 VA: 0xE09CB4
	[FormerlySerializedAsAttribute] // RVA: 0xE09CB4 Offset: 0xE09CB4 VA: 0xE09CB4
	private float m_LegacyHeadingBias; // 0x140
	[HideInInspector] // RVA: 0xE09D10 Offset: 0xE09D10 VA: 0xE09D10
	[NoSaveDuringPlayAttribute] // RVA: 0xE09D10 Offset: 0xE09D10 VA: 0xE09D10
	public bool m_HeadingIsSlave; // 0x144
	internal CinemachineOrbitalTransposer.UpdateHeadingDelegate HeadingUpdater; // 0x148
	private Vector3 mLastTargetPosition; // 0x150
	private HeadingTracker mHeadingTracker; // 0x160
	private Rigidbody mTargetRigidBody; // 0x168
	[CompilerGeneratedAttribute] // RVA: 0xE09D48 Offset: 0xE09D48 VA: 0xE09D48
	private Transform <PreviousTarget>k__BackingField; // 0x170
	private Quaternion mHeadingPrevFrame; // 0x178
	private Vector3 mOffsetPrevFrame; // 0x188
	[CompilerGeneratedAttribute] // RVA: 0xE09D58 Offset: 0xE09D58 VA: 0xE09D58
	private float <LastHeading>k__BackingField; // 0x194

	// Properties
	private Transform PreviousTarget { get; set; }
	private float LastHeading { get; set; }

	// Methods

	// RVA: 0x1E94F14 Offset: 0x1E94F14 VA: 0x1E94F14 Slot: 10
	protected override void OnValidate() { }

	// RVA: 0x1E95018 Offset: 0x1E95018 VA: 0x1E95018
	public float UpdateHeading(float deltaTime, Vector3 up, ref AxisState axis) { }

	// RVA: 0x1E8FFBC Offset: 0x1E8FFBC VA: 0x1E8FFBC
	public float UpdateHeading(float deltaTime, Vector3 up, ref AxisState axis, ref AxisState.Recentering recentering, bool isLive) { }

	// RVA: 0x1E954B4 Offset: 0x1E954B4 VA: 0x1E954B4
	private void OnEnable() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CBE8 Offset: 0xE0CBE8 VA: 0xE0CBE8
	// RVA: 0x1E9552C Offset: 0x1E9552C VA: 0x1E9552C
	private Transform get_PreviousTarget() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CBF8 Offset: 0xE0CBF8 VA: 0xE0CBF8
	// RVA: 0x1E95534 Offset: 0x1E95534 VA: 0x1E95534
	private void set_PreviousTarget(Transform value) { }

	// RVA: 0x1E9553C Offset: 0x1E9553C VA: 0x1E9553C Slot: 9
	public override void OnTargetObjectWarped(Transform target, Vector3 positionDelta) { }

	// RVA: 0x1E95668 Offset: 0x1E95668 VA: 0x1E95668 Slot: 8
	public override bool OnTransitionFromCamera(ICinemachineCamera fromCam, Vector3 worldUp, float deltaTime, ref CinemachineVirtualCameraBase.TransitionParams transitionParams) { }

	// RVA: 0x1E8E0C4 Offset: 0x1E8E0C4 VA: 0x1E8E0C4
	public float GetAxisClosestValue(Vector3 cameraPos, Vector3 up) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CC08 Offset: 0xE0CC08 VA: 0xE0CC08
	// RVA: 0x1E957C0 Offset: 0x1E957C0 VA: 0x1E957C0
	private float get_LastHeading() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CC18 Offset: 0xE0CC18 VA: 0xE0CC18
	// RVA: 0x1E957C8 Offset: 0x1E957C8 VA: 0x1E957C8
	private void set_LastHeading(float value) { }

	// RVA: 0x1E957D0 Offset: 0x1E957D0 VA: 0x1E957D0 Slot: 7
	public override void MutateCameraState(ref CameraState curState, float deltaTime) { }

	// RVA: 0x1E961B8 Offset: 0x1E961B8 VA: 0x1E961B8 Slot: 11
	public override Vector3 GetTargetCameraPosition(Vector3 worldUp) { }

	// RVA: 0x1E9638C Offset: 0x1E9638C VA: 0x1E9638C
	private static string GetFullName(GameObject current) { }

	// RVA: 0x1E95024 Offset: 0x1E95024 VA: 0x1E95024
	private float GetTargetHeading(float currentHeading, Quaternion targetOrientation) { }

	// RVA: 0x1E964EC Offset: 0x1E964EC VA: 0x1E964EC
	public void .ctor() { }
}

// Namespace: 
[DocumentationSortingAttribute] // RVA: 0xE0678C Offset: 0xE0678C VA: 0xE0678C
[Serializable]
