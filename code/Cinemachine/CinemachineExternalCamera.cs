// namespace: Cinemachine
// kind: class
// source: dump.cs lines 356003-356052

public class CinemachineExternalCamera : CinemachineVirtualCameraBase // TypeDefIndex: 6154
{
	// Fields
	[TooltipAttribute] // RVA: 0xE07670 Offset: 0xE07670 VA: 0xE07670
	[NoSaveDuringPlayAttribute] // RVA: 0xE07670 Offset: 0xE07670 VA: 0xE07670
	public Transform m_LookAt; // 0x60
	private Camera m_Camera; // 0x68
	private CameraState m_State; // 0x70
	[CompilerGeneratedAttribute] // RVA: 0xE076BC Offset: 0xE076BC VA: 0xE076BC
	private Transform <Follow>k__BackingField; // 0x150
	[TooltipAttribute] // RVA: 0xE076CC Offset: 0xE076CC VA: 0xE076CC
	[FormerlySerializedAsAttribute] // RVA: 0xE076CC Offset: 0xE076CC VA: 0xE076CC
	public CinemachineVirtualCameraBase.BlendHint m_BlendHint; // 0x158

	// Properties
	public override CameraState State { get; }
	public override Transform LookAt { get; set; }
	public override Transform Follow { get; set; }

	// Methods

	// RVA: 0x1E88FFC Offset: 0x1E88FFC VA: 0x1E88FFC Slot: 24
	public override CameraState get_State() { }

	// RVA: 0x1E8900C Offset: 0x1E8900C VA: 0x1E8900C Slot: 26
	public override Transform get_LookAt() { }

	// RVA: 0x1E89014 Offset: 0x1E89014 VA: 0x1E89014 Slot: 27
	public override void set_LookAt(Transform value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0C9D8 Offset: 0xE0C9D8 VA: 0xE0C9D8
	// RVA: 0x1E8901C Offset: 0x1E8901C VA: 0x1E8901C Slot: 28
	public override Transform get_Follow() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0C9E8 Offset: 0xE0C9E8 VA: 0xE0C9E8
	// RVA: 0x1E89024 Offset: 0x1E89024 VA: 0x1E89024 Slot: 29
	public override void set_Follow(Transform value) { }

	// RVA: 0x1E8902C Offset: 0x1E8902C VA: 0x1E8902C Slot: 32
	public override void InternalUpdateCameraState(Vector3 worldUp, float deltaTime) { }

	// RVA: 0x1E8947C Offset: 0x1E8947C VA: 0x1E8947C
	public void .ctor() { }
}

// Namespace: Cinemachine
[DocumentationSortingAttribute] // RVA: 0xE05AAC Offset: 0xE05AAC VA: 0xE05AAC
[AddComponentMenu] // RVA: 0xE05AAC Offset: 0xE05AAC VA: 0xE05AAC
[SaveDuringPlayAttribute] // RVA: 0xE05AAC Offset: 0xE05AAC VA: 0xE05AAC
[ExecuteAlways] // RVA: 0xE05AAC Offset: 0xE05AAC VA: 0xE05AAC
