// namespace: Cinemachine
// kind: class
// source: dump.cs lines 355299-355440

public class CinemachineBrain : MonoBehaviour // TypeDefIndex: 6136
{
	// Fields
	[TooltipAttribute] // RVA: 0xE06AC8 Offset: 0xE06AC8 VA: 0xE06AC8
	public bool m_ShowDebugText; // 0x18
	[TooltipAttribute] // RVA: 0xE06B00 Offset: 0xE06B00 VA: 0xE06B00
	public bool m_ShowCameraFrustum; // 0x19
	[TooltipAttribute] // RVA: 0xE06B38 Offset: 0xE06B38 VA: 0xE06B38
	public bool m_IgnoreTimeScale; // 0x1A
	[TooltipAttribute] // RVA: 0xE06B70 Offset: 0xE06B70 VA: 0xE06B70
	public Transform m_WorldUpOverride; // 0x20
	[TooltipAttribute] // RVA: 0xE06BA8 Offset: 0xE06BA8 VA: 0xE06BA8
	public CinemachineBrain.UpdateMethod m_UpdateMethod; // 0x28
	[TooltipAttribute] // RVA: 0xE06BE0 Offset: 0xE06BE0 VA: 0xE06BE0
	public CinemachineBrain.BrainUpdateMethod m_BlendUpdateMethod; // 0x2C
	[CinemachineBlendDefinitionPropertyAttribute] // RVA: 0xE06C18 Offset: 0xE06C18 VA: 0xE06C18
	[TooltipAttribute] // RVA: 0xE06C18 Offset: 0xE06C18 VA: 0xE06C18
	public CinemachineBlendDefinition m_DefaultBlend; // 0x30
	[TooltipAttribute] // RVA: 0xE06C64 Offset: 0xE06C64 VA: 0xE06C64
	public CinemachineBlenderSettings m_CustomBlends; // 0x40
	private Camera m_OutputCamera; // 0x48
	[TooltipAttribute] // RVA: 0xE06C9C Offset: 0xE06C9C VA: 0xE06C9C
	public CinemachineBrain.BrainEvent m_CameraCutEvent; // 0x50
	[TooltipAttribute] // RVA: 0xE06CD4 Offset: 0xE06CD4 VA: 0xE06CD4
	public CinemachineBrain.VcamActivatedEvent m_CameraActivatedEvent; // 0x58
	private static ICinemachineCamera mSoloCamera; // 0x0
	private Coroutine mPhysicsCoroutine; // 0x60
	private WaitForFixedUpdate mWaitForFixedUpdate; // 0x68
	private List<CinemachineBrain.BrainFrame> mFrameStack; // 0x70
	private int mNextFrameId; // 0x78
	private CinemachineBlend mCurrentLiveCameras; // 0x80
	private ICinemachineCamera mActiveCameraPreviousFrame; // 0x88
	[CompilerGeneratedAttribute] // RVA: 0xE06D0C Offset: 0xE06D0C VA: 0xE06D0C
	private CameraState <CurrentCameraState>k__BackingField; // 0x90

	// Properties
	public Camera OutputCamera { get; }
	public static ICinemachineCamera SoloCamera { get; set; }
	public Vector3 DefaultWorldUp { get; }
	public ICinemachineCamera ActiveVirtualCamera { get; }
	public bool IsBlending { get; }
	public CinemachineBlend ActiveBlend { get; }
	public CameraState CurrentCameraState { get; set; }

	// Methods

	// RVA: 0x2282C3C Offset: 0x2282C3C VA: 0x2282C3C
	public Camera get_OutputCamera() { }

	// RVA: 0x2282CDC Offset: 0x2282CDC VA: 0x2282CDC
	public static ICinemachineCamera get_SoloCamera() { }

	// RVA: 0x2282D2C Offset: 0x2282D2C VA: 0x2282D2C
	public static void set_SoloCamera(ICinemachineCamera value) { }

	// RVA: 0x2282F7C Offset: 0x2282F7C VA: 0x2282F7C
	public static Color GetSoloGUIColor() { }

	// RVA: 0x2282FF8 Offset: 0x2282FF8 VA: 0x2282FF8
	public Vector3 get_DefaultWorldUp() { }

	// RVA: 0x22830BC Offset: 0x22830BC VA: 0x22830BC
	private void OnEnable() { }

	// RVA: 0x2283420 Offset: 0x2283420 VA: 0x2283420
	private void OnDisable() { }

	// RVA: 0x22835A4 Offset: 0x22835A4 VA: 0x22835A4
	private void Start() { }

	// RVA: 0x2283800 Offset: 0x2283800 VA: 0x2283800
	private void OnGuiHandler() { }

	[IteratorStateMachineAttribute] // RVA: 0xE0C914 Offset: 0xE0C914 VA: 0xE0C914
	// RVA: 0x22833B0 Offset: 0x22833B0 VA: 0x22833B0
	private IEnumerator AfterPhysics() { }

	// RVA: 0x2283CC8 Offset: 0x2283CC8 VA: 0x2283CC8
	private void LateUpdate() { }

	// RVA: 0x2283EEC Offset: 0x2283EEC VA: 0x2283EEC
	private float GetEffectiveDeltaTime(bool fixedDelta) { }

	// RVA: 0x22835B0 Offset: 0x22835B0 VA: 0x22835B0
	private void UpdateVirtualCameras(CinemachineCore.UpdateFilter updateFilter, float deltaTime) { }

	// RVA: 0x2283C34 Offset: 0x2283C34 VA: 0x2283C34
	public ICinemachineCamera get_ActiveVirtualCamera() { }

	// RVA: 0x2285020 Offset: 0x2285020 VA: 0x2285020
	private static ICinemachineCamera DeepCamBFromBlend(CinemachineBlend blend) { }

	// RVA: 0x2283B8C Offset: 0x2283B8C VA: 0x2283B8C
	public bool get_IsBlending() { }

	// RVA: 0x2283BA8 Offset: 0x2283BA8 VA: 0x2283BA8
	public CinemachineBlend get_ActiveBlend() { }

	// RVA: 0x2285134 Offset: 0x2285134 VA: 0x2285134
	private int GetBrainFrame(int withId) { }

	// RVA: 0x2285230 Offset: 0x2285230 VA: 0x2285230
	internal int SetCameraOverride(int overrideId, ICinemachineCamera camA, ICinemachineCamera camB, float weightB, float deltaTime) { }

	// RVA: 0x2285358 Offset: 0x2285358 VA: 0x2285358
	internal void ReleaseCameraOverride(int overrideId) { }

	// RVA: 0x22847E4 Offset: 0x22847E4 VA: 0x22847E4
	private void ProcessActiveCamera(float deltaTime) { }

	// RVA: 0x22840E8 Offset: 0x22840E8 VA: 0x22840E8
	private void UpdateFrame0(float deltaTime) { }

	// RVA: 0x2284424 Offset: 0x2284424 VA: 0x2284424
	private void UpdateCurrentLiveCameras() { }

	// RVA: 0x2285A28 Offset: 0x2285A28 VA: 0x2285A28
	public bool IsLive(ICinemachineCamera vcam, bool dominantChildOnly = False) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0C978 Offset: 0xE0C978 VA: 0xE0C978
	// RVA: 0x2285CA0 Offset: 0x2285CA0 VA: 0x2285CA0
	public CameraState get_CurrentCameraState() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0C988 Offset: 0xE0C988 VA: 0xE0C988
	// RVA: 0x2285CB0 Offset: 0x2285CB0 VA: 0x2285CB0
	private void set_CurrentCameraState(CameraState value) { }

	// RVA: 0x2285624 Offset: 0x2285624 VA: 0x2285624
	private ICinemachineCamera TopCameraFromPriorityQueue() { }

	// RVA: 0x22857E0 Offset: 0x22857E0 VA: 0x22857E0
	private CinemachineBlendDefinition LookupBlend(ICinemachineCamera fromKey, ICinemachineCamera toKey) { }

	// RVA: 0x2285420 Offset: 0x2285420 VA: 0x2285420
	private void PushStateToUnityCamera(CameraState state) { }

	// RVA: 0x228620C Offset: 0x228620C VA: 0x228620C
	public void .ctor() { }
}

// Namespace: 
[DocumentationSortingAttribute] // RVA: 0xE06694 Offset: 0xE06694 VA: 0xE06694
