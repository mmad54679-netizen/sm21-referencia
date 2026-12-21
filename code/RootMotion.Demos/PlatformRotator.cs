// namespace: RootMotion.Demos
// kind: class
// source: dump.cs lines 424412-424451

public class PlatformRotator : MonoBehaviour // TypeDefIndex: 7889
{
	// Fields
	public float maxAngle; // 0x18
	public float switchRotationTime; // 0x1C
	public float random; // 0x20
	public float rotationSpeed; // 0x24
	public Vector3 movePosition; // 0x28
	public float moveSpeed; // 0x34
	public int characterLayer; // 0x38
	private Quaternion defaultRotation; // 0x3C
	private Quaternion targetRotation; // 0x4C
	private Vector3 targetPosition; // 0x5C
	private Vector3 velocity; // 0x68
	private Rigidbody r; // 0x78

	// Methods

	// RVA: 0x1D32A4C Offset: 0x1D32A4C VA: 0x1D32A4C
	private void Start() { }

	// RVA: 0x1D32BD8 Offset: 0x1D32BD8 VA: 0x1D32BD8
	private void FixedUpdate() { }

	[IteratorStateMachineAttribute] // RVA: 0xE34D64 Offset: 0xE34D64 VA: 0xE34D64
	// RVA: 0x1D32B68 Offset: 0x1D32B68 VA: 0x1D32B68
	private IEnumerator SwitchRotation() { }

	// RVA: 0x1D32E2C Offset: 0x1D32E2C VA: 0x1D32E2C
	private void OnCollisionEnter(Collision collision) { }

	// RVA: 0x1D32F10 Offset: 0x1D32F10 VA: 0x1D32F10
	private void OnCollisionExit(Collision collision) { }

	// RVA: 0x1D32FF0 Offset: 0x1D32FF0 VA: 0x1D32FF0
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE2BAE4 Offset: 0xE2BAE4 VA: 0xE2BAE4
