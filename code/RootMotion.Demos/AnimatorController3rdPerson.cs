// namespace: RootMotion.Demos
// kind: class
// source: dump.cs lines 423235-423265

public class AnimatorController3rdPerson : MonoBehaviour // TypeDefIndex: 7847
{
	// Fields
	public float rotateSpeed; // 0x18
	public float blendSpeed; // 0x1C
	public float maxAngle; // 0x20
	public float moveSpeed; // 0x24
	public float rootMotionWeight; // 0x28
	protected Animator animator; // 0x30
	protected Vector3 moveBlend; // 0x38
	protected Vector3 moveInput; // 0x44
	protected Vector3 velocity; // 0x50

	// Methods

	// RVA: 0x1EB7A3C Offset: 0x1EB7A3C VA: 0x1EB7A3C Slot: 4
	protected virtual void Start() { }

	// RVA: 0x1EB7A94 Offset: 0x1EB7A94 VA: 0x1EB7A94
	private void OnAnimatorMove() { }

	// RVA: 0x1EB7CCC Offset: 0x1EB7CCC VA: 0x1EB7CCC Slot: 5
	public virtual void Move(Vector3 moveInput, bool isMoving, Vector3 faceDirection, Vector3 aimTarget) { }

	// RVA: 0x1EB7F30 Offset: 0x1EB7F30 VA: 0x1EB7F30
	public void .ctor() { }
}

// Namespace: RootMotion.Demos
[RequireComponent] // RVA: 0xE29B18 Offset: 0xE29B18 VA: 0xE29B18
[RequireComponent] // RVA: 0xE29B18 Offset: 0xE29B18 VA: 0xE29B18
