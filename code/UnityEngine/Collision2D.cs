// namespace: UnityEngine
// kind: class
// source: dump.cs lines 290414-290451

public class Collision2D // TypeDefIndex: 4538
{
	// Fields
	internal int m_Collider; // 0x10
	internal int m_OtherCollider; // 0x14
	internal int m_Rigidbody; // 0x18
	internal int m_OtherRigidbody; // 0x1C
	internal Vector2 m_RelativeVelocity; // 0x20
	internal int m_Enabled; // 0x28
	internal int m_ContactCount; // 0x2C
	internal ContactPoint2D[] m_ReusedContacts; // 0x30
	internal ContactPoint2D[] m_LegacyContacts; // 0x38

	// Properties
	public Collider2D collider { get; }
	public Rigidbody2D rigidbody { get; }
	public GameObject gameObject { get; }
	public Vector2 relativeVelocity { get; }

	// Methods

	// RVA: 0x2BAC758 Offset: 0x2BAC758 VA: 0x2BAC758
	public Collider2D get_collider() { }

	// RVA: 0x2BAC808 Offset: 0x2BAC808 VA: 0x2BAC808
	public Rigidbody2D get_rigidbody() { }

	// RVA: 0x2BAC894 Offset: 0x2BAC894 VA: 0x2BAC894
	public GameObject get_gameObject() { }

	// RVA: 0x2BAC938 Offset: 0x2BAC938 VA: 0x2BAC938
	public Vector2 get_relativeVelocity() { }
}

// Namespace: UnityEngine
[NativeHeaderAttribute] // RVA: 0xDD0BE0 Offset: 0xDD0BE0 VA: 0xDD0BE0
[RequiredByNativeCodeAttribute] // RVA: 0xDD0BE0 Offset: 0xDD0BE0 VA: 0xDD0BE0
[NativeClassAttribute] // RVA: 0xDD0BE0 Offset: 0xDD0BE0 VA: 0xDD0BE0
