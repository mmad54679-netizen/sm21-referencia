// namespace: Cinemachine
// kind: class
// source: dump.cs lines 356335-356450

public class CinemachineMixingCamera : CinemachineVirtualCameraBase // TypeDefIndex: 6161
{
	// Fields
	public const int MaxCameras = 8;
	[TooltipAttribute] // RVA: 0xE07D8C Offset: 0xE07D8C VA: 0xE07D8C
	public float m_Weight0; // 0x5C
	[TooltipAttribute] // RVA: 0xE07DC4 Offset: 0xE07DC4 VA: 0xE07DC4
	public float m_Weight1; // 0x60
	[TooltipAttribute] // RVA: 0xE07DFC Offset: 0xE07DFC VA: 0xE07DFC
	public float m_Weight2; // 0x64
	[TooltipAttribute] // RVA: 0xE07E34 Offset: 0xE07E34 VA: 0xE07E34
	public float m_Weight3; // 0x68
	[TooltipAttribute] // RVA: 0xE07E6C Offset: 0xE07E6C VA: 0xE07E6C
	public float m_Weight4; // 0x6C
	[TooltipAttribute] // RVA: 0xE07EA4 Offset: 0xE07EA4 VA: 0xE07EA4
	public float m_Weight5; // 0x70
	[TooltipAttribute] // RVA: 0xE07EDC Offset: 0xE07EDC VA: 0xE07EDC
	public float m_Weight6; // 0x74
	[TooltipAttribute] // RVA: 0xE07F14 Offset: 0xE07F14 VA: 0xE07F14
	public float m_Weight7; // 0x78
	private CameraState m_State; // 0x80
	[CompilerGeneratedAttribute] // RVA: 0xE07F4C Offset: 0xE07F4C VA: 0xE07F4C
	private ICinemachineCamera <LiveChild>k__BackingField; // 0x160
	[CompilerGeneratedAttribute] // RVA: 0xE07F5C Offset: 0xE07F5C VA: 0xE07F5C
	private Transform <LookAt>k__BackingField; // 0x168
	[CompilerGeneratedAttribute] // RVA: 0xE07F6C Offset: 0xE07F6C VA: 0xE07F6C
	private Transform <Follow>k__BackingField; // 0x170
	private CinemachineVirtualCameraBase[] m_ChildCameras; // 0x178
	private Dictionary<CinemachineVirtualCameraBase, int> m_indexMap; // 0x180

	// Properties
	private ICinemachineCamera LiveChild { get; set; }
	public override CameraState State { get; }
	public override Transform LookAt { get; set; }
	public override Transform Follow { get; set; }
	public CinemachineVirtualCameraBase[] ChildCameras { get; }

	// Methods

	// RVA: 0x1E94154 Offset: 0x1E94154 VA: 0x1E94154
	public float GetWeight(int index) { }

	// RVA: 0x1E9426C Offset: 0x1E9426C VA: 0x1E9426C
	public void SetWeight(int index, float w) { }

	// RVA: 0x1E94394 Offset: 0x1E94394 VA: 0x1E94394
	public float GetWeight(CinemachineVirtualCameraBase vcam) { }

	// RVA: 0x1E946AC Offset: 0x1E946AC VA: 0x1E946AC
	public void SetWeight(CinemachineVirtualCameraBase vcam, float w) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CA18 Offset: 0xE0CA18 VA: 0xE0CA18
	// RVA: 0x1E947F8 Offset: 0x1E947F8 VA: 0x1E947F8
	private void set_LiveChild(ICinemachineCamera value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CA28 Offset: 0xE0CA28 VA: 0xE0CA28
	// RVA: 0x1E94800 Offset: 0x1E94800 VA: 0x1E94800
	private ICinemachineCamera get_LiveChild() { }

	// RVA: 0x1E94808 Offset: 0x1E94808 VA: 0x1E94808 Slot: 24
	public override CameraState get_State() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CA38 Offset: 0xE0CA38 VA: 0xE0CA38
	// RVA: 0x1E94818 Offset: 0x1E94818 VA: 0x1E94818 Slot: 26
	public override Transform get_LookAt() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CA48 Offset: 0xE0CA48 VA: 0xE0CA48
	// RVA: 0x1E94820 Offset: 0x1E94820 VA: 0x1E94820 Slot: 27
	public override void set_LookAt(Transform value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CA58 Offset: 0xE0CA58 VA: 0xE0CA58
	// RVA: 0x1E94828 Offset: 0x1E94828 VA: 0x1E94828 Slot: 28
	public override Transform get_Follow() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CA68 Offset: 0xE0CA68 VA: 0xE0CA68
	// RVA: 0x1E94830 Offset: 0x1E94830 VA: 0x1E94830 Slot: 29
	public override void set_Follow(Transform value) { }

	// RVA: 0x1E94838 Offset: 0x1E94838 VA: 0x1E94838 Slot: 41
	public override void OnTargetObjectWarped(Transform target, Vector3 positionDelta) { }

	// RVA: 0x1E94904 Offset: 0x1E94904 VA: 0x1E94904 Slot: 38
	protected override void OnEnable() { }

	// RVA: 0x1E9493C Offset: 0x1E9493C VA: 0x1E9493C
	public void OnTransformChildrenChanged() { }

	// RVA: 0x1E94948 Offset: 0x1E94948 VA: 0x1E94948 Slot: 37
	protected override void OnValidate() { }

	// RVA: 0x1E94A00 Offset: 0x1E94A00 VA: 0x1E94A00 Slot: 25
	public override bool IsLiveChild(ICinemachineCamera vcam, bool dominantChildOnly = False) { }

	// RVA: 0x1E94AC8 Offset: 0x1E94AC8 VA: 0x1E94AC8
	public CinemachineVirtualCameraBase[] get_ChildCameras() { }

	// RVA: 0x1E94930 Offset: 0x1E94930 VA: 0x1E94930
	protected void InvalidateListOfChildren() { }

	// RVA: 0x1E944CC Offset: 0x1E944CC VA: 0x1E944CC
	protected void ValidateListOfChildren() { }

	// RVA: 0x1E94AEC Offset: 0x1E94AEC VA: 0x1E94AEC Slot: 33
	public override void OnTransitionFromCamera(ICinemachineCamera fromCam, Vector3 worldUp, float deltaTime) { }

	// RVA: 0x1E94C3C Offset: 0x1E94C3C VA: 0x1E94C3C Slot: 32
	public override void InternalUpdateCameraState(Vector3 worldUp, float deltaTime) { }

	// RVA: 0x1E94E70 Offset: 0x1E94E70 VA: 0x1E94E70
	public void .ctor() { }
}

// Namespace: Cinemachine
[DocumentationSortingAttribute] // RVA: 0xE05C1C Offset: 0xE05C1C VA: 0xE05C1C
[AddComponentMenu] // RVA: 0xE05C1C Offset: 0xE05C1C VA: 0xE05C1C
[SaveDuringPlayAttribute] // RVA: 0xE05C1C Offset: 0xE05C1C VA: 0xE05C1C
