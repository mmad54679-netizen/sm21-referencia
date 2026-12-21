// namespace: UnityEngine.AI
// kind: class
// source: dump.cs lines 292893-292920

public static class NavMesh // TypeDefIndex: 4621
{
	// Fields
	public static NavMesh.OnNavMeshPreUpdate onPreUpdate; // 0x0

	// Methods

	[RequiredByNativeCodeAttribute] // RVA: 0xDD9DEC Offset: 0xDD9DEC VA: 0xDD9DEC
	// RVA: 0x2BCF470 Offset: 0x2BCF470 VA: 0x2BCF470
	private static void Internal_CallOnNavMeshPreUpdate() { }

	// RVA: 0x2BCF6DC Offset: 0x2BCF6DC VA: 0x2BCF6DC
	public static bool CalculatePath(Vector3 sourcePosition, Vector3 targetPosition, int areaMask, NavMeshPath path) { }

	// RVA: 0x2BCF7D0 Offset: 0x2BCF7D0 VA: 0x2BCF7D0
	private static bool CalculatePathInternal(Vector3 sourcePosition, Vector3 targetPosition, int areaMask, NavMeshPath path) { }

	// RVA: 0x2BCF8B0 Offset: 0x2BCF8B0 VA: 0x2BCF8B0
	public static bool SamplePosition(Vector3 sourcePosition, out NavMeshHit hit, float maxDistance, int areaMask) { }

	// RVA: 0x2BCF848 Offset: 0x2BCF848 VA: 0x2BCF848
	private static bool CalculatePathInternal_Injected(ref Vector3 sourcePosition, ref Vector3 targetPosition, int areaMask, NavMeshPath path) { }

	// RVA: 0x2BCF92C Offset: 0x2BCF92C VA: 0x2BCF92C
	private static bool SamplePosition_Injected(ref Vector3 sourcePosition, out NavMeshHit hit, float maxDistance, int areaMask) { }
}

// Namespace: 
