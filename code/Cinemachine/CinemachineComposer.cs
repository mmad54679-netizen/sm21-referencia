// namespace: Cinemachine
// kind: class
// source: dump.cs lines 357357-357471

public class CinemachineComposer : CinemachineComponentBase // TypeDefIndex: 6186
{
	// Fields
	[TooltipAttribute] // RVA: 0xE089F4 Offset: 0xE089F4 VA: 0xE089F4
	public Vector3 m_TrackedObjectOffset; // 0x50
	[SpaceAttribute] // RVA: 0xE08A2C Offset: 0xE08A2C VA: 0xE08A2C
	[TooltipAttribute] // RVA: 0xE08A2C Offset: 0xE08A2C VA: 0xE08A2C
	[RangeAttribute] // RVA: 0xE08A2C Offset: 0xE08A2C VA: 0xE08A2C
	public float m_LookaheadTime; // 0x5C
	[TooltipAttribute] // RVA: 0xE08A90 Offset: 0xE08A90 VA: 0xE08A90
	[RangeAttribute] // RVA: 0xE08A90 Offset: 0xE08A90 VA: 0xE08A90
	public float m_LookaheadSmoothing; // 0x60
	[TooltipAttribute] // RVA: 0xE08AE4 Offset: 0xE08AE4 VA: 0xE08AE4
	public bool m_LookaheadIgnoreY; // 0x64
	[SpaceAttribute] // RVA: 0xE08B1C Offset: 0xE08B1C VA: 0xE08B1C
	[RangeAttribute] // RVA: 0xE08B1C Offset: 0xE08B1C VA: 0xE08B1C
	[TooltipAttribute] // RVA: 0xE08B1C Offset: 0xE08B1C VA: 0xE08B1C
	public float m_HorizontalDamping; // 0x68
	[RangeAttribute] // RVA: 0xE08B80 Offset: 0xE08B80 VA: 0xE08B80
	[TooltipAttribute] // RVA: 0xE08B80 Offset: 0xE08B80 VA: 0xE08B80
	public float m_VerticalDamping; // 0x6C
	[SpaceAttribute] // RVA: 0xE08BD4 Offset: 0xE08BD4 VA: 0xE08BD4
	[RangeAttribute] // RVA: 0xE08BD4 Offset: 0xE08BD4 VA: 0xE08BD4
	[TooltipAttribute] // RVA: 0xE08BD4 Offset: 0xE08BD4 VA: 0xE08BD4
	public float m_ScreenX; // 0x70
	[RangeAttribute] // RVA: 0xE08C38 Offset: 0xE08C38 VA: 0xE08C38
	[TooltipAttribute] // RVA: 0xE08C38 Offset: 0xE08C38 VA: 0xE08C38
	public float m_ScreenY; // 0x74
	[RangeAttribute] // RVA: 0xE08C8C Offset: 0xE08C8C VA: 0xE08C8C
	[TooltipAttribute] // RVA: 0xE08C8C Offset: 0xE08C8C VA: 0xE08C8C
	public float m_DeadZoneWidth; // 0x78
	[RangeAttribute] // RVA: 0xE08CE0 Offset: 0xE08CE0 VA: 0xE08CE0
	[TooltipAttribute] // RVA: 0xE08CE0 Offset: 0xE08CE0 VA: 0xE08CE0
	public float m_DeadZoneHeight; // 0x7C
	[RangeAttribute] // RVA: 0xE08D34 Offset: 0xE08D34 VA: 0xE08D34
	[TooltipAttribute] // RVA: 0xE08D34 Offset: 0xE08D34 VA: 0xE08D34
	public float m_SoftZoneWidth; // 0x80
	[RangeAttribute] // RVA: 0xE08D88 Offset: 0xE08D88 VA: 0xE08D88
	[TooltipAttribute] // RVA: 0xE08D88 Offset: 0xE08D88 VA: 0xE08D88
	public float m_SoftZoneHeight; // 0x84
	[RangeAttribute] // RVA: 0xE08DDC Offset: 0xE08DDC VA: 0xE08DDC
	[TooltipAttribute] // RVA: 0xE08DDC Offset: 0xE08DDC VA: 0xE08DDC
	public float m_BiasX; // 0x88
	[RangeAttribute] // RVA: 0xE08E30 Offset: 0xE08E30 VA: 0xE08E30
	[TooltipAttribute] // RVA: 0xE08E30 Offset: 0xE08E30 VA: 0xE08E30
	public float m_BiasY; // 0x8C
	[TooltipAttribute] // RVA: 0xE08E84 Offset: 0xE08E84 VA: 0xE08E84
	public bool m_CenterOnActivate; // 0x90
	[CompilerGeneratedAttribute] // RVA: 0xE08EBC Offset: 0xE08EBC VA: 0xE08EBC
	private Vector3 <TrackedPoint>k__BackingField; // 0x94
	private Vector3 m_CameraPosPrevFrame; // 0xA0
	private Vector3 m_LookAtPrevFrame; // 0xAC
	private Vector2 m_ScreenOffsetPrevFrame; // 0xB8
	private Quaternion m_CameraOrientationPrevFrame; // 0xC0
	internal PositionPredictor m_Predictor; // 0xD0
	private CinemachineComposer.FovCache mCache; // 0xD8

	// Properties
	public override bool IsValid { get; }
	public override CinemachineCore.Stage Stage { get; }
	public Vector3 TrackedPoint { get; set; }
	internal Rect SoftGuideRect { get; set; }
	internal Rect HardGuideRect { get; set; }

	// Methods

	// RVA: 0x228D668 Offset: 0x228D668 VA: 0x228D668 Slot: 4
	public override bool get_IsValid() { }

	// RVA: 0x228D704 Offset: 0x228D704 VA: 0x228D704 Slot: 6
	public override CinemachineCore.Stage get_Stage() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CB08 Offset: 0xE0CB08 VA: 0xE0CB08
	// RVA: 0x228D70C Offset: 0x228D70C VA: 0x228D70C
	public Vector3 get_TrackedPoint() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CB18 Offset: 0xE0CB18 VA: 0xE0CB18
	// RVA: 0x228D718 Offset: 0x228D718 VA: 0x228D718
	private void set_TrackedPoint(Vector3 value) { }

	// RVA: 0x228D724 Offset: 0x228D724 VA: 0x228D724 Slot: 10
	protected virtual Vector3 GetLookAtPointAndSetTrackedPoint(Vector3 lookAt, Vector3 up, float deltaTime) { }

	// RVA: 0x228D9E4 Offset: 0x228D9E4 VA: 0x228D9E4 Slot: 9
	public override void OnTargetObjectWarped(Transform target, Vector3 positionDelta) { }

	// RVA: 0x228DB50 Offset: 0x228DB50 VA: 0x228DB50 Slot: 5
	public override void PrePipelineMutateCameraState(ref CameraState curState, float deltaTime) { }

	// RVA: 0x228DBC4 Offset: 0x228DBC4 VA: 0x228DBC4 Slot: 7
	public override void MutateCameraState(ref CameraState curState, float deltaTime) { }

	// RVA: 0x228E3CC Offset: 0x228E3CC VA: 0x228E3CC
	internal Rect get_SoftGuideRect() { }

	// RVA: 0x228EACC Offset: 0x228EACC VA: 0x228EACC
	internal void set_SoftGuideRect(Rect value) { }

	// RVA: 0x228E418 Offset: 0x228E418 VA: 0x228E418
	internal Rect get_HardGuideRect() { }

	// RVA: 0x228EC2C Offset: 0x228EC2C VA: 0x228EC2C
	internal void set_HardGuideRect(Rect value) { }

	// RVA: 0x228E85C Offset: 0x228E85C VA: 0x228E85C
	private void RotateToScreenBounds(ref CameraState state, Rect screenRect, Vector3 trackedPoint, ref Quaternion rigOrientation, float fov, float fovH, float deltaTime) { }

	// RVA: 0x228EE50 Offset: 0x228EE50 VA: 0x228EE50
	private bool ClampVerticalBounds(ref Rect r, Vector3 dir, Vector3 up, float fov) { }

	// RVA: 0x228F03C Offset: 0x228F03C VA: 0x228F03C
	public void .ctor() { }
}

// Namespace: 
