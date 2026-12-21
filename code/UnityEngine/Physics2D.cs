// namespace: UnityEngine
// kind: class
// source: dump.cs lines 290230-290330

public class Physics2D // TypeDefIndex: 4533
{
	// Fields
	private static List<Rigidbody2D> m_LastDisabledRigidbody2D; // 0x0

	// Properties
	public static PhysicsScene2D defaultPhysicsScene { get; }
	[StaticAccessorAttribute] // RVA: 0xDD1D84 Offset: 0xDD1D84 VA: 0xDD1D84
	public static bool queriesHitTriggers { get; }

	// Methods

	// RVA: 0x2BACE54 Offset: 0x2BACE54 VA: 0x2BACE54
	public static PhysicsScene2D get_defaultPhysicsScene() { }

	// RVA: 0x2BACDA0 Offset: 0x2BACDA0 VA: 0x2BACDA0
	public static bool get_queriesHitTriggers() { }

	[ExcludeFromDocsAttribute] // RVA: 0xDD1784 Offset: 0xDD1784 VA: 0xDD1784
	// RVA: 0x2BACE5C Offset: 0x2BACE5C VA: 0x2BACE5C
	public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDD1794 Offset: 0xDD1794 VA: 0xDD1794
	// RVA: 0x2BAD004 Offset: 0x2BAD004 VA: 0x2BAD004
	public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDD17A4 Offset: 0xDD17A4 VA: 0xDD17A4
	[RequiredByNativeCodeAttribute] // RVA: 0xDD17A4 Offset: 0xDD17A4 VA: 0xDD17A4
	// RVA: 0x2BAD0E8 Offset: 0x2BAD0E8 VA: 0x2BAD0E8
	public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDD17DC Offset: 0xDD17DC VA: 0xDD17DC
	// RVA: 0x2BAD290 Offset: 0x2BAD290 VA: 0x2BAD290
	public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask, float minDepth) { }

	// RVA: 0x2BAD3D0 Offset: 0x2BAD3D0 VA: 0x2BAD3D0
	public static RaycastHit2D Raycast(Vector2 origin, Vector2 direction, float distance, int layerMask, float minDepth, float maxDepth) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDD17EC Offset: 0xDD17EC VA: 0xDD17EC
	// RVA: 0x2BAD518 Offset: 0x2BAD518 VA: 0x2BAD518
	public static int Raycast(Vector2 origin, Vector2 direction, ContactFilter2D contactFilter, RaycastHit2D[] results) { }

	// RVA: 0x2BAD618 Offset: 0x2BAD618 VA: 0x2BAD618
	public static int Raycast(Vector2 origin, Vector2 direction, ContactFilter2D contactFilter, RaycastHit2D[] results, float distance) { }

	// RVA: 0x2BAD6EC Offset: 0x2BAD6EC VA: 0x2BAD6EC
	public static int Raycast(Vector2 origin, Vector2 direction, ContactFilter2D contactFilter, List<RaycastHit2D> results, float distance = Infinity) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDD17FC Offset: 0xDD17FC VA: 0xDD17FC
	// RVA: 0x2BAD7F4 Offset: 0x2BAD7F4 VA: 0x2BAD7F4
	public static int RaycastNonAlloc(Vector2 origin, Vector2 direction, RaycastHit2D[] results) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDD180C Offset: 0xDD180C VA: 0xDD180C
	// RVA: 0x2BAD95C Offset: 0x2BAD95C VA: 0x2BAD95C
	public static RaycastHit2D[] RaycastAll(Vector2 origin, Vector2 direction) { }

	[StaticAccessorAttribute] // RVA: 0xDD181C Offset: 0xDD181C VA: 0xDD181C
	[NativeMethodAttribute] // RVA: 0xDD181C Offset: 0xDD181C VA: 0xDD181C
	// RVA: 0x2BADA44 Offset: 0x2BADA44 VA: 0x2BADA44
	private static RaycastHit2D[] RaycastAll_Internal(PhysicsScene2D physicsScene, Vector2 origin, Vector2 direction, float distance, ContactFilter2D contactFilter) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDD1880 Offset: 0xDD1880 VA: 0xDD1880
	// RVA: 0x2BADB74 Offset: 0x2BADB74 VA: 0x2BADB74
	public static RaycastHit2D[] GetRayIntersectionAll(Ray ray) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDD1890 Offset: 0xDD1890 VA: 0xDD1890
	// RVA: 0x2BADCF0 Offset: 0x2BADCF0 VA: 0x2BADCF0
	public static RaycastHit2D[] GetRayIntersectionAll(Ray ray, float distance) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDD18A0 Offset: 0xDD18A0 VA: 0xDD18A0
	// RVA: 0x2BADDAC Offset: 0x2BADDAC VA: 0x2BADDAC
	public static RaycastHit2D[] GetRayIntersectionAll(Ray ray, float distance, int layerMask) { }

	[StaticAccessorAttribute] // RVA: 0xDD18B0 Offset: 0xDD18B0 VA: 0xDD18B0
	[NativeMethodAttribute] // RVA: 0xDD18B0 Offset: 0xDD18B0 VA: 0xDD18B0
	// RVA: 0x2BADC30 Offset: 0x2BADC30 VA: 0x2BADC30
	private static RaycastHit2D[] GetRayIntersectionAll_Internal(PhysicsScene2D physicsScene, Vector3 origin, Vector3 direction, float distance, int layerMask) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDD1914 Offset: 0xDD1914 VA: 0xDD1914
	// RVA: 0x2BADEEC Offset: 0x2BADEEC VA: 0x2BADEEC
	public static int GetRayIntersectionNonAlloc(Ray ray, RaycastHit2D[] results) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDD1924 Offset: 0xDD1924 VA: 0xDD1924
	// RVA: 0x2BAE024 Offset: 0x2BAE024 VA: 0x2BAE024
	public static int GetRayIntersectionNonAlloc(Ray ray, RaycastHit2D[] results, float distance) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDD1934 Offset: 0xDD1934 VA: 0xDD1934
	// RVA: 0x2BAE0D4 Offset: 0x2BAE0D4 VA: 0x2BAE0D4
	public static int GetRayIntersectionNonAlloc(Ray ray, RaycastHit2D[] results, float distance, int layerMask) { }

	// RVA: 0x2BAE188 Offset: 0x2BAE188 VA: 0x2BAE188
	private static void .cctor() { }

	// RVA: 0x2BADAFC Offset: 0x2BADAFC VA: 0x2BADAFC
	private static RaycastHit2D[] RaycastAll_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector2 origin, ref Vector2 direction, float distance, ref ContactFilter2D contactFilter) { }

	// RVA: 0x2BADE74 Offset: 0x2BADE74 VA: 0x2BADE74
	private static RaycastHit2D[] GetRayIntersectionAll_Internal_Injected(ref PhysicsScene2D physicsScene, ref Vector3 origin, ref Vector3 direction, float distance, int layerMask) { }
}

// Namespace: UnityEngine
