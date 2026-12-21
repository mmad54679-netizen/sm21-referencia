// namespace: UnityEngine
// kind: class
// source: dump.cs lines 284372-284584

public class Physics // TypeDefIndex: 4392
{
	// Properties
	public static Vector3 gravity { get; }
	[NativePropertyAttribute] // RVA: 0xDC1430 Offset: 0xDC1430 VA: 0xDC1430
	public static PhysicsScene defaultPhysicsScene { get; }
	public static bool autoSimulation { get; set; }

	// Methods

	[ThreadSafeAttribute] // RVA: 0xDC041C Offset: 0xDC041C VA: 0xDC041C
	// RVA: 0x2B98E64 Offset: 0x2B98E64 VA: 0x2B98E64
	public static Vector3 get_gravity() { }

	// RVA: 0x2B98EFC Offset: 0x2B98EFC VA: 0x2B98EFC
	public static PhysicsScene get_defaultPhysicsScene() { }

	// RVA: 0x2B98F84 Offset: 0x2B98F84 VA: 0x2B98F84
	public static void IgnoreCollision(Collider collider1, Collider collider2, bool ignore) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDC042C Offset: 0xDC042C VA: 0xDC042C
	// RVA: 0x2B98FDC Offset: 0x2B98FDC VA: 0x2B98FDC
	public static void IgnoreCollision(Collider collider1, Collider collider2) { }

	// RVA: 0x2B99030 Offset: 0x2B99030 VA: 0x2B99030
	public static bool Raycast(Vector3 origin, Vector3 direction, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDC043C Offset: 0xDC043C VA: 0xDC043C
	// RVA: 0x2B9927C Offset: 0x2B9927C VA: 0x2B9927C
	public static bool Raycast(Vector3 origin, Vector3 direction, float maxDistance, int layerMask) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDC044C Offset: 0xDC044C VA: 0xDC044C
	// RVA: 0x2B99344 Offset: 0x2B99344 VA: 0x2B99344
	public static bool Raycast(Vector3 origin, Vector3 direction, float maxDistance) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDC045C Offset: 0xDC045C VA: 0xDC045C
	// RVA: 0x2B99408 Offset: 0x2B99408 VA: 0x2B99408
	public static bool Raycast(Vector3 origin, Vector3 direction) { }

	// RVA: 0x2B994C4 Offset: 0x2B994C4 VA: 0x2B994C4
	public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDC046C Offset: 0xDC046C VA: 0xDC046C
	[ExcludeFromDocsAttribute] // RVA: 0xDC046C Offset: 0xDC046C VA: 0xDC046C
	// RVA: 0x2B99734 Offset: 0x2B99734 VA: 0x2B99734
	public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDC04A4 Offset: 0xDC04A4 VA: 0xDC04A4
	// RVA: 0x2B9980C Offset: 0x2B9980C VA: 0x2B9980C
	public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDC04B4 Offset: 0xDC04B4 VA: 0xDC04B4
	// RVA: 0x2B998D8 Offset: 0x2B998D8 VA: 0x2B998D8
	public static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo) { }

	// RVA: 0x2B9999C Offset: 0x2B9999C VA: 0x2B9999C
	public static bool Raycast(Ray ray, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDC04C4 Offset: 0xDC04C4 VA: 0xDC04C4
	// RVA: 0x2B99A70 Offset: 0x2B99A70 VA: 0x2B99A70
	public static bool Raycast(Ray ray, float maxDistance, int layerMask) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDC04D4 Offset: 0xDC04D4 VA: 0xDC04D4
	// RVA: 0x2B99B40 Offset: 0x2B99B40 VA: 0x2B99B40
	public static bool Raycast(Ray ray, float maxDistance) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDC04E4 Offset: 0xDC04E4 VA: 0xDC04E4
	// RVA: 0x2B99C04 Offset: 0x2B99C04 VA: 0x2B99C04
	public static bool Raycast(Ray ray) { }

	// RVA: 0x2B99CC8 Offset: 0x2B99CC8 VA: 0x2B99CC8
	public static bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDC04F4 Offset: 0xDC04F4 VA: 0xDC04F4
	// RVA: 0x2B99DAC Offset: 0x2B99DAC VA: 0x2B99DAC
	public static bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance, int layerMask) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDC0504 Offset: 0xDC0504 VA: 0xDC0504
	// RVA: 0x2B99E34 Offset: 0x2B99E34 VA: 0x2B99E34
	public static bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDC0514 Offset: 0xDC0514 VA: 0xDC0514
	// RVA: 0x2B99F08 Offset: 0x2B99F08 VA: 0x2B99F08
	public static bool Raycast(Ray ray, out RaycastHit hitInfo) { }

	// RVA: 0x2B99FDC Offset: 0x2B99FDC VA: 0x2B99FDC
	public static bool CapsuleCast(Vector3 point1, Vector3 point2, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x2B9A0DC Offset: 0x2B9A0DC VA: 0x2B9A0DC
	public static bool SphereCast(Vector3 origin, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDC0524 Offset: 0xDC0524 VA: 0xDC0524
	// RVA: 0x2B9A1BC Offset: 0x2B9A1BC VA: 0x2B9A1BC
	public static bool SphereCast(Vector3 origin, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask) { }

	// RVA: 0x2B9A1C4 Offset: 0x2B9A1C4 VA: 0x2B9A1C4
	public static bool SphereCast(Ray ray, float radius, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDC0534 Offset: 0xDC0534 VA: 0xDC0534
	// RVA: 0x2B9A260 Offset: 0x2B9A260 VA: 0x2B9A260
	public static bool SphereCast(Ray ray, float radius, out RaycastHit hitInfo, float maxDistance, int layerMask) { }

	[NativeNameAttribute] // RVA: 0xDC0544 Offset: 0xDC0544 VA: 0xDC0544
	[StaticAccessorAttribute] // RVA: 0xDC0544 Offset: 0xDC0544 VA: 0xDC0544
	// RVA: 0x2B9A298 Offset: 0x2B9A298 VA: 0x2B9A298
	private static RaycastHit[] Internal_RaycastAll(PhysicsScene physicsScene, Ray ray, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x2B9A384 Offset: 0x2B9A384 VA: 0x2B9A384
	public static RaycastHit[] RaycastAll(Vector3 origin, Vector3 direction, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDC05A8 Offset: 0xDC05A8 VA: 0xDC05A8
	// RVA: 0x2B9A530 Offset: 0x2B9A530 VA: 0x2B9A530
	public static RaycastHit[] RaycastAll(Vector3 origin, Vector3 direction, float maxDistance, int layerMask) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDC05B8 Offset: 0xDC05B8 VA: 0xDC05B8
	// RVA: 0x2B9A538 Offset: 0x2B9A538 VA: 0x2B9A538
	public static RaycastHit[] RaycastAll(Vector3 origin, Vector3 direction, float maxDistance) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDC05C8 Offset: 0xDC05C8 VA: 0xDC05C8
	// RVA: 0x2B9A544 Offset: 0x2B9A544 VA: 0x2B9A544
	public static RaycastHit[] RaycastAll(Vector3 origin, Vector3 direction) { }

	// RVA: 0x2B9A558 Offset: 0x2B9A558 VA: 0x2B9A558
	public static RaycastHit[] RaycastAll(Ray ray, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDC05D8 Offset: 0xDC05D8 VA: 0xDC05D8
	[RequiredByNativeCodeAttribute] // RVA: 0xDC05D8 Offset: 0xDC05D8 VA: 0xDC05D8
	// RVA: 0x2B9A5DC Offset: 0x2B9A5DC VA: 0x2B9A5DC
	public static RaycastHit[] RaycastAll(Ray ray, float maxDistance, int layerMask) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDC0610 Offset: 0xDC0610 VA: 0xDC0610
	// RVA: 0x2B9A654 Offset: 0x2B9A654 VA: 0x2B9A654
	public static RaycastHit[] RaycastAll(Ray ray, float maxDistance) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDC0620 Offset: 0xDC0620 VA: 0xDC0620
	// RVA: 0x2B9A6C8 Offset: 0x2B9A6C8 VA: 0x2B9A6C8
	public static RaycastHit[] RaycastAll(Ray ray) { }

	// RVA: 0x2B9A73C Offset: 0x2B9A73C VA: 0x2B9A73C
	public static int RaycastNonAlloc(Ray ray, RaycastHit[] results, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDC0630 Offset: 0xDC0630 VA: 0xDC0630
	[ExcludeFromDocsAttribute] // RVA: 0xDC0630 Offset: 0xDC0630 VA: 0xDC0630
	// RVA: 0x2B9A92C Offset: 0x2B9A92C VA: 0x2B9A92C
	public static int RaycastNonAlloc(Ray ray, RaycastHit[] results, float maxDistance, int layerMask) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDC0668 Offset: 0xDC0668 VA: 0xDC0668
	// RVA: 0x2B9AA00 Offset: 0x2B9AA00 VA: 0x2B9AA00
	public static int RaycastNonAlloc(Ray ray, RaycastHit[] results, float maxDistance) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDC0678 Offset: 0xDC0678 VA: 0xDC0678
	// RVA: 0x2B9AAD0 Offset: 0x2B9AAD0 VA: 0x2B9AAD0
	public static int RaycastNonAlloc(Ray ray, RaycastHit[] results) { }

	// RVA: 0x2B9ABA0 Offset: 0x2B9ABA0 VA: 0x2B9ABA0
	public static int RaycastNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDC0688 Offset: 0xDC0688 VA: 0xDC0688
	// RVA: 0x2B9AC78 Offset: 0x2B9AC78 VA: 0x2B9AC78
	public static int RaycastNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results, float maxDistance, int layerMask) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDC0698 Offset: 0xDC0698 VA: 0xDC0698
	// RVA: 0x2B9AD4C Offset: 0x2B9AD4C VA: 0x2B9AD4C
	public static int RaycastNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results, float maxDistance) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDC06A8 Offset: 0xDC06A8 VA: 0xDC06A8
	// RVA: 0x2B9AE14 Offset: 0x2B9AE14 VA: 0x2B9AE14
	public static int RaycastNonAlloc(Vector3 origin, Vector3 direction, RaycastHit[] results) { }

	[NativeNameAttribute] // RVA: 0xDC06B8 Offset: 0xDC06B8 VA: 0xDC06B8
	// RVA: 0x2B9AED4 Offset: 0x2B9AED4 VA: 0x2B9AED4
	internal static void Simulate_Internal(PhysicsScene physicsScene, float step) { }

	// RVA: 0x2B9AF80 Offset: 0x2B9AF80 VA: 0x2B9AF80
	public static void Simulate(float step) { }

	// RVA: 0x2B9B09C Offset: 0x2B9B09C VA: 0x2B9B09C
	public static bool get_autoSimulation() { }

	// RVA: 0x2B9B0D0 Offset: 0x2B9B0D0 VA: 0x2B9B0D0
	public static void set_autoSimulation(bool value) { }

	[StaticAccessorAttribute] // RVA: 0xDC06F0 Offset: 0xDC06F0 VA: 0xDC06F0
	[NativeNameAttribute] // RVA: 0xDC06F0 Offset: 0xDC06F0 VA: 0xDC06F0
	// RVA: 0x2B9B110 Offset: 0x2B9B110 VA: 0x2B9B110
	private static bool Query_ComputePenetration(Collider colliderA, Vector3 positionA, Quaternion rotationA, Collider colliderB, Vector3 positionB, Quaternion rotationB, ref Vector3 direction, ref float distance) { }

	// RVA: 0x2B9B258 Offset: 0x2B9B258 VA: 0x2B9B258
	public static bool ComputePenetration(Collider colliderA, Vector3 positionA, Quaternion rotationA, Collider colliderB, Vector3 positionB, Quaternion rotationB, out Vector3 direction, out float distance) { }

	// RVA: 0x2B9B360 Offset: 0x2B9B360 VA: 0x2B9B360
	public static int OverlapSphereNonAlloc(Vector3 position, float radius, Collider[] results, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x2B9B40C Offset: 0x2B9B40C VA: 0x2B9B40C
	public static int SphereCastNonAlloc(Vector3 origin, float radius, Vector3 direction, RaycastHit[] results, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x2B98EBC Offset: 0x2B98EBC VA: 0x2B98EBC
	private static void get_gravity_Injected(out Vector3 ret) { }

	// RVA: 0x2B98F44 Offset: 0x2B98F44 VA: 0x2B98F44
	private static void get_defaultPhysicsScene_Injected(out PhysicsScene ret) { }

	// RVA: 0x2B9A30C Offset: 0x2B9A30C VA: 0x2B9A30C
	private static RaycastHit[] Internal_RaycastAll_Injected(ref PhysicsScene physicsScene, ref Ray ray, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction) { }

	// RVA: 0x2B9AF30 Offset: 0x2B9AF30 VA: 0x2B9AF30
	private static void Simulate_Internal_Injected(ref PhysicsScene physicsScene, float step) { }

	// RVA: 0x2B9B1C0 Offset: 0x2B9B1C0 VA: 0x2B9B1C0
	private static bool Query_ComputePenetration_Injected(Collider colliderA, ref Vector3 positionA, ref Quaternion rotationA, Collider colliderB, ref Vector3 positionB, ref Quaternion rotationB, ref Vector3 direction, ref float distance) { }
}

// Namespace: 
