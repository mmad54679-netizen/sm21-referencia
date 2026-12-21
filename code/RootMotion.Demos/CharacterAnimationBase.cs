// namespace: RootMotion.Demos
// kind: class
// source: dump.cs lines 424638-424680

public abstract class CharacterAnimationBase : MonoBehaviour // TypeDefIndex: 7898
{
	// Fields
	public bool smoothFollow; // 0x18
	public float smoothFollowSpeed; // 0x1C
	protected bool animatePhysics; // 0x20
	private Vector3 lastPosition; // 0x24
	private Vector3 localPosition; // 0x30
	private Quaternion localRotation; // 0x3C
	private Quaternion lastRotation; // 0x4C

	// Properties
	public virtual bool animationGrounded { get; }

	// Methods

	// RVA: 0x1D239EC Offset: 0x1D239EC VA: 0x1D239EC Slot: 4
	public virtual Vector3 GetPivotPoint() { }

	// RVA: 0x1D23A10 Offset: 0x1D23A10 VA: 0x1D23A10 Slot: 5
	public virtual bool get_animationGrounded() { }

	// RVA: 0x1D23A18 Offset: 0x1D23A18 VA: 0x1D23A18
	public float GetAngleFromForward(Vector3 worldDirection) { }

	// RVA: 0x1D23ADC Offset: 0x1D23ADC VA: 0x1D23ADC Slot: 6
	protected virtual void Start() { }

	// RVA: 0x1D23D34 Offset: 0x1D23D34 VA: 0x1D23D34 Slot: 7
	protected virtual void LateUpdate() { }

	// RVA: 0x1D23FA4 Offset: 0x1D23FA4 VA: 0x1D23FA4 Slot: 8
	protected virtual void FixedUpdate() { }

	// RVA: 0x1D23D44 Offset: 0x1D23D44 VA: 0x1D23D44
	private void SmoothFollow() { }

	// RVA: 0x1D23FB4 Offset: 0x1D23FB4 VA: 0x1D23FB4
	protected void .ctor() { }
}

// Namespace: RootMotion.Demos
[RequireComponent] // RVA: 0xE29E88 Offset: 0xE29E88 VA: 0xE29E88
