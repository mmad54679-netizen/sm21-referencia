// namespace: UnityEngine
// kind: class
// source: dump.cs lines 284015-284073

public class Collider : Component // TypeDefIndex: 4382
{
	// Properties
	public bool enabled { get; set; }
	public Rigidbody attachedRigidbody { get; }
	public bool isTrigger { get; set; }
	public float contactOffset { get; }
	public Bounds bounds { get; }
	public PhysicMaterial material { set; }

	// Methods

	// RVA: 0x2B98398 Offset: 0x2B98398 VA: 0x2B98398
	public bool get_enabled() { }

	// RVA: 0x2B983D8 Offset: 0x2B983D8 VA: 0x2B983D8
	public void set_enabled(bool value) { }

	[NativeMethodAttribute] // RVA: 0xDC00FC Offset: 0xDC00FC VA: 0xDC00FC
	// RVA: 0x2B98428 Offset: 0x2B98428 VA: 0x2B98428
	public Rigidbody get_attachedRigidbody() { }

	// RVA: 0x2B98468 Offset: 0x2B98468 VA: 0x2B98468
	public bool get_isTrigger() { }

	// RVA: 0x2B984A8 Offset: 0x2B984A8 VA: 0x2B984A8
	public void set_isTrigger(bool value) { }

	// RVA: 0x2B984F8 Offset: 0x2B984F8 VA: 0x2B984F8
	public float get_contactOffset() { }

	// RVA: 0x2B98538 Offset: 0x2B98538 VA: 0x2B98538
	public Vector3 ClosestPoint(Vector3 position) { }

	// RVA: 0x2B985FC Offset: 0x2B985FC VA: 0x2B985FC
	public Bounds get_bounds() { }

	[NativeMethodAttribute] // RVA: 0xDC0134 Offset: 0xDC0134 VA: 0xDC0134
	// RVA: 0x2B986B8 Offset: 0x2B986B8 VA: 0x2B986B8
	public void set_material(PhysicMaterial value) { }

	// RVA: 0x2B98708 Offset: 0x2B98708 VA: 0x2B98708
	private RaycastHit Raycast(Ray ray, float maxDistance, ref bool hasHit) { }

	// RVA: 0x2B98824 Offset: 0x2B98824 VA: 0x2B98824
	public bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance) { }

	// RVA: 0x2B985A4 Offset: 0x2B985A4 VA: 0x2B985A4
	private void ClosestPoint_Injected(ref Vector3 position, out Vector3 ret) { }

	// RVA: 0x2B98668 Offset: 0x2B98668 VA: 0x2B98668
	private void get_bounds_Injected(out Bounds ret) { }

	// RVA: 0x2B987AC Offset: 0x2B987AC VA: 0x2B987AC
	private void Raycast_Injected(ref Ray ray, float maxDistance, ref bool hasHit, out RaycastHit ret) { }
}

// Namespace: UnityEngine
[NativeHeaderAttribute] // RVA: 0xDBFC1C Offset: 0xDBFC1C VA: 0xDBFC1C
