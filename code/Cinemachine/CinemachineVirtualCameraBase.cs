// namespace: Cinemachine
// kind: class
// source: dump.cs lines 359748-359918

public abstract class CinemachineVirtualCameraBase : MonoBehaviour, ICinemachineCamera // TypeDefIndex: 6247
{
	// Fields
	[HideInInspector] // RVA: 0xE0AD7C Offset: 0xE0AD7C VA: 0xE0AD7C
	[SerializeField] // RVA: 0xE0AD7C Offset: 0xE0AD7C VA: 0xE0AD7C
	[NoSaveDuringPlayAttribute] // RVA: 0xE0AD7C Offset: 0xE0AD7C VA: 0xE0AD7C
	public string[] m_ExcludedPropertiesInInspector; // 0x18
	[HideInInspector] // RVA: 0xE0ADC4 Offset: 0xE0ADC4 VA: 0xE0ADC4
	[SerializeField] // RVA: 0xE0ADC4 Offset: 0xE0ADC4 VA: 0xE0ADC4
	[NoSaveDuringPlayAttribute] // RVA: 0xE0ADC4 Offset: 0xE0ADC4 VA: 0xE0ADC4
	public CinemachineCore.Stage[] m_LockStageInInspector; // 0x20
	private int m_ValidatingStreamVersion; // 0x28
	private bool m_OnValidateCalled; // 0x2C
	[HideInInspector] // RVA: 0xE0AE0C Offset: 0xE0AE0C VA: 0xE0AE0C
	[SerializeField] // RVA: 0xE0AE0C Offset: 0xE0AE0C VA: 0xE0AE0C
	[NoSaveDuringPlayAttribute] // RVA: 0xE0AE0C Offset: 0xE0AE0C VA: 0xE0AE0C
	private int m_StreamingVersion; // 0x30
	[NoSaveDuringPlayAttribute] // RVA: 0xE0AE54 Offset: 0xE0AE54 VA: 0xE0AE54
	[TooltipAttribute] // RVA: 0xE0AE54 Offset: 0xE0AE54 VA: 0xE0AE54
	public int m_Priority; // 0x34
	[TooltipAttribute] // RVA: 0xE0AEA0 Offset: 0xE0AEA0 VA: 0xE0AEA0
	public CinemachineVirtualCameraBase.StandbyUpdateMode m_StandbyUpdate; // 0x38
	private List<CinemachineExtension> mExtensions; // 0x40
	[CompilerGeneratedAttribute] // RVA: 0xE0AED8 Offset: 0xE0AED8 VA: 0xE0AED8
	private bool <PreviousStateIsValid>k__BackingField; // 0x48
	private bool mSlaveStatusUpdated; // 0x49
	private CinemachineVirtualCameraBase m_parentVcam; // 0x50
	private int m_QueuePriority; // 0x58

	// Properties
	public int ValidatingStreamVersion { get; set; }
	public string Name { get; }
	public virtual string Description { get; }
	public int Priority { get; set; }
	public GameObject VirtualCameraGameObject { get; }
	public bool IsValid { get; }
	public abstract CameraState State { get; }
	public ICinemachineCamera ParentCamera { get; }
	public abstract Transform LookAt { get; set; }
	public abstract Transform Follow { get; set; }
	public virtual bool PreviousStateIsValid { get; set; }

	// Methods

	// RVA: 0x27EEB90 Offset: 0x27EEB90 VA: 0x27EEB90
	public int get_ValidatingStreamVersion() { }

	// RVA: 0x27F1370 Offset: 0x27F1370 VA: 0x27F1370
	private void set_ValidatingStreamVersion(int value) { }

	// RVA: 0x27F1378 Offset: 0x27F1378 VA: 0x27F1378 Slot: 21
	public virtual void AddExtension(CinemachineExtension extension) { }

	// RVA: 0x27F142C Offset: 0x27F142C VA: 0x27F142C Slot: 22
	public virtual void RemoveExtension(CinemachineExtension extension) { }

	// RVA: 0x27F071C Offset: 0x27F071C VA: 0x27F071C
	protected void InvokePostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState newState, float deltaTime) { }

	// RVA: 0x27F0E74 Offset: 0x27F0E74 VA: 0x27F0E74
	protected bool InvokeOnTransitionInExtensions(ICinemachineCamera fromCam, Vector3 worldUp, float deltaTime) { }

	// RVA: 0x27F14DC Offset: 0x27F14DC VA: 0x27F14DC Slot: 4
	public string get_Name() { }

	// RVA: 0x27F14E4 Offset: 0x27F14E4 VA: 0x27F14E4 Slot: 23
	public virtual string get_Description() { }

	// RVA: 0x27F152C Offset: 0x27F152C VA: 0x27F152C Slot: 6
	public int get_Priority() { }

	// RVA: 0x27F1534 Offset: 0x27F1534 VA: 0x27F1534 Slot: 7
	public void set_Priority(int value) { }

	// RVA: 0x27EE4FC Offset: 0x27EE4FC VA: 0x27EE4FC
	protected void ApplyPositionBlendMethod(ref CameraState state, CinemachineVirtualCameraBase.BlendHint hint) { }

	// RVA: 0x27F153C Offset: 0x27F153C VA: 0x27F153C Slot: 13
	public GameObject get_VirtualCameraGameObject() { }

	// RVA: 0x27F15C8 Offset: 0x27F15C8 VA: 0x27F15C8 Slot: 14
	public bool get_IsValid() { }

	// RVA: -1 Offset: -1 Slot: 24
	public abstract CameraState get_State();

	// RVA: 0x27F14A0 Offset: 0x27F14A0 VA: 0x27F14A0 Slot: 15
	public ICinemachineCamera get_ParentCamera() { }

	// RVA: 0x27F1700 Offset: 0x27F1700 VA: 0x27F1700 Slot: 25
	public virtual bool IsLiveChild(ICinemachineCamera vcam, bool dominantChildOnly = False) { }

	// RVA: -1 Offset: -1 Slot: 26
	public abstract Transform get_LookAt();

	// RVA: -1 Offset: -1 Slot: 27
	public abstract void set_LookAt(Transform value);

	// RVA: -1 Offset: -1 Slot: 28
	public abstract Transform get_Follow();

	// RVA: -1 Offset: -1 Slot: 29
	public abstract void set_Follow(Transform value);

	[CompilerGeneratedAttribute] // RVA: 0xE0D038 Offset: 0xE0D038 VA: 0xE0D038
	// RVA: 0x27F1708 Offset: 0x27F1708 VA: 0x27F1708 Slot: 30
	public virtual bool get_PreviousStateIsValid() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0D048 Offset: 0xE0D048 VA: 0xE0D048
	// RVA: 0x27F1710 Offset: 0x27F1710 VA: 0x27F1710 Slot: 31
	public virtual void set_PreviousStateIsValid(bool value) { }

	// RVA: 0x27F0FDC Offset: 0x27F0FDC VA: 0x27F0FDC Slot: 17
	public void UpdateCameraState(Vector3 worldUp, float deltaTime) { }

	// RVA: -1 Offset: -1 Slot: 32
	public abstract void InternalUpdateCameraState(Vector3 worldUp, float deltaTime);

	// RVA: 0x27F0E1C Offset: 0x27F0E1C VA: 0x27F0E1C Slot: 33
	public virtual void OnTransitionFromCamera(ICinemachineCamera fromCam, Vector3 worldUp, float deltaTime) { }

	// RVA: 0x27EEF9C Offset: 0x27EEF9C VA: 0x27EEF9C Slot: 34
	protected virtual void OnDestroy() { }

	// RVA: 0x27F171C Offset: 0x27F171C VA: 0x27F171C Slot: 35
	protected virtual void OnTransformParentChanged() { }

	// RVA: 0x27F18C0 Offset: 0x27F18C0 VA: 0x27F18C0 Slot: 36
	protected virtual void Start() { }

	// RVA: 0x27EF04C Offset: 0x27EF04C VA: 0x27EF04C Slot: 37
	protected virtual void OnValidate() { }

	// RVA: 0x27EE730 Offset: 0x27EE730 VA: 0x27EE730 Slot: 38
	protected virtual void OnEnable() { }

	// RVA: 0x27F18C4 Offset: 0x27F18C4 VA: 0x27F18C4 Slot: 39
	protected virtual void OnDisable() { }

	// RVA: 0x27F1944 Offset: 0x27F1944 VA: 0x27F1944 Slot: 40
	protected virtual void Update() { }

	// RVA: 0x27F1640 Offset: 0x27F1640 VA: 0x27F1640
	private void UpdateSlaveStatus() { }

	// RVA: 0x27EDD10 Offset: 0x27EDD10 VA: 0x27EDD10
	protected Transform ResolveLookAt(Transform localLookAt) { }

	// RVA: 0x27EDE3C Offset: 0x27EDE3C VA: 0x27EDE3C
	protected Transform ResolveFollow(Transform localFollow) { }

	// RVA: 0x27F17BC Offset: 0x27F17BC VA: 0x27F17BC
	private void UpdateVcamPoolStatus() { }

	// RVA: 0x27EDCF4 Offset: 0x27EDCF4 VA: 0x27EDCF4
	public void MoveToTopOfPrioritySubqueue() { }

	// RVA: 0x27F0AC4 Offset: 0x27F0AC4 VA: 0x27F0AC4 Slot: 41
	public virtual void OnTargetObjectWarped(Transform target, Vector3 positionDelta) { }

	// RVA: 0x27F195C Offset: 0x27F195C VA: 0x27F195C
	protected CinemachineBlend CreateBlend(ICinemachineCamera camA, ICinemachineCamera camB, CinemachineBlendDefinition blendDef, CinemachineBlend activeBlend) { }

	// RVA: 0x27EE960 Offset: 0x27EE960 VA: 0x27EE960
	protected CameraState PullStateFromVirtualCamera(Vector3 worldUp, ref LensSettings lens) { }

	// RVA: 0x27F1158 Offset: 0x27F1158 VA: 0x27F1158
	protected void .ctor() { }
}

// Namespace: 
