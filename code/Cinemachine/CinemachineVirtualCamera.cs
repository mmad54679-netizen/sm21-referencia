// namespace: Cinemachine
// kind: class
// source: dump.cs lines 357095-357248

public class CinemachineVirtualCamera : CinemachineVirtualCameraBase // TypeDefIndex: 6181
{
	// Fields
	[TooltipAttribute] // RVA: 0xE086D4 Offset: 0xE086D4 VA: 0xE086D4
	[NoSaveDuringPlayAttribute] // RVA: 0xE086D4 Offset: 0xE086D4 VA: 0xE086D4
	public Transform m_LookAt; // 0x60
	[TooltipAttribute] // RVA: 0xE08720 Offset: 0xE08720 VA: 0xE08720
	[NoSaveDuringPlayAttribute] // RVA: 0xE08720 Offset: 0xE08720 VA: 0xE08720
	public Transform m_Follow; // 0x68
	[FormerlySerializedAsAttribute] // RVA: 0xE0876C Offset: 0xE0876C VA: 0xE0876C
	[TooltipAttribute] // RVA: 0xE0876C Offset: 0xE0876C VA: 0xE0876C
	[LensSettingsPropertyAttribute] // RVA: 0xE0876C Offset: 0xE0876C VA: 0xE0876C
	public LensSettings m_Lens; // 0x70
	public CinemachineVirtualCameraBase.TransitionParams m_Transitions; // 0xA0
	[SerializeField] // RVA: 0xE087DC Offset: 0xE087DC VA: 0xE087DC
	[HideInInspector] // RVA: 0xE087DC Offset: 0xE087DC VA: 0xE087DC
	[FormerlySerializedAsAttribute] // RVA: 0xE087DC Offset: 0xE087DC VA: 0xE087DC
	[FormerlySerializedAsAttribute] // RVA: 0xE087DC Offset: 0xE087DC VA: 0xE087DC
	private CinemachineVirtualCameraBase.BlendHint m_LegacyBlendHint; // 0xB0
	public const string PipelineName = "cm";
	public static CinemachineVirtualCamera.CreatePipelineDelegate CreatePipelineOverride; // 0x0
	public static CinemachineVirtualCamera.DestroyPipelineDelegate DestroyPipelineOverride; // 0x8
	[CompilerGeneratedAttribute] // RVA: 0xE0885C Offset: 0xE0885C VA: 0xE0885C
	private bool <UserIsDragging>k__BackingField; // 0xB4
	private CameraState m_State; // 0xB8
	private CinemachineComponentBase[] m_ComponentPipeline; // 0x198
	[SerializeField] // RVA: 0xE0886C Offset: 0xE0886C VA: 0xE0886C
	[HideInInspector] // RVA: 0xE0886C Offset: 0xE0886C VA: 0xE0886C
	private Transform m_ComponentOwner; // 0x1A0
	private Transform mCachedLookAtTarget; // 0x1A8
	private CinemachineVirtualCameraBase mCachedLookAtTargetVcam; // 0x1B0

	// Properties
	public override CameraState State { get; }
	public override Transform LookAt { get; set; }
	public override Transform Follow { get; set; }
	public bool UserIsDragging { get; set; }

	// Methods

	// RVA: 0x27EDCF8 Offset: 0x27EDCF8 VA: 0x27EDCF8 Slot: 24
	public override CameraState get_State() { }

	// RVA: 0x27EDD08 Offset: 0x27EDD08 VA: 0x27EDD08 Slot: 26
	public override Transform get_LookAt() { }

	// RVA: 0x27EDE2C Offset: 0x27EDE2C VA: 0x27EDE2C Slot: 27
	public override void set_LookAt(Transform value) { }

	// RVA: 0x27EDE34 Offset: 0x27EDE34 VA: 0x27EDE34 Slot: 28
	public override Transform get_Follow() { }

	// RVA: 0x27EDF58 Offset: 0x27EDF58 VA: 0x27EDF58 Slot: 29
	public override void set_Follow(Transform value) { }

	// RVA: 0x27EDF60 Offset: 0x27EDF60 VA: 0x27EDF60 Slot: 32
	public override void InternalUpdateCameraState(Vector3 worldUp, float deltaTime) { }

	// RVA: 0x27EE524 Offset: 0x27EE524 VA: 0x27EE524 Slot: 38
	protected override void OnEnable() { }

	// RVA: 0x27EECAC Offset: 0x27EECAC VA: 0x27EECAC Slot: 34
	protected override void OnDestroy() { }

	// RVA: 0x27EF014 Offset: 0x27EF014 VA: 0x27EF014 Slot: 37
	protected override void OnValidate() { }

	// RVA: 0x27EF1A8 Offset: 0x27EF1A8 VA: 0x27EF1A8
	private void OnTransformChildrenChanged() { }

	// RVA: 0x27EF1B0 Offset: 0x27EF1B0 VA: 0x27EF1B0
	private void Reset() { }

	// RVA: 0x27EF1B4 Offset: 0x27EF1B4 VA: 0x27EF1B4
	private void DestroyPipeline() { }

	// RVA: 0x27EF9DC Offset: 0x27EF9DC VA: 0x27EF9DC
	private Transform CreatePipeline(CinemachineVirtualCamera copyFrom) { }

	// RVA: 0x27EEB88 Offset: 0x27EEB88 VA: 0x27EEB88
	public void InvalidateComponentPipeline() { }

	// RVA: 0x27EFF80 Offset: 0x27EFF80 VA: 0x27EFF80
	public Transform GetComponentOwner() { }

	// RVA: 0x27EFB44 Offset: 0x27EFB44 VA: 0x27EFB44
	public CinemachineComponentBase[] GetComponentPipeline() { }

	// RVA: 0x27EEC0C Offset: 0x27EEC0C VA: 0x27EEC0C
	public CinemachineComponentBase GetCinemachineComponent(CinemachineCore.Stage stage) { }

	// RVA: -1 Offset: -1
	public T GetCinemachineComponent<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193DF44 Offset: 0x193DF44 VA: 0x193DF44
	|-CinemachineVirtualCamera.GetCinemachineComponent<CinemachineComposer>
	|-CinemachineVirtualCamera.GetCinemachineComponent<CinemachineOrbitalTransposer>
	|-CinemachineVirtualCamera.GetCinemachineComponent<object>
	*/

	// RVA: -1 Offset: -1
	public T AddCinemachineComponent<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193DDA4 Offset: 0x193DDA4 VA: 0x193DDA4
	|-CinemachineVirtualCamera.AddCinemachineComponent<CinemachineHardLockToTarget>
	|-CinemachineVirtualCamera.AddCinemachineComponent<CinemachineHardLookAt>
	|-CinemachineVirtualCamera.AddCinemachineComponent<CinemachineOrbitalTransposer>
	|-CinemachineVirtualCamera.AddCinemachineComponent<object>
	*/

	// RVA: -1 Offset: -1
	public void DestroyCinemachineComponent<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1925130 Offset: 0x1925130 VA: 0x1925130
	|-CinemachineVirtualCamera.DestroyCinemachineComponent<object>
	*/

	[CompilerGeneratedAttribute] // RVA: 0xE0CAE8 Offset: 0xE0CAE8 VA: 0xE0CAE8
	// RVA: 0x27F0598 Offset: 0x27F0598 VA: 0x27F0598
	public bool get_UserIsDragging() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CAF8 Offset: 0xE0CAF8 VA: 0xE0CAF8
	// RVA: 0x27F05A0 Offset: 0x27F05A0 VA: 0x27F05A0
	public void set_UserIsDragging(bool value) { }

	// RVA: 0x27EFFA4 Offset: 0x27EFFA4 VA: 0x27EFFA4
	private void UpdateComponentPipeline() { }

	// RVA: 0x27F05AC Offset: 0x27F05AC VA: 0x27F05AC
	internal static void SetFlagsForHiddenChild(GameObject child) { }

	// RVA: 0x27EE160 Offset: 0x27EE160 VA: 0x27EE160
	private CameraState CalculateNewState(Vector3 worldUp, float deltaTime) { }

	// RVA: 0x27F0684 Offset: 0x27F0684 VA: 0x27F0684
	private CinemachineCore.Stage AdvancePipelineStage(ref CameraState state, float deltaTime, CinemachineCore.Stage curStage, int maxStage, bool hasAim) { }

	// RVA: 0x27F08E0 Offset: 0x27F08E0 VA: 0x27F08E0
	internal void SetStateRawPosition(Vector3 pos) { }

	// RVA: 0x27F08EC Offset: 0x27F08EC VA: 0x27F08EC Slot: 41
	public override void OnTargetObjectWarped(Transform target, Vector3 positionDelta) { }

	// RVA: 0x27F0B90 Offset: 0x27F0B90 VA: 0x27F0B90 Slot: 33
	public override void OnTransitionFromCamera(ICinemachineCamera fromCam, Vector3 worldUp, float deltaTime) { }

	// RVA: 0x27F1084 Offset: 0x27F1084 VA: 0x27F1084
	public void .ctor() { }
}

// Namespace: 
