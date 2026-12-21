// namespace: Obi
// kind: struct
// source: dump.cs lines 408498-408532

public struct Aabb // TypeDefIndex: 7565
{
	// Fields
	public Vector4 min; // 0x0
	public Vector4 max; // 0x10

	// Properties
	public Vector4 center { get; }
	public Vector4 size { get; }

	// Methods

	// RVA: 0xF465DC Offset: 0xF465DC VA: 0xF465DC
	public Vector4 get_center() { }

	// RVA: 0xF465E4 Offset: 0xF465E4 VA: 0xF465E4
	public Vector4 get_size() { }

	// RVA: 0xF465EC Offset: 0xF465EC VA: 0xF465EC
	public void .ctor(Vector4 min, Vector4 max) { }

	// RVA: 0xF46600 Offset: 0xF46600 VA: 0xF46600
	public void .ctor(Vector4 point) { }

	// RVA: 0xF46614 Offset: 0xF46614 VA: 0xF46614
	public void Encapsulate(Vector4 point) { }

	// RVA: 0xF4661C Offset: 0xF4661C VA: 0xF4661C
	public void Encapsulate(Aabb other) { }

	// RVA: 0xF46648 Offset: 0xF46648 VA: 0xF46648
	public void FromBounds(Bounds bounds, float thickness, bool is2D = False) { }
}

// Namespace: Obi
