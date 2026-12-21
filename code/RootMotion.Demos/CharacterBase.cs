// namespace: RootMotion.Demos
// kind: class
// source: dump.cs lines 424755-424818

public abstract class CharacterBase : MonoBehaviour // TypeDefIndex: 7901
{
	// Fields
	[HeaderAttribute] // RVA: 0xE2CEC8 Offset: 0xE2CEC8 VA: 0xE2CEC8
	[TooltipAttribute] // RVA: 0xE2CEC8 Offset: 0xE2CEC8 VA: 0xE2CEC8
	public Transform gravityTarget; // 0x18
	[TooltipAttribute] // RVA: 0xE2CF28 Offset: 0xE2CF28 VA: 0xE2CF28
	[SerializeField] // RVA: 0xE2CF28 Offset: 0xE2CF28 VA: 0xE2CF28
	protected float gravityMultiplier; // 0x20
	[SerializeField] // RVA: 0xE2CF74 Offset: 0xE2CF74 VA: 0xE2CF74
	protected float airborneThreshold; // 0x24
	[SerializeField] // RVA: 0xE2CF84 Offset: 0xE2CF84 VA: 0xE2CF84
	private float slopeStartAngle; // 0x28
	[SerializeField] // RVA: 0xE2CF94 Offset: 0xE2CF94 VA: 0xE2CF94
	private float slopeEndAngle; // 0x2C
	[SerializeField] // RVA: 0xE2CFA4 Offset: 0xE2CFA4 VA: 0xE2CFA4
	private float spherecastRadius; // 0x30
	[SerializeField] // RVA: 0xE2CFB4 Offset: 0xE2CFB4 VA: 0xE2CFB4
	private LayerMask groundLayers; // 0x34
	private PhysicMaterial zeroFrictionMaterial; // 0x38
	private PhysicMaterial highFrictionMaterial; // 0x40
	protected Rigidbody r; // 0x48
	protected const float half = 0.5;
	protected float originalHeight; // 0x50
	protected Vector3 originalCenter; // 0x54
	protected CapsuleCollider capsule; // 0x60

	// Methods

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void Move(Vector3 deltaPosition, Quaternion deltaRotation);

	// RVA: 0x1D24F08 Offset: 0x1D24F08 VA: 0x1D24F08
	protected Vector3 GetGravity() { }

	// RVA: 0x1D2508C Offset: 0x1D2508C VA: 0x1D2508C Slot: 5
	protected virtual void Start() { }

	// RVA: 0x1D25224 Offset: 0x1D25224 VA: 0x1D25224 Slot: 6
	protected virtual RaycastHit GetSpherecastHit() { }

	// RVA: 0x1D2549C Offset: 0x1D2549C VA: 0x1D2549C
	public float GetAngleFromForward(Vector3 worldDirection) { }

	// RVA: 0x1D25560 Offset: 0x1D25560 VA: 0x1D25560
	protected void RigidbodyRotateAround(Vector3 point, Vector3 axis, float angle) { }

	// RVA: 0x1D25748 Offset: 0x1D25748 VA: 0x1D25748
	protected void ScaleCapsule(float mlp) { }

	// RVA: 0x1D258F8 Offset: 0x1D258F8 VA: 0x1D258F8
	protected void HighFriction() { }

	// RVA: 0x1D2591C Offset: 0x1D2591C VA: 0x1D2591C
	protected void ZeroFriction() { }

	// RVA: 0x1D25940 Offset: 0x1D25940 VA: 0x1D25940
	protected float GetSlopeDamper(Vector3 velocity, Vector3 groundNormal) { }

	// RVA: 0x1D25A44 Offset: 0x1D25A44 VA: 0x1D25A44
	protected void .ctor() { }
}

// Namespace: RootMotion.Demos
