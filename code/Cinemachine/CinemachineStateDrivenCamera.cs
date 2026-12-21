// namespace: Cinemachine
// kind: class
// source: dump.cs lines 356631-356783

public class CinemachineStateDrivenCamera : CinemachineVirtualCameraBase // TypeDefIndex: 6168
{
	// Fields
	[TooltipAttribute] // RVA: 0xE0805C Offset: 0xE0805C VA: 0xE0805C
	[NoSaveDuringPlayAttribute] // RVA: 0xE0805C Offset: 0xE0805C VA: 0xE0805C
	public Transform m_LookAt; // 0x60
	[TooltipAttribute] // RVA: 0xE080A8 Offset: 0xE080A8 VA: 0xE080A8
	[NoSaveDuringPlayAttribute] // RVA: 0xE080A8 Offset: 0xE080A8 VA: 0xE080A8
	public Transform m_Follow; // 0x68
	[SpaceAttribute] // RVA: 0xE080F4 Offset: 0xE080F4 VA: 0xE080F4
	[TooltipAttribute] // RVA: 0xE080F4 Offset: 0xE080F4 VA: 0xE080F4
	[NoSaveDuringPlayAttribute] // RVA: 0xE080F4 Offset: 0xE080F4 VA: 0xE080F4
	public Animator m_AnimatedTarget; // 0x70
	[TooltipAttribute] // RVA: 0xE08150 Offset: 0xE08150 VA: 0xE08150
	[NoSaveDuringPlayAttribute] // RVA: 0xE08150 Offset: 0xE08150 VA: 0xE08150
	public int m_LayerIndex; // 0x78
	[TooltipAttribute] // RVA: 0xE0819C Offset: 0xE0819C VA: 0xE0819C
	public bool m_ShowDebugText; // 0x7C
	[SerializeField] // RVA: 0xE081D4 Offset: 0xE081D4 VA: 0xE081D4
	[HideInInspector] // RVA: 0xE081D4 Offset: 0xE081D4 VA: 0xE081D4
	[NoSaveDuringPlayAttribute] // RVA: 0xE081D4 Offset: 0xE081D4 VA: 0xE081D4
	internal CinemachineVirtualCameraBase[] m_ChildCameras; // 0x80
	[TooltipAttribute] // RVA: 0xE0821C Offset: 0xE0821C VA: 0xE0821C
	public CinemachineStateDrivenCamera.Instruction[] m_Instructions; // 0x88
	[CinemachineBlendDefinitionPropertyAttribute] // RVA: 0xE08254 Offset: 0xE08254 VA: 0xE08254
	[TooltipAttribute] // RVA: 0xE08254 Offset: 0xE08254 VA: 0xE08254
	public CinemachineBlendDefinition m_DefaultBlend; // 0x90
	[TooltipAttribute] // RVA: 0xE082A0 Offset: 0xE082A0 VA: 0xE082A0
	public CinemachineBlenderSettings m_CustomBlends; // 0xA0
	[HideInInspector] // RVA: 0xE082D8 Offset: 0xE082D8 VA: 0xE082D8
	[SerializeField] // RVA: 0xE082D8 Offset: 0xE082D8 VA: 0xE082D8
	internal CinemachineStateDrivenCamera.ParentHash[] m_ParentHash; // 0xA8
	[CompilerGeneratedAttribute] // RVA: 0xE08310 Offset: 0xE08310 VA: 0xE08310
	private ICinemachineCamera <LiveChild>k__BackingField; // 0xB0
	[CompilerGeneratedAttribute] // RVA: 0xE08320 Offset: 0xE08320 VA: 0xE08320
	private ICinemachineCamera <TransitioningFrom>k__BackingField; // 0xB8
	private CameraState m_State; // 0xC0
	private Dictionary<AnimationClip, List<CinemachineStateDrivenCamera.HashPair>> mHashCache; // 0x1A0
	private float mActivationTime; // 0x1A8
	private CinemachineStateDrivenCamera.Instruction mActiveInstruction; // 0x1B0
	private float mPendingActivationTime; // 0x1C8
	private CinemachineStateDrivenCamera.Instruction mPendingInstruction; // 0x1D0
	private CinemachineBlend mActiveBlend; // 0x1E8
	private Dictionary<int, int> mInstructionDictionary; // 0x1F0
	private Dictionary<int, int> mStateParentLookup; // 0x1F8
	private List<AnimatorClipInfo> m_clipInfoList; // 0x200

	// Properties
	public override string Description { get; }
	public ICinemachineCamera LiveChild { get; set; }
	public override CameraState State { get; }
	public override Transform LookAt { get; set; }
	public override Transform Follow { get; set; }
	private ICinemachineCamera TransitioningFrom { get; set; }
	public CinemachineVirtualCameraBase[] ChildCameras { get; }
	public bool IsBlending { get; }

	// Methods

	// RVA: 0x1E9A2DC Offset: 0x1E9A2DC VA: 0x1E9A2DC Slot: 23
	public override string get_Description() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CA78 Offset: 0xE0CA78 VA: 0xE0CA78
	// RVA: 0x1E9A428 Offset: 0x1E9A428 VA: 0x1E9A428
	public void set_LiveChild(ICinemachineCamera value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CA88 Offset: 0xE0CA88 VA: 0xE0CA88
	// RVA: 0x1E9A430 Offset: 0x1E9A430 VA: 0x1E9A430
	public ICinemachineCamera get_LiveChild() { }

	// RVA: 0x1E9A438 Offset: 0x1E9A438 VA: 0x1E9A438 Slot: 25
	public override bool IsLiveChild(ICinemachineCamera vcam, bool dominantChildOnly = False) { }

	// RVA: 0x1E9A460 Offset: 0x1E9A460 VA: 0x1E9A460 Slot: 24
	public override CameraState get_State() { }

	// RVA: 0x1E9A470 Offset: 0x1E9A470 VA: 0x1E9A470 Slot: 26
	public override Transform get_LookAt() { }

	// RVA: 0x1E9A47C Offset: 0x1E9A47C VA: 0x1E9A47C Slot: 27
	public override void set_LookAt(Transform value) { }

	// RVA: 0x1E9A484 Offset: 0x1E9A484 VA: 0x1E9A484 Slot: 28
	public override Transform get_Follow() { }

	// RVA: 0x1E9A490 Offset: 0x1E9A490 VA: 0x1E9A490 Slot: 29
	public override void set_Follow(Transform value) { }

	// RVA: 0x1E9A498 Offset: 0x1E9A498 VA: 0x1E9A498 Slot: 41
	public override void OnTargetObjectWarped(Transform target, Vector3 positionDelta) { }

	// RVA: 0x1E9A720 Offset: 0x1E9A720 VA: 0x1E9A720 Slot: 33
	public override void OnTransitionFromCamera(ICinemachineCamera fromCam, Vector3 worldUp, float deltaTime) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CA98 Offset: 0xE0CA98 VA: 0xE0CA98
	// RVA: 0x1E9A7AC Offset: 0x1E9A7AC VA: 0x1E9A7AC
	private ICinemachineCamera get_TransitioningFrom() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CAA8 Offset: 0xE0CAA8 VA: 0xE0CAA8
	// RVA: 0x1E9A7B4 Offset: 0x1E9A7B4 VA: 0x1E9A7B4
	private void set_TransitioningFrom(ICinemachineCamera value) { }

	// RVA: 0x1E9A7BC Offset: 0x1E9A7BC VA: 0x1E9A7BC Slot: 32
	public override void InternalUpdateCameraState(Vector3 worldUp, float deltaTime) { }

	// RVA: 0x1E9B358 Offset: 0x1E9B358 VA: 0x1E9B358 Slot: 38
	protected override void OnEnable() { }

	// RVA: 0x1E9B494 Offset: 0x1E9B494 VA: 0x1E9B494 Slot: 39
	protected override void OnDisable() { }

	// RVA: 0x1E9B564 Offset: 0x1E9B564 VA: 0x1E9B564
	public void OnTransformChildrenChanged() { }

	// RVA: 0x1E9B570 Offset: 0x1E9B570 VA: 0x1E9B570
	private void OnGuiHandler() { }

	// RVA: 0x1E9B708 Offset: 0x1E9B708 VA: 0x1E9B708
	public CinemachineVirtualCameraBase[] get_ChildCameras() { }

	// RVA: 0x1E9B72C Offset: 0x1E9B72C VA: 0x1E9B72C
	public bool get_IsBlending() { }

	// RVA: 0x1E9B73C Offset: 0x1E9B73C VA: 0x1E9B73C
	public static int CreateFakeHash(int parentHash, AnimationClip clip) { }

	// RVA: 0x1E9B7D0 Offset: 0x1E9B7D0 VA: 0x1E9B7D0
	private int LookupFakeHash(int parentHash, AnimationClip clip) { }

	// RVA: 0x1E9B488 Offset: 0x1E9B488 VA: 0x1E9B488
	private void InvalidateListOfChildren() { }

	// RVA: 0x1E9A564 Offset: 0x1E9A564 VA: 0x1E9A564
	private void UpdateListOfChildren() { }

	// RVA: 0x1E9B984 Offset: 0x1E9B984 VA: 0x1E9B984
	internal void ValidateInstructions() { }

	// RVA: 0x1E9AC00 Offset: 0x1E9AC00 VA: 0x1E9AC00
	private CinemachineVirtualCameraBase ChooseCurrentCamera() { }

	// RVA: 0x1E9BBE4 Offset: 0x1E9BBE4 VA: 0x1E9BBE4
	private int GetClipHash(int hash, List<AnimatorClipInfo> clips) { }

	// RVA: 0x1E9B108 Offset: 0x1E9B108 VA: 0x1E9B108
	private CinemachineBlendDefinition LookupBlend(ICinemachineCamera fromKey, ICinemachineCamera toKey) { }

	// RVA: 0x1E9BD70 Offset: 0x1E9BD70 VA: 0x1E9BD70
	public void .ctor() { }
}

// Namespace: 
[Serializable]
