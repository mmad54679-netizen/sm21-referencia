// namespace: Cinemachine
// kind: class
// source: dump.cs lines 355552-355689

public class CinemachineClearShot : CinemachineVirtualCameraBase // TypeDefIndex: 6143
{
	// Fields
	[TooltipAttribute] // RVA: 0xE06D1C Offset: 0xE06D1C VA: 0xE06D1C
	[NoSaveDuringPlayAttribute] // RVA: 0xE06D1C Offset: 0xE06D1C VA: 0xE06D1C
	public Transform m_LookAt; // 0x60
	[TooltipAttribute] // RVA: 0xE06D68 Offset: 0xE06D68 VA: 0xE06D68
	[NoSaveDuringPlayAttribute] // RVA: 0xE06D68 Offset: 0xE06D68 VA: 0xE06D68
	public Transform m_Follow; // 0x68
	[TooltipAttribute] // RVA: 0xE06DB4 Offset: 0xE06DB4 VA: 0xE06DB4
	[NoSaveDuringPlayAttribute] // RVA: 0xE06DB4 Offset: 0xE06DB4 VA: 0xE06DB4
	public bool m_ShowDebugText; // 0x70
	[SerializeField] // RVA: 0xE06E00 Offset: 0xE06E00 VA: 0xE06E00
	[HideInInspector] // RVA: 0xE06E00 Offset: 0xE06E00 VA: 0xE06E00
	[NoSaveDuringPlayAttribute] // RVA: 0xE06E00 Offset: 0xE06E00 VA: 0xE06E00
	internal CinemachineVirtualCameraBase[] m_ChildCameras; // 0x78
	[TooltipAttribute] // RVA: 0xE06E48 Offset: 0xE06E48 VA: 0xE06E48
	public float m_ActivateAfter; // 0x80
	[TooltipAttribute] // RVA: 0xE06E80 Offset: 0xE06E80 VA: 0xE06E80
	public float m_MinDuration; // 0x84
	[TooltipAttribute] // RVA: 0xE06EB8 Offset: 0xE06EB8 VA: 0xE06EB8
	public bool m_RandomizeChoice; // 0x88
	[CinemachineBlendDefinitionPropertyAttribute] // RVA: 0xE06EF0 Offset: 0xE06EF0 VA: 0xE06EF0
	[TooltipAttribute] // RVA: 0xE06EF0 Offset: 0xE06EF0 VA: 0xE06EF0
	public CinemachineBlendDefinition m_DefaultBlend; // 0x90
	[HideInInspector] // RVA: 0xE06F3C Offset: 0xE06F3C VA: 0xE06F3C
	public CinemachineBlenderSettings m_CustomBlends; // 0xA0
	[CompilerGeneratedAttribute] // RVA: 0xE06F4C Offset: 0xE06F4C VA: 0xE06F4C
	private ICinemachineCamera <LiveChild>k__BackingField; // 0xA8
	private CameraState m_State; // 0xB0
	private float mActivationTime; // 0x190
	private float mPendingActivationTime; // 0x194
	private ICinemachineCamera mPendingCamera; // 0x198
	private CinemachineBlend mActiveBlend; // 0x1A0
	private bool mRandomizeNow; // 0x1A8
	private CinemachineVirtualCameraBase[] m_RandomizedChilden; // 0x1B0
	[CompilerGeneratedAttribute] // RVA: 0xE06F5C Offset: 0xE06F5C VA: 0xE06F5C
	private ICinemachineCamera <TransitioningFrom>k__BackingField; // 0x1B8

	// Properties
	public override string Description { get; }
	public ICinemachineCamera LiveChild { get; set; }
	public override CameraState State { get; }
	public override Transform LookAt { get; set; }
	public override Transform Follow { get; set; }
	public bool IsBlending { get; }
	public CinemachineVirtualCameraBase[] ChildCameras { get; }
	private ICinemachineCamera TransitioningFrom { get; set; }

	// Methods

	// RVA: 0x228654C Offset: 0x228654C VA: 0x228654C Slot: 23
	public override string get_Description() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0C998 Offset: 0xE0C998 VA: 0xE0C998
	// RVA: 0x2286694 Offset: 0x2286694 VA: 0x2286694
	public void set_LiveChild(ICinemachineCamera value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0C9A8 Offset: 0xE0C9A8 VA: 0xE0C9A8
	// RVA: 0x228669C Offset: 0x228669C VA: 0x228669C
	public ICinemachineCamera get_LiveChild() { }

	// RVA: 0x22866A4 Offset: 0x22866A4 VA: 0x22866A4 Slot: 24
	public override CameraState get_State() { }

	// RVA: 0x22866B4 Offset: 0x22866B4 VA: 0x22866B4 Slot: 25
	public override bool IsLiveChild(ICinemachineCamera vcam, bool dominantChildOnly = False) { }

	// RVA: 0x22866D8 Offset: 0x22866D8 VA: 0x22866D8 Slot: 26
	public override Transform get_LookAt() { }

	// RVA: 0x22866E4 Offset: 0x22866E4 VA: 0x22866E4 Slot: 27
	public override void set_LookAt(Transform value) { }

	// RVA: 0x22866EC Offset: 0x22866EC VA: 0x22866EC Slot: 28
	public override Transform get_Follow() { }

	// RVA: 0x22866F8 Offset: 0x22866F8 VA: 0x22866F8 Slot: 29
	public override void set_Follow(Transform value) { }

	// RVA: 0x2286700 Offset: 0x2286700 VA: 0x2286700 Slot: 41
	public override void OnTargetObjectWarped(Transform target, Vector3 positionDelta) { }

	// RVA: 0x2286964 Offset: 0x2286964 VA: 0x2286964 Slot: 32
	public override void InternalUpdateCameraState(Vector3 worldUp, float deltaTime) { }

	// RVA: 0x22874EC Offset: 0x22874EC VA: 0x22874EC Slot: 38
	protected override void OnEnable() { }

	// RVA: 0x2287630 Offset: 0x2287630 VA: 0x2287630 Slot: 39
	protected override void OnDisable() { }

	// RVA: 0x2287700 Offset: 0x2287700 VA: 0x2287700
	public void OnTransformChildrenChanged() { }

	// RVA: 0x2287710 Offset: 0x2287710 VA: 0x2287710
	private void OnGuiHandler() { }

	// RVA: 0x22878A8 Offset: 0x22878A8 VA: 0x22878A8
	public bool get_IsBlending() { }

	// RVA: 0x22878B8 Offset: 0x22878B8 VA: 0x22878B8
	public CinemachineVirtualCameraBase[] get_ChildCameras() { }

	// RVA: 0x2287620 Offset: 0x2287620 VA: 0x2287620
	private void InvalidateListOfChildren() { }

	// RVA: 0x22878DC Offset: 0x22878DC VA: 0x22878DC
	public void ResetRandomization() { }

	// RVA: 0x22867CC Offset: 0x22867CC VA: 0x22867CC
	private void UpdateListOfChildren() { }

	// RVA: 0x2286D00 Offset: 0x2286D00 VA: 0x2286D00
	private ICinemachineCamera ChooseCurrentCamera(Vector3 worldUp) { }

	// RVA: 0x22878EC Offset: 0x22878EC VA: 0x22878EC
	private CinemachineVirtualCameraBase[] Randomize(CinemachineVirtualCameraBase[] src) { }

	// RVA: 0x22872A4 Offset: 0x22872A4 VA: 0x22872A4
	private CinemachineBlendDefinition LookupBlend(ICinemachineCamera fromKey, ICinemachineCamera toKey) { }

	// RVA: 0x2287B44 Offset: 0x2287B44 VA: 0x2287B44 Slot: 33
	public override void OnTransitionFromCamera(ICinemachineCamera fromCam, Vector3 worldUp, float deltaTime) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0C9B8 Offset: 0xE0C9B8 VA: 0xE0C9B8
	// RVA: 0x2287BE8 Offset: 0x2287BE8 VA: 0x2287BE8
	private ICinemachineCamera get_TransitioningFrom() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0C9C8 Offset: 0xE0C9C8 VA: 0xE0C9C8
	// RVA: 0x2287BF0 Offset: 0x2287BF0 VA: 0x2287BF0
	private void set_TransitioningFrom(ICinemachineCamera value) { }

	// RVA: 0x2287BF8 Offset: 0x2287BF8 VA: 0x2287BF8
	public void .ctor() { }
}

// Namespace: 
