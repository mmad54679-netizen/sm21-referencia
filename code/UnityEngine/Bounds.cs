// namespace: UnityEngine
// kind: struct
// source: dump.cs lines 265784-265873

public struct Bounds : IEquatable<Bounds> // TypeDefIndex: 3843
{
	// Fields
	private Vector3 m_Center; // 0x0
	[NativeNameAttribute] // RVA: 0xDB258C Offset: 0xDB258C VA: 0xDB258C
	private Vector3 m_Extents; // 0xC

	// Properties
	public Vector3 center { get; set; }
	public Vector3 size { get; set; }
	public Vector3 extents { get; set; }
	public Vector3 min { get; set; }
	public Vector3 max { get; set; }

	// Methods

	// RVA: 0xF55D58 Offset: 0xF55D58 VA: 0xF55D58
	public void .ctor(Vector3 center, Vector3 size) { }

	// RVA: 0xF55D60 Offset: 0xF55D60 VA: 0xF55D60 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF55D68 Offset: 0xF55D68 VA: 0xF55D68 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0xF55D70 Offset: 0xF55D70 VA: 0xF55D70 Slot: 4
	public bool Equals(Bounds other) { }

	// RVA: 0xF55DA8 Offset: 0xF55DA8 VA: 0xF55DA8
	public Vector3 get_center() { }

	// RVA: 0xF55DB4 Offset: 0xF55DB4 VA: 0xF55DB4
	public void set_center(Vector3 value) { }

	// RVA: 0xF55DC0 Offset: 0xF55DC0 VA: 0xF55DC0
	public Vector3 get_size() { }

	// RVA: 0xF55DC8 Offset: 0xF55DC8 VA: 0xF55DC8
	public void set_size(Vector3 value) { }

	// RVA: 0xF55DD0 Offset: 0xF55DD0 VA: 0xF55DD0
	public Vector3 get_extents() { }

	// RVA: 0xF55DDC Offset: 0xF55DDC VA: 0xF55DDC
	public void set_extents(Vector3 value) { }

	// RVA: 0xF55DE8 Offset: 0xF55DE8 VA: 0xF55DE8
	public Vector3 get_min() { }

	// RVA: 0xF55DF0 Offset: 0xF55DF0 VA: 0xF55DF0
	public void set_min(Vector3 value) { }

	// RVA: 0xF55DF8 Offset: 0xF55DF8 VA: 0xF55DF8
	public Vector3 get_max() { }

	// RVA: 0xF55E00 Offset: 0xF55E00 VA: 0xF55E00
	public void set_max(Vector3 value) { }

	// RVA: 0x230A220 Offset: 0x230A220 VA: 0x230A220
	public static bool op_Equality(Bounds lhs, Bounds rhs) { }

	// RVA: 0x230A33C Offset: 0x230A33C VA: 0x230A33C
	public static bool op_Inequality(Bounds lhs, Bounds rhs) { }

	// RVA: 0xF55E08 Offset: 0xF55E08 VA: 0xF55E08
	public void SetMinMax(Vector3 min, Vector3 max) { }

	// RVA: 0xF55E10 Offset: 0xF55E10 VA: 0xF55E10
	public void Encapsulate(Vector3 point) { }

	// RVA: 0xF55E18 Offset: 0xF55E18 VA: 0xF55E18
	public void Encapsulate(Bounds bounds) { }

	// RVA: 0xF55E4C Offset: 0xF55E4C VA: 0xF55E4C
	public void Expand(float amount) { }

	// RVA: 0xF55E54 Offset: 0xF55E54 VA: 0xF55E54 Slot: 3
	public override string ToString() { }

	[FreeFunctionAttribute] // RVA: 0xDB5898 Offset: 0xDB5898 VA: 0xDB5898
	// RVA: 0xF55E5C Offset: 0xF55E5C VA: 0xF55E5C
	public Vector3 ClosestPoint(Vector3 point) { }

	// RVA: 0x230A7C0 Offset: 0x230A7C0 VA: 0x230A7C0
	private static void ClosestPoint_Injected(ref Bounds _unity_self, ref Vector3 point, out Vector3 ret) { }
}

// Namespace: UnityEngine
[NativeHeaderAttribute] // RVA: 0xDAD738 Offset: 0xDAD738 VA: 0xDAD738
[StaticAccessorAttribute] // RVA: 0xDAD738 Offset: 0xDAD738 VA: 0xDAD738
