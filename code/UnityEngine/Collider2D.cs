// namespace: UnityEngine
// kind: class
// source: dump.cs lines 290596-290649

public class Collider2D : Behaviour // TypeDefIndex: 4542
{
	// Properties
	public bool isTrigger { get; set; }
	public bool usedByEffector { get; set; }
	public Vector2 offset { get; set; }
	public Rigidbody2D attachedRigidbody { get; }
	public Bounds bounds { get; }

	// Methods

	// RVA: 0x2BAC348 Offset: 0x2BAC348 VA: 0x2BAC348
	public bool get_isTrigger() { }

	// RVA: 0x2BAC388 Offset: 0x2BAC388 VA: 0x2BAC388
	public void set_isTrigger(bool value) { }

	// RVA: 0x2BAC3D8 Offset: 0x2BAC3D8 VA: 0x2BAC3D8
	public bool get_usedByEffector() { }

	// RVA: 0x2BAC418 Offset: 0x2BAC418 VA: 0x2BAC418
	public void set_usedByEffector(bool value) { }

	// RVA: 0x2BAC468 Offset: 0x2BAC468 VA: 0x2BAC468
	public Vector2 get_offset() { }

	// RVA: 0x2BAC510 Offset: 0x2BAC510 VA: 0x2BAC510
	public void set_offset(Vector2 value) { }

	[NativeMethodAttribute] // RVA: 0xDD1944 Offset: 0xDD1944 VA: 0xDD1944
	// RVA: 0x2BAC5B4 Offset: 0x2BAC5B4 VA: 0x2BAC5B4
	public Rigidbody2D get_attachedRigidbody() { }

	// RVA: 0x2BAC5F4 Offset: 0x2BAC5F4 VA: 0x2BAC5F4
	public Bounds get_bounds() { }

	// RVA: 0x2BAC6B0 Offset: 0x2BAC6B0 VA: 0x2BAC6B0
	public bool OverlapPoint(Vector2 point) { }

	// RVA: 0x2BAC4C0 Offset: 0x2BAC4C0 VA: 0x2BAC4C0
	private void get_offset_Injected(out Vector2 ret) { }

	// RVA: 0x2BAC564 Offset: 0x2BAC564 VA: 0x2BAC564
	private void set_offset_Injected(ref Vector2 value) { }

	// RVA: 0x2BAC660 Offset: 0x2BAC660 VA: 0x2BAC660
	private void get_bounds_Injected(out Bounds ret) { }

	// RVA: 0x2BAC708 Offset: 0x2BAC708 VA: 0x2BAC708
	private bool OverlapPoint_Injected(ref Vector2 point) { }
}

// Namespace: UnityEngine
[NativeHeaderAttribute] // RVA: 0xDD0E34 Offset: 0xDD0E34 VA: 0xDD0E34
