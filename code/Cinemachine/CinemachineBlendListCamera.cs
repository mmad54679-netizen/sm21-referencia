// namespace: Cinemachine
// kind: class
// source: dump.cs lines 355159-355280

public class CinemachineBlendListCamera : CinemachineVirtualCameraBase // TypeDefIndex: 6134
{
	// Fields
	[TooltipAttribute] // RVA: 0xE06920 Offset: 0xE06920 VA: 0xE06920
	[NoSaveDuringPlayAttribute] // RVA: 0xE06920 Offset: 0xE06920 VA: 0xE06920
	public Transform m_LookAt; // 0x60
	[TooltipAttribute] // RVA: 0xE0696C Offset: 0xE0696C VA: 0xE0696C
	[NoSaveDuringPlayAttribute] // RVA: 0xE0696C Offset: 0xE0696C VA: 0xE0696C
	public Transform m_Follow; // 0x68
	[TooltipAttribute] // RVA: 0xE069B8 Offset: 0xE069B8 VA: 0xE069B8
	public bool m_ShowDebugText; // 0x70
	[TooltipAttribute] // RVA: 0xE069F0 Offset: 0xE069F0 VA: 0xE069F0
	public bool m_Loop; // 0x71
	[SerializeField] // RVA: 0xE06A28 Offset: 0xE06A28 VA: 0xE06A28
	[HideInInspector] // RVA: 0xE06A28 Offset: 0xE06A28 VA: 0xE06A28
	[NoSaveDuringPlayAttribute] // RVA: 0xE06A28 Offset: 0xE06A28 VA: 0xE06A28
	internal CinemachineVirtualCameraBase[] m_ChildCameras; // 0x78
	[TooltipAttribute] // RVA: 0xE06A70 Offset: 0xE06A70 VA: 0xE06A70
	public CinemachineBlendListCamera.Instruction[] m_Instructions; // 0x80
	[CompilerGeneratedAttribute] // RVA: 0xE06AA8 Offset: 0xE06AA8 VA: 0xE06AA8
	private ICinemachineCamera <LiveChild>k__BackingField; // 0x88
	[CompilerGeneratedAttribute] // RVA: 0xE06AB8 Offset: 0xE06AB8 VA: 0xE06AB8
	private ICinemachineCamera <TransitioningFrom>k__BackingField; // 0x90
	private CameraState m_State; // 0x98
	private float mActivationTime; // 0x178
	private int mCurrentInstruction; // 0x17C
	private CinemachineBlend mActiveBlend; // 0x180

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

	// RVA: 0x22815E8 Offset: 0x22815E8 VA: 0x22815E8 Slot: 23
	public override string get_Description() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0C8D4 Offset: 0xE0C8D4 VA: 0xE0C8D4
	// RVA: 0x2281730 Offset: 0x2281730 VA: 0x2281730
	public void set_LiveChild(ICinemachineCamera value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0C8E4 Offset: 0xE0C8E4 VA: 0xE0C8E4
	// RVA: 0x2281738 Offset: 0x2281738 VA: 0x2281738
	public ICinemachineCamera get_LiveChild() { }

	// RVA: 0x2281740 Offset: 0x2281740 VA: 0x2281740 Slot: 25
	public override bool IsLiveChild(ICinemachineCamera vcam, bool dominantChildOnly = False) { }

	// RVA: 0x2281764 Offset: 0x2281764 VA: 0x2281764 Slot: 24
	public override CameraState get_State() { }

	// RVA: 0x2281774 Offset: 0x2281774 VA: 0x2281774 Slot: 26
	public override Transform get_LookAt() { }

	// RVA: 0x2281780 Offset: 0x2281780 VA: 0x2281780 Slot: 27
	public override void set_LookAt(Transform value) { }

	// RVA: 0x2281788 Offset: 0x2281788 VA: 0x2281788 Slot: 28
	public override Transform get_Follow() { }

	// RVA: 0x2281794 Offset: 0x2281794 VA: 0x2281794 Slot: 29
	public override void set_Follow(Transform value) { }

	// RVA: 0x228179C Offset: 0x228179C VA: 0x228179C Slot: 41
	public override void OnTargetObjectWarped(Transform target, Vector3 positionDelta) { }

	// RVA: 0x2281A14 Offset: 0x2281A14 VA: 0x2281A14 Slot: 33
	public override void OnTransitionFromCamera(ICinemachineCamera fromCam, Vector3 worldUp, float deltaTime) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0C8F4 Offset: 0xE0C8F4 VA: 0xE0C8F4
	// RVA: 0x2281AB4 Offset: 0x2281AB4 VA: 0x2281AB4
	private ICinemachineCamera get_TransitioningFrom() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0C904 Offset: 0xE0C904 VA: 0xE0C904
	// RVA: 0x2281ABC Offset: 0x2281ABC VA: 0x2281ABC
	private void set_TransitioningFrom(ICinemachineCamera value) { }

	// RVA: 0x2281AC4 Offset: 0x2281AC4 VA: 0x2281AC4 Slot: 32
	public override void InternalUpdateCameraState(Vector3 worldUp, float deltaTime) { }

	// RVA: 0x2282424 Offset: 0x2282424 VA: 0x2282424 Slot: 38
	protected override void OnEnable() { }

	// RVA: 0x2282560 Offset: 0x2282560 VA: 0x2282560 Slot: 39
	protected override void OnDisable() { }

	// RVA: 0x2282630 Offset: 0x2282630 VA: 0x2282630
	private void OnTransformChildrenChanged() { }

	// RVA: 0x228263C Offset: 0x228263C VA: 0x228263C
	private void OnGuiHandler() { }

	// RVA: 0x22827D4 Offset: 0x22827D4 VA: 0x22827D4
	public CinemachineVirtualCameraBase[] get_ChildCameras() { }

	// RVA: 0x22827F8 Offset: 0x22827F8 VA: 0x22827F8
	public bool get_IsBlending() { }

	// RVA: 0x2282554 Offset: 0x2282554 VA: 0x2282554
	private void InvalidateListOfChildren() { }

	// RVA: 0x2281868 Offset: 0x2281868 VA: 0x2281868
	private void UpdateListOfChildren() { }

	// RVA: 0x2282808 Offset: 0x2282808 VA: 0x2282808
	internal void ValidateInstructions() { }

	// RVA: 0x2281F4C Offset: 0x2281F4C VA: 0x2281F4C
	private void AdvanceCurrentInstruction(float deltaTime) { }

	// RVA: 0x2282984 Offset: 0x2282984 VA: 0x2282984
	public void .ctor() { }
}

// Namespace: 
[Serializable]
