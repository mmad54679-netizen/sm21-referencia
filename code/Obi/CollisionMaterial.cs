// namespace: Obi
// kind: struct
// source: dump.cs lines 408666-408685

public struct CollisionMaterial // TypeDefIndex: 7574
{
	// Fields
	public float dynamicFriction; // 0x0
	public float staticFriction; // 0x4
	public float rollingFriction; // 0x8
	public float stickiness; // 0xC
	public float stickDistance; // 0x10
	public Oni.MaterialCombineMode frictionCombine; // 0x14
	public Oni.MaterialCombineMode stickinessCombine; // 0x18
	public int rollingContacts; // 0x1C

	// Methods

	// RVA: 0xF466DC Offset: 0xF466DC VA: 0xF466DC
	public void FromObiCollisionMaterial(ObiCollisionMaterial material) { }
}

// Namespace: Obi
[Serializable]
