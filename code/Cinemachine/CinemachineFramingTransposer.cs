// namespace: Cinemachine
// kind: class
// source: dump.cs lines 357497-357687

public class CinemachineFramingTransposer : CinemachineComponentBase // TypeDefIndex: 6188
{
	// Fields
	[TooltipAttribute] // RVA: 0xE08ECC Offset: 0xE08ECC VA: 0xE08ECC
	[RangeAttribute] // RVA: 0xE08ECC Offset: 0xE08ECC VA: 0xE08ECC
	public float m_LookaheadTime; // 0x50
	[TooltipAttribute] // RVA: 0xE08F20 Offset: 0xE08F20 VA: 0xE08F20
	[RangeAttribute] // RVA: 0xE08F20 Offset: 0xE08F20 VA: 0xE08F20
	public float m_LookaheadSmoothing; // 0x54
	[TooltipAttribute] // RVA: 0xE08F74 Offset: 0xE08F74 VA: 0xE08F74
	public bool m_LookaheadIgnoreY; // 0x58
	[SpaceAttribute] // RVA: 0xE08FAC Offset: 0xE08FAC VA: 0xE08FAC
	[RangeAttribute] // RVA: 0xE08FAC Offset: 0xE08FAC VA: 0xE08FAC
	[TooltipAttribute] // RVA: 0xE08FAC Offset: 0xE08FAC VA: 0xE08FAC
	public float m_XDamping; // 0x5C
	[RangeAttribute] // RVA: 0xE09010 Offset: 0xE09010 VA: 0xE09010
	[TooltipAttribute] // RVA: 0xE09010 Offset: 0xE09010 VA: 0xE09010
	public float m_YDamping; // 0x60
	[RangeAttribute] // RVA: 0xE09064 Offset: 0xE09064 VA: 0xE09064
	[TooltipAttribute] // RVA: 0xE09064 Offset: 0xE09064 VA: 0xE09064
	public float m_ZDamping; // 0x64
	[SpaceAttribute] // RVA: 0xE090B8 Offset: 0xE090B8 VA: 0xE090B8
	[RangeAttribute] // RVA: 0xE090B8 Offset: 0xE090B8 VA: 0xE090B8
	[TooltipAttribute] // RVA: 0xE090B8 Offset: 0xE090B8 VA: 0xE090B8
	public float m_ScreenX; // 0x68
	[RangeAttribute] // RVA: 0xE0911C Offset: 0xE0911C VA: 0xE0911C
	[TooltipAttribute] // RVA: 0xE0911C Offset: 0xE0911C VA: 0xE0911C
	public float m_ScreenY; // 0x6C
	[TooltipAttribute] // RVA: 0xE09170 Offset: 0xE09170 VA: 0xE09170
	public float m_CameraDistance; // 0x70
	[SpaceAttribute] // RVA: 0xE091A8 Offset: 0xE091A8 VA: 0xE091A8
	[RangeAttribute] // RVA: 0xE091A8 Offset: 0xE091A8 VA: 0xE091A8
	[TooltipAttribute] // RVA: 0xE091A8 Offset: 0xE091A8 VA: 0xE091A8
	public float m_DeadZoneWidth; // 0x74
	[RangeAttribute] // RVA: 0xE0920C Offset: 0xE0920C VA: 0xE0920C
	[TooltipAttribute] // RVA: 0xE0920C Offset: 0xE0920C VA: 0xE0920C
	public float m_DeadZoneHeight; // 0x78
	[TooltipAttribute] // RVA: 0xE09260 Offset: 0xE09260 VA: 0xE09260
	[FormerlySerializedAsAttribute] // RVA: 0xE09260 Offset: 0xE09260 VA: 0xE09260
	public float m_DeadZoneDepth; // 0x7C
	[SpaceAttribute] // RVA: 0xE092C0 Offset: 0xE092C0 VA: 0xE092C0
	[TooltipAttribute] // RVA: 0xE092C0 Offset: 0xE092C0 VA: 0xE092C0
	public bool m_UnlimitedSoftZone; // 0x80
	[RangeAttribute] // RVA: 0xE0930C Offset: 0xE0930C VA: 0xE0930C
	[TooltipAttribute] // RVA: 0xE0930C Offset: 0xE0930C VA: 0xE0930C
	public float m_SoftZoneWidth; // 0x84
	[RangeAttribute] // RVA: 0xE09360 Offset: 0xE09360 VA: 0xE09360
	[TooltipAttribute] // RVA: 0xE09360 Offset: 0xE09360 VA: 0xE09360
	public float m_SoftZoneHeight; // 0x88
	[RangeAttribute] // RVA: 0xE093B4 Offset: 0xE093B4 VA: 0xE093B4
	[TooltipAttribute] // RVA: 0xE093B4 Offset: 0xE093B4 VA: 0xE093B4
	public float m_BiasX; // 0x8C
	[RangeAttribute] // RVA: 0xE09408 Offset: 0xE09408 VA: 0xE09408
	[TooltipAttribute] // RVA: 0xE09408 Offset: 0xE09408 VA: 0xE09408
	public float m_BiasY; // 0x90
	[TooltipAttribute] // RVA: 0xE0945C Offset: 0xE0945C VA: 0xE0945C
	public bool m_CenterOnActivate; // 0x94
	[SpaceAttribute] // RVA: 0xE09494 Offset: 0xE09494 VA: 0xE09494
	[TooltipAttribute] // RVA: 0xE09494 Offset: 0xE09494 VA: 0xE09494
	[FormerlySerializedAsAttribute] // RVA: 0xE09494 Offset: 0xE09494 VA: 0xE09494
	public CinemachineFramingTransposer.FramingMode m_GroupFramingMode; // 0x98
	[TooltipAttribute] // RVA: 0xE09504 Offset: 0xE09504 VA: 0xE09504
	public CinemachineFramingTransposer.AdjustmentMode m_AdjustmentMode; // 0x9C
	[TooltipAttribute] // RVA: 0xE0953C Offset: 0xE0953C VA: 0xE0953C
	public float m_GroupFramingSize; // 0xA0
	[TooltipAttribute] // RVA: 0xE09574 Offset: 0xE09574 VA: 0xE09574
	public float m_MaxDollyIn; // 0xA4
	[TooltipAttribute] // RVA: 0xE095AC Offset: 0xE095AC VA: 0xE095AC
	public float m_MaxDollyOut; // 0xA8
	[TooltipAttribute] // RVA: 0xE095E4 Offset: 0xE095E4 VA: 0xE095E4
	public float m_MinimumDistance; // 0xAC
	[TooltipAttribute] // RVA: 0xE0961C Offset: 0xE0961C VA: 0xE0961C
	public float m_MaximumDistance; // 0xB0
	[RangeAttribute] // RVA: 0xE09654 Offset: 0xE09654 VA: 0xE09654
	[TooltipAttribute] // RVA: 0xE09654 Offset: 0xE09654 VA: 0xE09654
	public float m_MinimumFOV; // 0xB4
	[RangeAttribute] // RVA: 0xE096AC Offset: 0xE096AC VA: 0xE096AC
	[TooltipAttribute] // RVA: 0xE096AC Offset: 0xE096AC VA: 0xE096AC
	public float m_MaximumFOV; // 0xB8
	[TooltipAttribute] // RVA: 0xE09704 Offset: 0xE09704 VA: 0xE09704
	public float m_MinimumOrthoSize; // 0xBC
	[TooltipAttribute] // RVA: 0xE0973C Offset: 0xE0973C VA: 0xE0973C
	public float m_MaximumOrthoSize; // 0xC0
	private const float kMinimumCameraDistance = 0.01;
	private Vector3 m_PreviousCameraPosition; // 0xC4
	private PositionPredictor m_Predictor; // 0xD0
	[CompilerGeneratedAttribute] // RVA: 0xE09774 Offset: 0xE09774 VA: 0xE09774
	private Vector3 <TrackedPoint>k__BackingField; // 0xD8
	[CompilerGeneratedAttribute] // RVA: 0xE09784 Offset: 0xE09784 VA: 0xE09784
	private bool <InheritingPosition>k__BackingField; // 0xE4
	private float m_prevFOV; // 0xE8
	[CompilerGeneratedAttribute] // RVA: 0xE09794 Offset: 0xE09794 VA: 0xE09794
	private Bounds <LastBounds>k__BackingField; // 0xEC
	[CompilerGeneratedAttribute] // RVA: 0xE097A4 Offset: 0xE097A4 VA: 0xE097A4
	private Matrix4x4 <LastBoundsMatrix>k__BackingField; // 0x104

	// Properties
	internal Rect SoftGuideRect { get; set; }
	internal Rect HardGuideRect { get; set; }
	public override bool IsValid { get; }
	public override CinemachineCore.Stage Stage { get; }
	public Vector3 TrackedPoint { get; set; }
	private bool InheritingPosition { get; set; }
	public Bounds LastBounds { get; set; }
	public Matrix4x4 LastBoundsMatrix { get; set; }

	// Methods

	// RVA: 0x1E89BE0 Offset: 0x1E89BE0 VA: 0x1E89BE0
	internal Rect get_SoftGuideRect() { }

	// RVA: 0x1E89C2C Offset: 0x1E89C2C VA: 0x1E89C2C
	internal void set_SoftGuideRect(Rect value) { }

	// RVA: 0x1E89D8C Offset: 0x1E89D8C VA: 0x1E89D8C
	internal Rect get_HardGuideRect() { }

	// RVA: 0x1E89E90 Offset: 0x1E89E90 VA: 0x1E89E90
	internal void set_HardGuideRect(Rect value) { }

	// RVA: 0x1E8A0B4 Offset: 0x1E8A0B4 VA: 0x1E8A0B4
	private void OnValidate() { }

	// RVA: 0x1E8A214 Offset: 0x1E8A214 VA: 0x1E8A214 Slot: 4
	public override bool get_IsValid() { }

	// RVA: 0x1E8A2B4 Offset: 0x1E8A2B4 VA: 0x1E8A2B4 Slot: 6
	public override CinemachineCore.Stage get_Stage() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CB28 Offset: 0xE0CB28 VA: 0xE0CB28
	// RVA: 0x1E8A2BC Offset: 0x1E8A2BC VA: 0x1E8A2BC
	public Vector3 get_TrackedPoint() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CB38 Offset: 0xE0CB38 VA: 0xE0CB38
	// RVA: 0x1E8A2C8 Offset: 0x1E8A2C8 VA: 0x1E8A2C8
	private void set_TrackedPoint(Vector3 value) { }

	// RVA: 0x1E8A2D4 Offset: 0x1E8A2D4 VA: 0x1E8A2D4 Slot: 9
	public override void OnTargetObjectWarped(Transform target, Vector3 positionDelta) { }

	// RVA: 0x1E8A430 Offset: 0x1E8A430 VA: 0x1E8A430 Slot: 8
	public override bool OnTransitionFromCamera(ICinemachineCamera fromCam, Vector3 worldUp, float deltaTime, ref CinemachineVirtualCameraBase.TransitionParams transitionParams) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CB48 Offset: 0xE0CB48 VA: 0xE0CB48
	// RVA: 0x1E8A548 Offset: 0x1E8A548 VA: 0x1E8A548
	private bool get_InheritingPosition() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CB58 Offset: 0xE0CB58 VA: 0xE0CB58
	// RVA: 0x1E8A550 Offset: 0x1E8A550 VA: 0x1E8A550
	private void set_InheritingPosition(bool value) { }

	// RVA: 0x1E8A55C Offset: 0x1E8A55C VA: 0x1E8A55C
	private Rect ScreenToOrtho(Rect rScreen, float orthoSize, float aspect) { }

	// RVA: 0x1E8A638 Offset: 0x1E8A638 VA: 0x1E8A638
	private Vector3 OrthoOffsetToScreenBounds(Vector3 targetPos2D, Rect screenRect) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CB68 Offset: 0xE0CB68 VA: 0xE0CB68
	// RVA: 0x1E8A784 Offset: 0x1E8A784 VA: 0x1E8A784
	public Bounds get_LastBounds() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CB78 Offset: 0xE0CB78 VA: 0xE0CB78
	// RVA: 0x1E8A798 Offset: 0x1E8A798 VA: 0x1E8A798
	private void set_LastBounds(Bounds value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CB88 Offset: 0xE0CB88 VA: 0xE0CB88
	// RVA: 0x1E8A7AC Offset: 0x1E8A7AC VA: 0x1E8A7AC
	public Matrix4x4 get_LastBoundsMatrix() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CB98 Offset: 0xE0CB98 VA: 0xE0CB98
	// RVA: 0x1E8A7D8 Offset: 0x1E8A7D8 VA: 0x1E8A7D8
	private void set_LastBoundsMatrix(Matrix4x4 value) { }

	// RVA: 0x1E8A804 Offset: 0x1E8A804 VA: 0x1E8A804 Slot: 7
	public override void MutateCameraState(ref CameraState curState, float deltaTime) { }

	// RVA: 0x1E8BCB0 Offset: 0x1E8BCB0 VA: 0x1E8BCB0
	private float GetTargetHeight(Vector2 boundsSize) { }

	// RVA: 0x1E8B780 Offset: 0x1E8B780 VA: 0x1E8B780
	private Vector3 ComputeGroupBounds(ICinemachineTargetGroup group, ref CameraState curState) { }

	// RVA: 0x1E8BDD8 Offset: 0x1E8BDD8 VA: 0x1E8BDD8
	private static Bounds GetScreenSpaceGroupBoundingBox(ICinemachineTargetGroup group, ref Vector3 pos, Quaternion orientation) { }

	// RVA: 0x1E8C3FC Offset: 0x1E8C3FC VA: 0x1E8C3FC
	public void .ctor() { }
}

// Namespace: 
[DocumentationSortingAttribute] // RVA: 0xE06764 Offset: 0xE06764 VA: 0xE06764
