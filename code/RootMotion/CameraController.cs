// namespace: RootMotion
// kind: class
// source: dump.cs lines 421858-421971

public class CameraController : MonoBehaviour // TypeDefIndex: 7807
{
	// Fields
	public Transform target; // 0x18
	public Transform rotationSpace; // 0x20
	public CameraController.UpdateMode updateMode; // 0x28
	public bool lockCursor; // 0x2C
	[HeaderAttribute] // RVA: 0xE2BF28 Offset: 0xE2BF28 VA: 0xE2BF28
	public bool smoothFollow; // 0x2D
	public Vector3 offset; // 0x30
	public float followSpeed; // 0x3C
	[HeaderAttribute] // RVA: 0xE2BF60 Offset: 0xE2BF60 VA: 0xE2BF60
	public float rotationSensitivity; // 0x40
	public float yMinLimit; // 0x44
	public float yMaxLimit; // 0x48
	public bool rotateAlways; // 0x4C
	public bool rotateOnLeftButton; // 0x4D
	public bool rotateOnRightButton; // 0x4E
	public bool rotateOnMiddleButton; // 0x4F
	[HeaderAttribute] // RVA: 0xE2BF98 Offset: 0xE2BF98 VA: 0xE2BF98
	public float distance; // 0x50
	public float minDistance; // 0x54
	public float maxDistance; // 0x58
	public float zoomSpeed; // 0x5C
	public float zoomSensitivity; // 0x60
	[HeaderAttribute] // RVA: 0xE2BFD0 Offset: 0xE2BFD0 VA: 0xE2BFD0
	public LayerMask blockingLayers; // 0x64
	public float blockingRadius; // 0x68
	public float blockingSmoothTime; // 0x6C
	[RangeAttribute] // RVA: 0xE2C008 Offset: 0xE2C008 VA: 0xE2C008
	public float blockedOffset; // 0x70
	[CompilerGeneratedAttribute] // RVA: 0xE2C020 Offset: 0xE2C020 VA: 0xE2C020
	private float <x>k__BackingField; // 0x74
	[CompilerGeneratedAttribute] // RVA: 0xE2C030 Offset: 0xE2C030 VA: 0xE2C030
	private float <y>k__BackingField; // 0x78
	[CompilerGeneratedAttribute] // RVA: 0xE2C040 Offset: 0xE2C040 VA: 0xE2C040
	private float <distanceTarget>k__BackingField; // 0x7C
	private Vector3 targetDistance; // 0x80
	private Vector3 position; // 0x8C
	private Quaternion rotation; // 0x98
	private Vector3 smoothPosition; // 0xA8
	private Camera cam; // 0xB8
	private bool fixedFrame; // 0xC0
	private float fixedDeltaTime; // 0xC4
	private Quaternion r; // 0xC8
	private Vector3 lastUp; // 0xD8
	private float blockedDistance; // 0xE4
	private float blockedDistanceV; // 0xE8

	// Properties
	public float x { get; set; }
	public float y { get; set; }
	public float distanceTarget { get; set; }
	private float zoomAdd { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE34B68 Offset: 0xE34B68 VA: 0xE34B68
	// RVA: 0x1EB6180 Offset: 0x1EB6180 VA: 0x1EB6180
	public float get_x() { }

	[CompilerGeneratedAttribute] // RVA: 0xE34B78 Offset: 0xE34B78 VA: 0xE34B78
	// RVA: 0x1EB6188 Offset: 0x1EB6188 VA: 0x1EB6188
	private void set_x(float value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE34B88 Offset: 0xE34B88 VA: 0xE34B88
	// RVA: 0x1EB6190 Offset: 0x1EB6190 VA: 0x1EB6190
	public float get_y() { }

	[CompilerGeneratedAttribute] // RVA: 0xE34B98 Offset: 0xE34B98 VA: 0xE34B98
	// RVA: 0x1EB6198 Offset: 0x1EB6198 VA: 0x1EB6198
	private void set_y(float value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE34BA8 Offset: 0xE34BA8 VA: 0xE34BA8
	// RVA: 0x1EB61A0 Offset: 0x1EB61A0 VA: 0x1EB61A0
	public float get_distanceTarget() { }

	[CompilerGeneratedAttribute] // RVA: 0xE34BB8 Offset: 0xE34BB8 VA: 0xE34BB8
	// RVA: 0x1EB61A8 Offset: 0x1EB61A8 VA: 0x1EB61A8
	private void set_distanceTarget(float value) { }

	// RVA: 0x1EB61B0 Offset: 0x1EB61B0 VA: 0x1EB61B0 Slot: 4
	protected virtual void Awake() { }

	// RVA: 0x1EB62CC Offset: 0x1EB62CC VA: 0x1EB62CC Slot: 5
	protected virtual void Update() { }

	// RVA: 0x1EB6328 Offset: 0x1EB6328 VA: 0x1EB6328 Slot: 6
	protected virtual void FixedUpdate() { }

	// RVA: 0x1EB6390 Offset: 0x1EB6390 VA: 0x1EB6390 Slot: 7
	protected virtual void LateUpdate() { }

	// RVA: 0x1EB63F4 Offset: 0x1EB63F4 VA: 0x1EB63F4
	public void UpdateInput() { }

	// RVA: 0x1EB6300 Offset: 0x1EB6300 VA: 0x1EB6300
	public void UpdateTransform() { }

	// RVA: 0x1EB6574 Offset: 0x1EB6574 VA: 0x1EB6574
	public void UpdateTransform(float deltaTime) { }

	// RVA: 0x1EB6C10 Offset: 0x1EB6C10 VA: 0x1EB6C10
	private float get_zoomAdd() { }

	// RVA: 0x1EB6B60 Offset: 0x1EB6B60 VA: 0x1EB6B60
	private float ClampAngle(float angle, float min, float max) { }

	// RVA: 0x1EB6C84 Offset: 0x1EB6C84 VA: 0x1EB6C84
	public void .ctor() { }
}

// Namespace: 
[Serializable]
