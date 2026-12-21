// namespace: Cinemachine
// kind: class
// source: dump.cs lines 356098-356280

public class CinemachineFreeLook : CinemachineVirtualCameraBase // TypeDefIndex: 6157
{
	// Fields
	[TooltipAttribute] // RVA: 0xE07868 Offset: 0xE07868 VA: 0xE07868
	[NoSaveDuringPlayAttribute] // RVA: 0xE07868 Offset: 0xE07868 VA: 0xE07868
	public Transform m_LookAt; // 0x60
	[TooltipAttribute] // RVA: 0xE078B4 Offset: 0xE078B4 VA: 0xE078B4
	[NoSaveDuringPlayAttribute] // RVA: 0xE078B4 Offset: 0xE078B4 VA: 0xE078B4
	public Transform m_Follow; // 0x68
	[TooltipAttribute] // RVA: 0xE07900 Offset: 0xE07900 VA: 0xE07900
	[FormerlySerializedAsAttribute] // RVA: 0xE07900 Offset: 0xE07900 VA: 0xE07900
	public bool m_CommonLens; // 0x70
	[FormerlySerializedAsAttribute] // RVA: 0xE07960 Offset: 0xE07960 VA: 0xE07960
	[TooltipAttribute] // RVA: 0xE07960 Offset: 0xE07960 VA: 0xE07960
	[LensSettingsPropertyAttribute] // RVA: 0xE07960 Offset: 0xE07960 VA: 0xE07960
	public LensSettings m_Lens; // 0x74
	public CinemachineVirtualCameraBase.TransitionParams m_Transitions; // 0xA0
	[SerializeField] // RVA: 0xE079D0 Offset: 0xE079D0 VA: 0xE079D0
	[HideInInspector] // RVA: 0xE079D0 Offset: 0xE079D0 VA: 0xE079D0
	[FormerlySerializedAsAttribute] // RVA: 0xE079D0 Offset: 0xE079D0 VA: 0xE079D0
	[FormerlySerializedAsAttribute] // RVA: 0xE079D0 Offset: 0xE079D0 VA: 0xE079D0
	private CinemachineVirtualCameraBase.BlendHint m_LegacyBlendHint; // 0xB0
	[HeaderAttribute] // RVA: 0xE07A50 Offset: 0xE07A50 VA: 0xE07A50
	[TooltipAttribute] // RVA: 0xE07A50 Offset: 0xE07A50 VA: 0xE07A50
	[AxisStatePropertyAttribute] // RVA: 0xE07A50 Offset: 0xE07A50 VA: 0xE07A50
	public AxisState m_YAxis; // 0xB8
	[TooltipAttribute] // RVA: 0xE07AC0 Offset: 0xE07AC0 VA: 0xE07AC0
	public AxisState.Recentering m_YAxisRecentering; // 0x110
	[TooltipAttribute] // RVA: 0xE07AF8 Offset: 0xE07AF8 VA: 0xE07AF8
	[AxisStatePropertyAttribute] // RVA: 0xE07AF8 Offset: 0xE07AF8 VA: 0xE07AF8
	public AxisState m_XAxis; // 0x130
	[OrbitalTransposerHeadingPropertyAttribute] // RVA: 0xE07B44 Offset: 0xE07B44 VA: 0xE07B44
	[TooltipAttribute] // RVA: 0xE07B44 Offset: 0xE07B44 VA: 0xE07B44
	public CinemachineOrbitalTransposer.Heading m_Heading; // 0x188
	[TooltipAttribute] // RVA: 0xE07B90 Offset: 0xE07B90 VA: 0xE07B90
	public AxisState.Recentering m_RecenterToTargetHeading; // 0x194
	[HeaderAttribute] // RVA: 0xE07BC8 Offset: 0xE07BC8 VA: 0xE07BC8
	[TooltipAttribute] // RVA: 0xE07BC8 Offset: 0xE07BC8 VA: 0xE07BC8
	public CinemachineTransposer.BindingMode m_BindingMode; // 0x1B0
	[TooltipAttribute] // RVA: 0xE07C28 Offset: 0xE07C28 VA: 0xE07C28
	[RangeAttribute] // RVA: 0xE07C28 Offset: 0xE07C28 VA: 0xE07C28
	[FormerlySerializedAsAttribute] // RVA: 0xE07C28 Offset: 0xE07C28 VA: 0xE07C28
	public float m_SplineCurvature; // 0x1B4
	[TooltipAttribute] // RVA: 0xE07CA0 Offset: 0xE07CA0 VA: 0xE07CA0
	public CinemachineFreeLook.Orbit[] m_Orbits; // 0x1B8
	[SerializeField] // RVA: 0xE07CD8 Offset: 0xE07CD8 VA: 0xE07CD8
	[HideInInspector] // RVA: 0xE07CD8 Offset: 0xE07CD8 VA: 0xE07CD8
	[FormerlySerializedAsAttribute] // RVA: 0xE07CD8 Offset: 0xE07CD8 VA: 0xE07CD8
	private float m_LegacyHeadingBias; // 0x1C0
	private bool mUseLegacyRigDefinitions; // 0x1C4
	private bool mIsDestroyed; // 0x1C5
	private CameraState m_State; // 0x1C8
	[SerializeField] // RVA: 0xE07D34 Offset: 0xE07D34 VA: 0xE07D34
	[HideInInspector] // RVA: 0xE07D34 Offset: 0xE07D34 VA: 0xE07D34
	[NoSaveDuringPlayAttribute] // RVA: 0xE07D34 Offset: 0xE07D34 VA: 0xE07D34
	private CinemachineVirtualCamera[] m_Rigs; // 0x2A8
	private CinemachineOrbitalTransposer[] mOrbitals; // 0x2B0
	private CinemachineBlend mBlendA; // 0x2B8
	private CinemachineBlend mBlendB; // 0x2C0
	public static CinemachineFreeLook.CreateRigDelegate CreateRigOverride; // 0x0
	public static CinemachineFreeLook.DestroyRigDelegate DestroyRigOverride; // 0x8
	[CompilerGeneratedAttribute] // RVA: 0xE07D7C Offset: 0xE07D7C VA: 0xE07D7C
	private float <CachedXAxisHeading>k__BackingField; // 0x2C8
	private CinemachineFreeLook.Orbit[] m_CachedOrbits; // 0x2D0
	private float m_CachedTension; // 0x2D8
	private Vector4[] m_CachedKnots; // 0x2E0
	private Vector4[] m_CachedCtrl1; // 0x2E8
	private Vector4[] m_CachedCtrl2; // 0x2F0

	// Properties
	public static string[] RigNames { get; }
	public override bool PreviousStateIsValid { get; set; }
	public override CameraState State { get; }
	public override Transform LookAt { get; set; }
	public override Transform Follow { get; set; }
	private float CachedXAxisHeading { get; set; }

	// Methods

	// RVA: 0x1E8C4F8 Offset: 0x1E8C4F8 VA: 0x1E8C4F8 Slot: 37
	protected override void OnValidate() { }

	// RVA: 0x1E8C5C8 Offset: 0x1E8C5C8 VA: 0x1E8C5C8
	public CinemachineVirtualCamera GetRig(int i) { }

	// RVA: 0x1E8C80C Offset: 0x1E8C80C VA: 0x1E8C80C
	public static string[] get_RigNames() { }

	// RVA: 0x1E8C91C Offset: 0x1E8C91C VA: 0x1E8C91C Slot: 38
	protected override void OnEnable() { }

	// RVA: 0x1E8C948 Offset: 0x1E8C948 VA: 0x1E8C948 Slot: 34
	protected override void OnDestroy() { }

	// RVA: 0x1E8CAA0 Offset: 0x1E8CAA0 VA: 0x1E8CAA0
	private void OnTransformChildrenChanged() { }

	// RVA: 0x1E8CAA8 Offset: 0x1E8CAA8 VA: 0x1E8CAA8
	private void Reset() { }

	// RVA: 0x1E8CF9C Offset: 0x1E8CF9C VA: 0x1E8CF9C Slot: 30
	public override bool get_PreviousStateIsValid() { }

	// RVA: 0x1E8CFA4 Offset: 0x1E8CFA4 VA: 0x1E8CFA4 Slot: 31
	public override void set_PreviousStateIsValid(bool value) { }

	// RVA: 0x1E8D034 Offset: 0x1E8D034 VA: 0x1E8D034 Slot: 24
	public override CameraState get_State() { }

	// RVA: 0x1E8D044 Offset: 0x1E8D044 VA: 0x1E8D044 Slot: 26
	public override Transform get_LookAt() { }

	// RVA: 0x1E8D050 Offset: 0x1E8D050 VA: 0x1E8D050 Slot: 27
	public override void set_LookAt(Transform value) { }

	// RVA: 0x1E8D058 Offset: 0x1E8D058 VA: 0x1E8D058 Slot: 28
	public override Transform get_Follow() { }

	// RVA: 0x1E8D064 Offset: 0x1E8D064 VA: 0x1E8D064 Slot: 29
	public override void set_Follow(Transform value) { }

	// RVA: 0x1E8D06C Offset: 0x1E8D06C VA: 0x1E8D06C Slot: 25
	public override bool IsLiveChild(ICinemachineCamera vcam, bool dominantChildOnly = False) { }

	// RVA: 0x1E8D190 Offset: 0x1E8D190 VA: 0x1E8D190 Slot: 41
	public override void OnTargetObjectWarped(Transform target, Vector3 positionDelta) { }

	// RVA: 0x1E8D264 Offset: 0x1E8D264 VA: 0x1E8D264 Slot: 32
	public override void InternalUpdateCameraState(Vector3 worldUp, float deltaTime) { }

	// RVA: 0x1E8DC64 Offset: 0x1E8DC64 VA: 0x1E8DC64 Slot: 33
	public override void OnTransitionFromCamera(ICinemachineCamera fromCam, Vector3 worldUp, float deltaTime) { }

	// RVA: 0x1E8E400 Offset: 0x1E8E400 VA: 0x1E8E400
	private float GetYAxisClosestValue(Vector3 cameraPos, Vector3 up) { }

	// RVA: 0x1E8C5C0 Offset: 0x1E8C5C0 VA: 0x1E8C5C0
	private void InvalidateRigCache() { }

	// RVA: 0x1E8CAAC Offset: 0x1E8CAAC VA: 0x1E8CAAC
	private void DestroyRigs() { }

	// RVA: 0x1E8EE20 Offset: 0x1E8EE20 VA: 0x1E8EE20
	private CinemachineVirtualCamera[] CreateRigs(CinemachineVirtualCamera[] copyFrom) { }

	// RVA: 0x1E8C628 Offset: 0x1E8C628 VA: 0x1E8C628
	private void UpdateRigCache() { }

	// RVA: 0x1E8F65C Offset: 0x1E8F65C VA: 0x1E8F65C
	private int LocateExistingRigs(string[] rigNames, bool forceOrbital) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0C9F8 Offset: 0xE0C9F8 VA: 0xE0C9F8
	// RVA: 0x1E8FE40 Offset: 0x1E8FE40 VA: 0x1E8FE40
	private float get_CachedXAxisHeading() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CA08 Offset: 0xE0CA08 VA: 0xE0CA08
	// RVA: 0x1E8FE48 Offset: 0x1E8FE48 VA: 0x1E8FE48
	private void set_CachedXAxisHeading(float value) { }

	// RVA: 0x1E8FE50 Offset: 0x1E8FE50 VA: 0x1E8FE50
	private float UpdateXAxisHeading(CinemachineOrbitalTransposer orbital, float deltaTime, Vector3 up) { }

	// RVA: 0x1E8D7B0 Offset: 0x1E8D7B0 VA: 0x1E8D7B0
	private void PushSettingsToRigs() { }

	// RVA: 0x1E8D164 Offset: 0x1E8D164 VA: 0x1E8D164
	private float GetYAxisValue() { }

	// RVA: 0x1E8D624 Offset: 0x1E8D624 VA: 0x1E8D624
	private CameraState CalculateNewState(Vector3 worldUp, float deltaTime) { }

	// RVA: 0x1E8E874 Offset: 0x1E8E874 VA: 0x1E8E874
	public Vector3 GetLocalPositionForCameraFromInput(float t) { }

	// RVA: 0x1E900F4 Offset: 0x1E900F4 VA: 0x1E900F4
	private void UpdateCachedSpline() { }

	// RVA: 0x1E9048C Offset: 0x1E9048C VA: 0x1E9048C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
