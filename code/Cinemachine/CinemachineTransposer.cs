// namespace: Cinemachine
// kind: class
// source: dump.cs lines 358241-358336

public class CinemachineTransposer : CinemachineComponentBase // TypeDefIndex: 6207
{
	// Fields
	[TooltipAttribute] // RVA: 0xE0A250 Offset: 0xE0A250 VA: 0xE0A250
	public CinemachineTransposer.BindingMode m_BindingMode; // 0x50
	[TooltipAttribute] // RVA: 0xE0A288 Offset: 0xE0A288 VA: 0xE0A288
	public Vector3 m_FollowOffset; // 0x54
	[RangeAttribute] // RVA: 0xE0A2C0 Offset: 0xE0A2C0 VA: 0xE0A2C0
	[TooltipAttribute] // RVA: 0xE0A2C0 Offset: 0xE0A2C0 VA: 0xE0A2C0
	public float m_XDamping; // 0x60
	[RangeAttribute] // RVA: 0xE0A314 Offset: 0xE0A314 VA: 0xE0A314
	[TooltipAttribute] // RVA: 0xE0A314 Offset: 0xE0A314 VA: 0xE0A314
	public float m_YDamping; // 0x64
	[RangeAttribute] // RVA: 0xE0A368 Offset: 0xE0A368 VA: 0xE0A368
	[TooltipAttribute] // RVA: 0xE0A368 Offset: 0xE0A368 VA: 0xE0A368
	public float m_ZDamping; // 0x68
	public CinemachineTransposer.AngularDampingMode m_AngularDampingMode; // 0x6C
	[RangeAttribute] // RVA: 0xE0A3BC Offset: 0xE0A3BC VA: 0xE0A3BC
	[TooltipAttribute] // RVA: 0xE0A3BC Offset: 0xE0A3BC VA: 0xE0A3BC
	public float m_PitchDamping; // 0x70
	[RangeAttribute] // RVA: 0xE0A410 Offset: 0xE0A410 VA: 0xE0A410
	[TooltipAttribute] // RVA: 0xE0A410 Offset: 0xE0A410 VA: 0xE0A410
	public float m_YawDamping; // 0x74
	[RangeAttribute] // RVA: 0xE0A464 Offset: 0xE0A464 VA: 0xE0A464
	[TooltipAttribute] // RVA: 0xE0A464 Offset: 0xE0A464 VA: 0xE0A464
	public float m_RollDamping; // 0x78
	[RangeAttribute] // RVA: 0xE0A4B8 Offset: 0xE0A4B8 VA: 0xE0A4B8
	[TooltipAttribute] // RVA: 0xE0A4B8 Offset: 0xE0A4B8 VA: 0xE0A4B8
	public float m_AngularDamping; // 0x7C
	[CompilerGeneratedAttribute] // RVA: 0xE0A50C Offset: 0xE0A50C VA: 0xE0A50C
	private bool <HideOffsetInInspector>k__BackingField; // 0x80
	private Vector3 m_PreviousTargetPosition; // 0x84
	private Quaternion m_PreviousReferenceOrientation; // 0x90
	private Quaternion m_targetOrientationOnAssign; // 0xA0
	private Transform m_previousTarget; // 0xB0

	// Properties
	public bool HideOffsetInInspector { get; set; }
	public Vector3 EffectiveOffset { get; }
	public override bool IsValid { get; }
	public override CinemachineCore.Stage Stage { get; }
	protected Vector3 Damping { get; }
	protected Vector3 AngularDamping { get; }

	// Methods

	// RVA: 0x27EBCBC Offset: 0x27EBCBC VA: 0x27EBCBC Slot: 10
	protected virtual void OnValidate() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CC28 Offset: 0xE0CC28 VA: 0xE0CC28
	// RVA: 0x27EBD78 Offset: 0x27EBD78 VA: 0x27EBD78
	public bool get_HideOffsetInInspector() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CC38 Offset: 0xE0CC38 VA: 0xE0CC38
	// RVA: 0x27EBD80 Offset: 0x27EBD80 VA: 0x27EBD80
	public void set_HideOffsetInInspector(bool value) { }

	// RVA: 0x27EBCE4 Offset: 0x27EBCE4 VA: 0x27EBCE4
	public Vector3 get_EffectiveOffset() { }

	// RVA: 0x27EBD8C Offset: 0x27EBD8C VA: 0x27EBD8C Slot: 4
	public override bool get_IsValid() { }

	// RVA: 0x27EBE2C Offset: 0x27EBE2C VA: 0x27EBE2C Slot: 6
	public override CinemachineCore.Stage get_Stage() { }

	// RVA: 0x27EBE34 Offset: 0x27EBE34 VA: 0x27EBE34 Slot: 7
	public override void MutateCameraState(ref CameraState curState, float deltaTime) { }

	// RVA: 0x27EC738 Offset: 0x27EC738 VA: 0x27EC738 Slot: 9
	public override void OnTargetObjectWarped(Transform target, Vector3 positionDelta) { }

	// RVA: 0x27EBFFC Offset: 0x27EBFFC VA: 0x27EBFFC
	protected void InitPrevFrameStateInfo(ref CameraState curState, float deltaTime) { }

	// RVA: 0x27EC194 Offset: 0x27EC194 VA: 0x27EC194
	protected void TrackTarget(float deltaTime, Vector3 up, Vector3 desiredCameraOffset, out Vector3 outTargetPosition, out Quaternion outTargetOrient) { }

	// RVA: 0x27ECEB0 Offset: 0x27ECEB0 VA: 0x27ECEB0
	protected Vector3 get_Damping() { }

	// RVA: 0x27ECCEC Offset: 0x27ECCEC VA: 0x27ECCEC
	protected Vector3 get_AngularDamping() { }

	// RVA: 0x27ECF10 Offset: 0x27ECF10 VA: 0x27ECF10 Slot: 11
	public virtual Vector3 GetTargetCameraPosition(Vector3 worldUp) { }

	// RVA: 0x27EC85C Offset: 0x27EC85C VA: 0x27EC85C
	public Quaternion GetReferenceOrientation(Vector3 worldUp) { }

	// RVA: 0x27ED18C Offset: 0x27ED18C VA: 0x27ED18C
	public void .ctor() { }
}

// Namespace: 
[DocumentationSortingAttribute] // RVA: 0xE067D8 Offset: 0xE067D8 VA: 0xE067D8
