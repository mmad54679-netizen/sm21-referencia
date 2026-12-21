// namespace: UnityEngine
// kind: struct
// source: dump.cs lines 290155-290229

public struct PhysicsScene2D : IEquatable<PhysicsScene2D> // TypeDefIndex: 4532
{
	// Fields
	private int m_Handle; // 0x0

	// Methods

	// RVA: 0xF6B53C Offset: 0xF6B53C VA: 0xF6B53C Slot: 3
	public override string ToString() { }

	// RVA: 0xF6B544 Offset: 0xF6B544 VA: 0xF6B544 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF6B54C Offset: 0xF6B54C VA: 0xF6B54C Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0xF6B554 Offset: 0xF6B554 VA: 0xF6B554 Slot: 4
	public bool Equals(PhysicsScene2D other) { }

	// RVA: 0xF6B564 Offset: 0xF6B564 VA: 0xF6B564
	public RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask = -5) { }

	// RVA: 0xF6B56C Offset: 0xF6B56C VA: 0xF6B56C
	public RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter) { }

	[NativeMethodAttribute] // RVA: 0xDD15F4 Offset: 0xDD15F4 VA: 0xDD15F4
	[StaticAccessorAttribute] // RVA: 0xDD15F4 Offset: 0xDD15F4 VA: 0xDD15F4
	// RVA: 0x2BAE378 Offset: 0x2BAE378 VA: 0x2BAE378
	private static RaycastHit2D Raycast_Internal(PhysicsScene2D physicsScene, Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter) { }

	// RVA: 0xF6B5E4 Offset: 0xF6B5E4 VA: 0xF6B5E4
	public int Raycast(Vector2 origin, Vector2 direction, float distance, RaycastHit2D[] results, int layerMask = -5) { }

	// RVA: 0xF6B5EC Offset: 0xF6B5EC VA: 0xF6B5EC
	public int Raycast(Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, RaycastHit2D[] results) { }

	[StaticAccessorAttribute] // RVA: 0xDD1658 Offset: 0xDD1658 VA: 0xDD1658
	[NativeMethodAttribute] // RVA: 0xDD1658 Offset: 0xDD1658 VA: 0xDD1658
	// RVA: 0x2BAE498 Offset: 0x2BAE498 VA: 0x2BAE498
	private static int RaycastArray_Internal(PhysicsScene2D physicsScene, Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, RaycastHit2D[] results) { }

	// RVA: 0xF6B630 Offset: 0xF6B630 VA: 0xF6B630
	public int Raycast(Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, List<RaycastHit2D> results) { }

	[StaticAccessorAttribute] // RVA: 0xDD16BC Offset: 0xDD16BC VA: 0xDD16BC
	[NativeMethodAttribute] // RVA: 0xDD16BC Offset: 0xDD16BC VA: 0xDD16BC
	// RVA: 0x2BAE59C Offset: 0x2BAE59C VA: 0x2BAE59C
	private static int RaycastList_Internal(PhysicsScene2D physicsScene, Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter, List<RaycastHit2D> results) { }

	// RVA: 0xF6B674 Offset: 0xF6B674 VA: 0xF6B674
	public int GetRayIntersection(Ray ray, float distance, RaycastHit2D[] results, int layerMask = -5) { }

	[NativeMethodAttribute] // RVA: 0xDD1720 Offset: 0xDD1720 VA: 0xDD1720
	[StaticAccessorAttribute] // RVA: 0xDD1720 Offset: 0xDD1720 VA: 0xDD1720
	// RVA: 0x2BAE6A0 Offset: 0x2BAE6A0 VA: 0x2BAE6A0
	private static int GetRayIntersectionArray_Internal(PhysicsScene2D physicsScene, Vector3 origin, Vector3 direction, float distance, int layerMask, RaycastHit2D[] results) { }

	// RVA: 0x2BAE418 Offset: 0x2BAE418 VA: 0x2BAE418
	private static void Raycast_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 origin, ref Vector2 direction, float distance, ref ContactFilter2D contactFilter, out RaycastHit2D ret) { }

	// RVA: 0x2BAE51C Offset: 0x2BAE51C VA: 0x2BAE51C
	private static int RaycastArray_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 origin, ref Vector2 direction, float distance, ref ContactFilter2D contactFilter, RaycastHit2D[] results) { }

	// RVA: 0x2BAE620 Offset: 0x2BAE620 VA: 0x2BAE620
	private static int RaycastList_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 origin, ref Vector2 direction, float distance, ref ContactFilter2D contactFilter, List<RaycastHit2D> results) { }

	// RVA: 0x2BAE72C Offset: 0x2BAE72C VA: 0x2BAE72C
	private static int GetRayIntersectionArray_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector3 origin, ref Vector3 direction, float distance, int layerMask, RaycastHit2D[] results) { }
}

// Namespace: UnityEngine
[NativeHeaderAttribute] // RVA: 0xDD0A70 Offset: 0xDD0A70 VA: 0xDD0A70
[StaticAccessorAttribute] // RVA: 0xDD0A70 Offset: 0xDD0A70 VA: 0xDD0A70
[NativeHeaderAttribute] // RVA: 0xDD0A70 Offset: 0xDD0A70 VA: 0xDD0A70
[NativeHeaderAttribute] // RVA: 0xDD0A70 Offset: 0xDD0A70 VA: 0xDD0A70
