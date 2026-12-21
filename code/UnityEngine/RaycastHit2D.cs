// namespace: UnityEngine
// kind: struct
// source: dump.cs lines 290483-290530

public struct RaycastHit2D // TypeDefIndex: 4540
{
	// Fields
	[NativeNameAttribute] // RVA: 0xDD14A4 Offset: 0xDD14A4 VA: 0xDD14A4
	private Vector2 m_Centroid; // 0x0
	[NativeNameAttribute] // RVA: 0xDD14DC Offset: 0xDD14DC VA: 0xDD14DC
	private Vector2 m_Point; // 0x8
	[NativeNameAttribute] // RVA: 0xDD1514 Offset: 0xDD1514 VA: 0xDD1514
	private Vector2 m_Normal; // 0x10
	[NativeNameAttribute] // RVA: 0xDD154C Offset: 0xDD154C VA: 0xDD154C
	private float m_Distance; // 0x18
	[NativeNameAttribute] // RVA: 0xDD1584 Offset: 0xDD1584 VA: 0xDD1584
	private float m_Fraction; // 0x1C
	[NativeNameAttribute] // RVA: 0xDD15BC Offset: 0xDD15BC VA: 0xDD15BC
	private int m_Collider; // 0x20

	// Properties
	public Vector2 point { get; }
	public Vector2 normal { get; }
	public float distance { get; }
	public Collider2D collider { get; }
	public Rigidbody2D rigidbody { get; }
	public Transform transform { get; }

	// Methods

	// RVA: 0xF6B6A8 Offset: 0xF6B6A8 VA: 0xF6B6A8
	public Vector2 get_point() { }

	// RVA: 0xF6B6B0 Offset: 0xF6B6B0 VA: 0xF6B6B0
	public Vector2 get_normal() { }

	// RVA: 0xF6B6B8 Offset: 0xF6B6B8 VA: 0xF6B6B8
	public float get_distance() { }

	// RVA: 0xF6B6C0 Offset: 0xF6B6C0 VA: 0xF6B6C0
	public Collider2D get_collider() { }

	// RVA: 0xF6B6C8 Offset: 0xF6B6C8 VA: 0xF6B6C8
	public Rigidbody2D get_rigidbody() { }

	// RVA: 0xF6B6D0 Offset: 0xF6B6D0 VA: 0xF6B6D0
	public Transform get_transform() { }
}

// Namespace: UnityEngine
[RequireComponent] // RVA: 0xDD0D08 Offset: 0xDD0D08 VA: 0xDD0D08
[NativeHeaderAttribute] // RVA: 0xDD0D08 Offset: 0xDD0D08 VA: 0xDD0D08
