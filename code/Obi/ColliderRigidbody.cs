// namespace: Obi
// kind: struct
// source: dump.cs lines 408614-408635

public struct ColliderRigidbody // TypeDefIndex: 7571
{
	// Fields
	public Matrix4x4 inverseInertiaTensor; // 0x0
	public Vector4 velocity; // 0x40
	public Vector4 angularVelocity; // 0x50
	public Vector4 com; // 0x60
	public float inverseMass; // 0x70
	private int pad0; // 0x74
	private int pad1; // 0x78
	private int pad2; // 0x7C

	// Methods

	// RVA: 0xF466C4 Offset: 0xF466C4 VA: 0xF466C4
	public void FromRigidbody(Rigidbody rb, bool kinematicForParticles) { }

	// RVA: 0xF466D0 Offset: 0xF466D0 VA: 0xF466D0
	public void FromRigidbody(Rigidbody2D rb, bool kinematicForParticles) { }
}

// Namespace: Obi
