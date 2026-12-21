// namespace: UnityEngine
// kind: struct
// source: dump.cs lines 265900-265928

public struct Plane // TypeDefIndex: 3845
{
	// Fields
	internal const int size = 16;
	private Vector3 m_Normal; // 0x0
	private float m_Distance; // 0xC

	// Properties
	public Vector3 normal { get; }

	// Methods

	// RVA: 0xF5B3A4 Offset: 0xF5B3A4 VA: 0xF5B3A4
	public Vector3 get_normal() { }

	// RVA: 0xF5B3B0 Offset: 0xF5B3B0 VA: 0xF5B3B0
	public void .ctor(Vector3 inNormal, Vector3 inPoint) { }

	// RVA: 0xF5B3B8 Offset: 0xF5B3B8 VA: 0xF5B3B8
	public bool GetSide(Vector3 point) { }

	// RVA: 0xF5B3C0 Offset: 0xF5B3C0 VA: 0xF5B3C0
	public bool Raycast(Ray ray, out float enter) { }

	// RVA: 0xF5B3F8 Offset: 0xF5B3F8 VA: 0xF5B3F8 Slot: 3
	public override string ToString() { }
}

// Namespace: UnityEngine
