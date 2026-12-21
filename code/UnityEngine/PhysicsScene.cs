// namespace: UnityEngine
// kind: struct
// source: dump.cs lines 284266-284371

public struct PhysicsScene : IEquatable<PhysicsScene> // TypeDefIndex: 4391
{
	// Fields
	private int m_Handle; // 0x0

	// Methods

	// RVA: 0xF69BFC Offset: 0xF69BFC VA: 0xF69BFC Slot: 3
	public override string ToString() { }

	// RVA: 0xF69C04 Offset: 0xF69C04 VA: 0xF69C04 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF69C0C Offset: 0xF69C0C VA: 0xF69C0C Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0xF69C14 Offset: 0xF69C14 VA: 0xF69C14 Slot: 4
	public bool Equals(PhysicsScene other) { }

	// RVA: 0xF69C24 Offset: 0xF69C24 VA: 0xF69C24
	public bool Raycast(Vector3 origin, Vector3 direction, float maxDistance = Infinity, int layerMask = -5, QueryTriggerInteraction queryTriggerInteraction = 0) { }

	[StaticAccessorAttribute] // RVA: 0xDC016C Offset: 0xDC016C VA: 0xDC016C
	[NativeNameAttribute] // RVA: 0xDC016C Offset: 0xDC016C VA: 0xDC016C
	// RVA: 0x2B9B728 Offset: 0x2B9B728 VA: 0x2B9B728
	private static bool Internal_RaycastTest(PhysicsScene physicsScene, Ray ray, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0xF69C2C Offset: 0xF69C2C VA: 0xF69C2C
	public bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance = Infinity, int layerMask = -5, QueryTriggerInteraction queryTriggerInteraction = 0) { }

	[StaticAccessorAttribute] // RVA: 0xDC01D0 Offset: 0xDC01D0 VA: 0xDC01D0
	[NativeNameAttribute] // RVA: 0xDC01D0 Offset: 0xDC01D0 VA: 0xDC01D0
	// RVA: 0x2B9B818 Offset: 0x2B9B818 VA: 0x2B9B818
	private static bool Internal_Raycast(PhysicsScene physicsScene, Ray ray, float maxDistance, ref RaycastHit hit, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0xF69C34 Offset: 0xF69C34 VA: 0xF69C34
	public int Raycast(Vector3 origin, Vector3 direction, RaycastHit[] raycastHits, float maxDistance = Infinity, int layerMask = -5, QueryTriggerInteraction queryTriggerInteraction = 0) { }

	[NativeNameAttribute] // RVA: 0xDC0234 Offset: 0xDC0234 VA: 0xDC0234
	[StaticAccessorAttribute] // RVA: 0xDC0234 Offset: 0xDC0234 VA: 0xDC0234
	// RVA: 0x2B9B928 Offset: 0x2B9B928 VA: 0x2B9B928
	private static int Internal_RaycastNonAlloc(PhysicsScene physicsScene, Ray ray, RaycastHit[] raycastHits, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	[NativeNameAttribute] // RVA: 0xDC0294 Offset: 0xDC0294 VA: 0xDC0294
	[StaticAccessorAttribute] // RVA: 0xDC0294 Offset: 0xDC0294 VA: 0xDC0294
	// RVA: 0x2B9BA34 Offset: 0x2B9BA34 VA: 0x2B9BA34
	private static bool Query_CapsuleCast(PhysicsScene physicsScene, Vector3 point1, Vector3 point2, float radius, Vector3 direction, float maxDistance, ref RaycastHit hitInfo, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x2B9BB88 Offset: 0x2B9BB88 VA: 0x2B9BB88
	private static bool Internal_CapsuleCast(PhysicsScene physicsScene, Vector3 point1, Vector3 point2, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0xF69C3C Offset: 0xF69C3C VA: 0xF69C3C
	public bool CapsuleCast(Vector3 point1, Vector3 point2, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance = Infinity, int layerMask = -5, QueryTriggerInteraction queryTriggerInteraction = 0) { }

	[StaticAccessorAttribute] // RVA: 0xDC02F8 Offset: 0xDC02F8 VA: 0xDC02F8
	[NativeNameAttribute] // RVA: 0xDC02F8 Offset: 0xDC02F8 VA: 0xDC02F8
	// RVA: 0x2B9BCF0 Offset: 0x2B9BCF0 VA: 0x2B9BCF0
	private static bool Query_SphereCast(PhysicsScene physicsScene, Vector3 origin, float radius, Vector3 direction, float maxDistance, ref RaycastHit hitInfo, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x2B9BE28 Offset: 0x2B9BE28 VA: 0x2B9BE28
	private static bool Internal_SphereCast(PhysicsScene physicsScene, Vector3 origin, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0xF69C5C Offset: 0xF69C5C VA: 0xF69C5C
	public bool SphereCast(Vector3 origin, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance = Infinity, int layerMask = -5, QueryTriggerInteraction queryTriggerInteraction = 0) { }

	[StaticAccessorAttribute] // RVA: 0xDC035C Offset: 0xDC035C VA: 0xDC035C
	[NativeNameAttribute] // RVA: 0xDC035C Offset: 0xDC035C VA: 0xDC035C
	// RVA: 0x2B9BF78 Offset: 0x2B9BF78 VA: 0x2B9BF78
	private static int Internal_SphereCastNonAlloc(PhysicsScene physicsScene, Vector3 origin, float radius, Vector3 direction, RaycastHit[] raycastHits, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0xF69C64 Offset: 0xF69C64 VA: 0xF69C64
	public int SphereCast(Vector3 origin, float radius, Vector3 direction, RaycastHit[] results, float maxDistance = Infinity, int layerMask = -5, QueryTriggerInteraction queryTriggerInteraction = 0) { }

	[NativeNameAttribute] // RVA: 0xDC03BC Offset: 0xDC03BC VA: 0xDC03BC
	[StaticAccessorAttribute] // RVA: 0xDC03BC Offset: 0xDC03BC VA: 0xDC03BC
	// RVA: 0x2B9C0AC Offset: 0x2B9C0AC VA: 0x2B9C0AC
	private static int OverlapSphereNonAlloc_Internal(PhysicsScene physicsScene, Vector3 position, float radius, Collider[] results, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0xF69C6C Offset: 0xF69C6C VA: 0xF69C6C
	public int OverlapSphere(Vector3 position, float radius, Collider[] results, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x2B9B7A0 Offset: 0x2B9B7A0 VA: 0x2B9B7A0
	private static bool Internal_RaycastTest_Injected(ref PhysicsScene physicsScene, ref Ray ray, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x2B9B8A8 Offset: 0x2B9B8A8 VA: 0x2B9B8A8
	private static bool Internal_Raycast_Injected(ref PhysicsScene physicsScene, ref Ray ray, float maxDistance, ref RaycastHit hit, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x2B9B9B4 Offset: 0x2B9B9B4 VA: 0x2B9B9B4
	private static int Internal_RaycastNonAlloc_Injected(ref PhysicsScene physicsScene, ref Ray ray, RaycastHit[] raycastHits, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x2B9BAE8 Offset: 0x2B9BAE8 VA: 0x2B9BAE8
	private static bool Query_CapsuleCast_Injected(ref PhysicsScene physicsScene, ref Vector3 point1, ref Vector3 point2, float radius, ref Vector3 direction, float maxDistance, ref RaycastHit hitInfo, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x2B9BD90 Offset: 0x2B9BD90 VA: 0x2B9BD90
	private static bool Query_SphereCast_Injected(ref PhysicsScene physicsScene, ref Vector3 origin, float radius, ref Vector3 direction, float maxDistance, ref RaycastHit hitInfo, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x2B9C014 Offset: 0x2B9C014 VA: 0x2B9C014
	private static int Internal_SphereCastNonAlloc_Injected(ref PhysicsScene physicsScene, ref Vector3 origin, float radius, ref Vector3 direction, RaycastHit[] raycastHits, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x2B9C134 Offset: 0x2B9C134 VA: 0x2B9C134
	private static int OverlapSphereNonAlloc_Internal_Injected(ref PhysicsScene physicsScene, ref Vector3 position, float radius, Collider[] results, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }
}

// Namespace: UnityEngine
[StaticAccessorAttribute] // RVA: 0xDBFF38 Offset: 0xDBFF38 VA: 0xDBFF38
[NativeHeaderAttribute] // RVA: 0xDBFF38 Offset: 0xDBFF38 VA: 0xDBFF38
