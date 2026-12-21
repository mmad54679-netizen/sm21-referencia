// namespace: Cinemachine
// kind: class
// source: dump.cs lines 358855-358956

internal class StaticPointVirtualCamera : ICinemachineCamera // TypeDefIndex: 6219
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE0A9C4 Offset: 0xE0A9C4 VA: 0xE0A9C4
	private string <Name>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE0A9D4 Offset: 0xE0A9D4 VA: 0xE0A9D4
	private int <Priority>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE0A9E4 Offset: 0xE0A9E4 VA: 0xE0A9E4
	private Transform <LookAt>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE0A9F4 Offset: 0xE0A9F4 VA: 0xE0A9F4
	private Transform <Follow>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE0AA04 Offset: 0xE0AA04 VA: 0xE0AA04
	private CameraState <State>k__BackingField; // 0x30

	// Properties
	public string Name { get; set; }
	public string Description { get; }
	public int Priority { get; set; }
	public Transform LookAt { get; set; }
	public Transform Follow { get; set; }
	public CameraState State { get; set; }
	public GameObject VirtualCameraGameObject { get; }
	public bool IsValid { get; }
	public ICinemachineCamera ParentCamera { get; }

	// Methods

	// RVA: 0x27F1B04 Offset: 0x27F1B04 VA: 0x27F1B04
	public void .ctor(CameraState state, string name) { }

	// RVA: 0x27F3504 Offset: 0x27F3504 VA: 0x27F3504
	public void SetState(CameraState state) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CE88 Offset: 0xE0CE88 VA: 0xE0CE88
	// RVA: 0x27F3520 Offset: 0x27F3520 VA: 0x27F3520 Slot: 4
	public string get_Name() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CE98 Offset: 0xE0CE98 VA: 0xE0CE98
	// RVA: 0x27F3528 Offset: 0x27F3528 VA: 0x27F3528
	private void set_Name(string value) { }

	// RVA: 0x27F3530 Offset: 0x27F3530 VA: 0x27F3530 Slot: 5
	public string get_Description() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CEA8 Offset: 0xE0CEA8 VA: 0xE0CEA8
	// RVA: 0x27F3578 Offset: 0x27F3578 VA: 0x27F3578 Slot: 6
	public int get_Priority() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CEB8 Offset: 0xE0CEB8 VA: 0xE0CEB8
	// RVA: 0x27F3580 Offset: 0x27F3580 VA: 0x27F3580 Slot: 7
	public void set_Priority(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CEC8 Offset: 0xE0CEC8 VA: 0xE0CEC8
	// RVA: 0x27F3588 Offset: 0x27F3588 VA: 0x27F3588 Slot: 8
	public Transform get_LookAt() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CED8 Offset: 0xE0CED8 VA: 0xE0CED8
	// RVA: 0x27F3590 Offset: 0x27F3590 VA: 0x27F3590 Slot: 9
	public void set_LookAt(Transform value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CEE8 Offset: 0xE0CEE8 VA: 0xE0CEE8
	// RVA: 0x27F3598 Offset: 0x27F3598 VA: 0x27F3598 Slot: 10
	public Transform get_Follow() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CEF8 Offset: 0xE0CEF8 VA: 0xE0CEF8
	// RVA: 0x27F35A0 Offset: 0x27F35A0 VA: 0x27F35A0 Slot: 11
	public void set_Follow(Transform value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CF08 Offset: 0xE0CF08 VA: 0xE0CF08
	// RVA: 0x27F35A8 Offset: 0x27F35A8 VA: 0x27F35A8 Slot: 12
	public CameraState get_State() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CF18 Offset: 0xE0CF18 VA: 0xE0CF18
	// RVA: 0x27F35B8 Offset: 0x27F35B8 VA: 0x27F35B8
	private void set_State(CameraState value) { }

	// RVA: 0x27F35D4 Offset: 0x27F35D4 VA: 0x27F35D4 Slot: 13
	public GameObject get_VirtualCameraGameObject() { }

	// RVA: 0x27F35DC Offset: 0x27F35DC VA: 0x27F35DC Slot: 14
	public bool get_IsValid() { }

	// RVA: 0x27F35E4 Offset: 0x27F35E4 VA: 0x27F35E4 Slot: 15
	public ICinemachineCamera get_ParentCamera() { }

	// RVA: 0x27F35EC Offset: 0x27F35EC VA: 0x27F35EC Slot: 16
	public bool IsLiveChild(ICinemachineCamera vcam, bool dominantChildOnly = False) { }

	// RVA: 0x27F35F4 Offset: 0x27F35F4 VA: 0x27F35F4 Slot: 17
	public void UpdateCameraState(Vector3 worldUp, float deltaTime) { }

	// RVA: 0x27F35F8 Offset: 0x27F35F8 VA: 0x27F35F8 Slot: 18
	public void InternalUpdateCameraState(Vector3 worldUp, float deltaTime) { }

	// RVA: 0x27F35FC Offset: 0x27F35FC VA: 0x27F35FC Slot: 19
	public void OnTransitionFromCamera(ICinemachineCamera fromCam, Vector3 worldUp, float deltaTime) { }

	// RVA: 0x27F3600 Offset: 0x27F3600 VA: 0x27F3600 Slot: 20
	public void OnTargetObjectWarped(Transform target, Vector3 positionDelta) { }
}

// Namespace: Cinemachine
