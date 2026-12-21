// namespace: UnityEngine
// kind: class
// source: dump.cs lines 283730-283758

public class Collision // TypeDefIndex: 4377
{
	// Fields
	internal Vector3 m_Impulse; // 0x10
	internal Vector3 m_RelativeVelocity; // 0x1C
	internal Rigidbody m_Rigidbody; // 0x28
	internal Collider m_Collider; // 0x30
	internal int m_ContactCount; // 0x38
	internal ContactPoint[] m_ReusedContacts; // 0x40
	internal ContactPoint[] m_LegacyContacts; // 0x48

	// Properties
	public Vector3 relativeVelocity { get; }
	public Collider collider { get; }
	public GameObject gameObject { get; }

	// Methods

	// RVA: 0x2B988E0 Offset: 0x2B988E0 VA: 0x2B988E0
	public Vector3 get_relativeVelocity() { }

	// RVA: 0x2B988EC Offset: 0x2B988EC VA: 0x2B988EC
	public Collider get_collider() { }

	// RVA: 0x2B988F4 Offset: 0x2B988F4 VA: 0x2B988F4
	public GameObject get_gameObject() { }
}

// Namespace: UnityEngine
