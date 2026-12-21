// namespace: UnityEngine
// kind: struct
// source: dump.cs lines 283808-283864

public struct RaycastHit // TypeDefIndex: 4380
{
	// Fields
	[NativeNameAttribute] // RVA: 0xDBFF9C Offset: 0xDBFF9C VA: 0xDBFF9C
	internal Vector3 m_Point; // 0x0
	[NativeNameAttribute] // RVA: 0xDBFFD4 Offset: 0xDBFFD4 VA: 0xDBFFD4
	internal Vector3 m_Normal; // 0xC
	[NativeNameAttribute] // RVA: 0xDC000C Offset: 0xDC000C VA: 0xDC000C
	internal uint m_FaceID; // 0x18
	[NativeNameAttribute] // RVA: 0xDC0044 Offset: 0xDC0044 VA: 0xDC0044
	internal float m_Distance; // 0x1C
	[NativeNameAttribute] // RVA: 0xDC007C Offset: 0xDC007C VA: 0xDC007C
	internal Vector2 m_UV; // 0x20
	[NativeNameAttribute] // RVA: 0xDC00B4 Offset: 0xDC00B4 VA: 0xDC00B4
	internal int m_Collider; // 0x28

	// Properties
	public Collider collider { get; }
	public Vector3 point { get; set; }
	public Vector3 normal { get; set; }
	public float distance { get; set; }
	public Transform transform { get; }
	public Rigidbody rigidbody { get; }

	// Methods

	// RVA: 0xF69C74 Offset: 0xF69C74 VA: 0xF69C74
	public Collider get_collider() { }

	// RVA: 0xF69C7C Offset: 0xF69C7C VA: 0xF69C7C
	public Vector3 get_point() { }

	// RVA: 0xF69C88 Offset: 0xF69C88 VA: 0xF69C88
	public void set_point(Vector3 value) { }

	// RVA: 0xF69C94 Offset: 0xF69C94 VA: 0xF69C94
	public Vector3 get_normal() { }

	// RVA: 0xF69CA0 Offset: 0xF69CA0 VA: 0xF69CA0
	public void set_normal(Vector3 value) { }

	// RVA: 0xF69CAC Offset: 0xF69CAC VA: 0xF69CAC
	public float get_distance() { }

	// RVA: 0xF69CB4 Offset: 0xF69CB4 VA: 0xF69CB4
	public void set_distance(float value) { }

	// RVA: 0xF69CBC Offset: 0xF69CBC VA: 0xF69CBC
	public Transform get_transform() { }

	// RVA: 0xF69CC4 Offset: 0xF69CC4 VA: 0xF69CC4
	public Rigidbody get_rigidbody() { }
}

// Namespace: UnityEngine
[RequireComponent] // RVA: 0xDBFAFC Offset: 0xDBFAFC VA: 0xDBFAFC
[NativeHeaderAttribute] // RVA: 0xDBFAFC Offset: 0xDBFAFC VA: 0xDBFAFC
