// namespace: (global)
// kind: class
// source: dump.cs lines 431299-431326

public class RagdollUtility.Rigidbone // TypeDefIndex: 8027
{
	// Fields
	public Rigidbody r; // 0x10
	public Transform t; // 0x18
	public Collider collider; // 0x20
	public Joint joint; // 0x28
	public Rigidbody c; // 0x30
	public bool updateAnchor; // 0x38
	public Vector3 deltaPosition; // 0x3C
	public Quaternion deltaRotation; // 0x48
	public float deltaTime; // 0x58
	public Vector3 lastPosition; // 0x5C
	public Quaternion lastRotation; // 0x68

	// Methods

	// RVA: 0x1F347CC Offset: 0x1F347CC VA: 0x1F347CC
	public void .ctor(Rigidbody r) { }

	// RVA: 0x1F353D8 Offset: 0x1F353D8 VA: 0x1F353D8
	public void RecordVelocity() { }

	// RVA: 0x1F351BC Offset: 0x1F351BC VA: 0x1F351BC
	public void WakeUp(float velocityWeight, float angularVelocityWeight) { }
}

// Namespace: 
