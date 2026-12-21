// namespace: Cinemachine
// kind: class
// source: dump.cs lines 358957-359064

internal class BlendSourceVirtualCamera : ICinemachineCamera // TypeDefIndex: 6220
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE0AA14 Offset: 0xE0AA14 VA: 0xE0AA14
	private CinemachineBlend <Blend>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE0AA24 Offset: 0xE0AA24 VA: 0xE0AA24
	private int <Priority>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE0AA34 Offset: 0xE0AA34 VA: 0xE0AA34
	private Transform <LookAt>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE0AA44 Offset: 0xE0AA44 VA: 0xE0AA44
	private Transform <Follow>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE0AA54 Offset: 0xE0AA54 VA: 0xE0AA54
	private CameraState <State>k__BackingField; // 0x30

	// Properties
	public CinemachineBlend Blend { get; set; }
	public string Name { get; }
	public string Description { get; }
	public int Priority { get; set; }
	public Transform LookAt { get; set; }
	public Transform Follow { get; set; }
	public CameraState State { get; set; }
	public GameObject VirtualCameraGameObject { get; }
	public bool IsValid { get; }
	public ICinemachineCamera ParentCamera { get; }

	// Methods

	// RVA: 0x227D994 Offset: 0x227D994 VA: 0x227D994
	public void .ctor(CinemachineBlend blend) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CF28 Offset: 0xE0CF28 VA: 0xE0CF28
	// RVA: 0x227D9C0 Offset: 0x227D9C0 VA: 0x227D9C0
	public CinemachineBlend get_Blend() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CF38 Offset: 0xE0CF38 VA: 0xE0CF38
	// RVA: 0x227D9C8 Offset: 0x227D9C8 VA: 0x227D9C8
	public void set_Blend(CinemachineBlend value) { }

	// RVA: 0x227D9D0 Offset: 0x227D9D0 VA: 0x227D9D0 Slot: 4
	public string get_Name() { }

	// RVA: 0x227DA18 Offset: 0x227DA18 VA: 0x227DA18 Slot: 5
	public string get_Description() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CF48 Offset: 0xE0CF48 VA: 0xE0CF48
	// RVA: 0x227DDA8 Offset: 0x227DDA8 VA: 0x227DDA8 Slot: 6
	public int get_Priority() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CF58 Offset: 0xE0CF58 VA: 0xE0CF58
	// RVA: 0x227DDB0 Offset: 0x227DDB0 VA: 0x227DDB0 Slot: 7
	public void set_Priority(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CF68 Offset: 0xE0CF68 VA: 0xE0CF68
	// RVA: 0x227DDB8 Offset: 0x227DDB8 VA: 0x227DDB8 Slot: 8
	public Transform get_LookAt() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CF78 Offset: 0xE0CF78 VA: 0xE0CF78
	// RVA: 0x227DDC0 Offset: 0x227DDC0 VA: 0x227DDC0 Slot: 9
	public void set_LookAt(Transform value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CF88 Offset: 0xE0CF88 VA: 0xE0CF88
	// RVA: 0x227DDC8 Offset: 0x227DDC8 VA: 0x227DDC8 Slot: 10
	public Transform get_Follow() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CF98 Offset: 0xE0CF98 VA: 0xE0CF98
	// RVA: 0x227DDD0 Offset: 0x227DDD0 VA: 0x227DDD0 Slot: 11
	public void set_Follow(Transform value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CFA8 Offset: 0xE0CFA8 VA: 0xE0CFA8
	// RVA: 0x227DDD8 Offset: 0x227DDD8 VA: 0x227DDD8 Slot: 12
	public CameraState get_State() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0CFB8 Offset: 0xE0CFB8 VA: 0xE0CFB8
	// RVA: 0x227DDE8 Offset: 0x227DDE8 VA: 0x227DDE8
	private void set_State(CameraState value) { }

	// RVA: 0x227DE04 Offset: 0x227DE04 VA: 0x227DE04 Slot: 13
	public GameObject get_VirtualCameraGameObject() { }

	// RVA: 0x227DE0C Offset: 0x227DE0C VA: 0x227DE0C Slot: 14
	public bool get_IsValid() { }

	// RVA: 0x227DF5C Offset: 0x227DF5C VA: 0x227DF5C Slot: 15
	public ICinemachineCamera get_ParentCamera() { }

	// RVA: 0x227DF64 Offset: 0x227DF64 VA: 0x227DF64 Slot: 16
	public bool IsLiveChild(ICinemachineCamera vcam, bool dominantChildOnly = False) { }

	// RVA: 0x227DF98 Offset: 0x227DF98 VA: 0x227DF98
	public CameraState CalculateNewState(float deltaTime) { }

	// RVA: 0x227DFA8 Offset: 0x227DFA8 VA: 0x227DFA8 Slot: 17
	public void UpdateCameraState(Vector3 worldUp, float deltaTime) { }

	// RVA: 0x227E678 Offset: 0x227E678 VA: 0x227E678 Slot: 18
	public void InternalUpdateCameraState(Vector3 worldUp, float deltaTime) { }

	// RVA: 0x227E67C Offset: 0x227E67C VA: 0x227E67C Slot: 19
	public void OnTransitionFromCamera(ICinemachineCamera fromCam, Vector3 worldUp, float deltaTime) { }

	// RVA: 0x227E680 Offset: 0x227E680 VA: 0x227E680 Slot: 20
	public void OnTargetObjectWarped(Transform target, Vector3 positionDelta) { }
}

// Namespace: Cinemachine
[DocumentationSortingAttribute] // RVA: 0xE06388 Offset: 0xE06388 VA: 0xE06388
[Serializable]
