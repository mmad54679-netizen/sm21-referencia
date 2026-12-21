// namespace: UnityEngine
// kind: class
// source: dump.cs lines 290716-290747

public sealed class PolygonCollider2D : Collider2D // TypeDefIndex: 4547
{
	// Properties
	public int pathCount { get; }

	// Methods

	[NativeMethodAttribute] // RVA: 0xDD197C Offset: 0xDD197C VA: 0xDD197C
	// RVA: 0x2BAE7AC Offset: 0x2BAE7AC VA: 0x2BAE7AC
	public int GetTotalPointCount() { }

	// RVA: 0x2BAE7EC Offset: 0x2BAE7EC VA: 0x2BAE7EC
	public int get_pathCount() { }

	// RVA: 0x2BAE82C Offset: 0x2BAE82C VA: 0x2BAE82C
	public Vector2[] GetPath(int index) { }

	[NativeMethodAttribute] // RVA: 0xDD19B4 Offset: 0xDD19B4 VA: 0xDD19B4
	// RVA: 0x2BAE968 Offset: 0x2BAE968 VA: 0x2BAE968
	private Vector2[] GetPath_Internal(int index) { }

	// RVA: 0x2BAE9B8 Offset: 0x2BAE9B8 VA: 0x2BAE9B8
	public void SetPath(int index, Vector2[] points) { }

	[NativeMethodAttribute] // RVA: 0xDD19EC Offset: 0xDD19EC VA: 0xDD19EC
	// RVA: 0x2BAEAB0 Offset: 0x2BAEAB0 VA: 0x2BAEAB0
	private void SetPath_Internal(int index, Vector2[] points) { }
}

// Namespace: UnityEngine
[RequireComponent] // RVA: 0xDD0F4C Offset: 0xDD0F4C VA: 0xDD0F4C
[NativeHeaderAttribute] // RVA: 0xDD0F4C Offset: 0xDD0F4C VA: 0xDD0F4C
