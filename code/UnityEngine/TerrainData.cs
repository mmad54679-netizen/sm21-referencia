// namespace: UnityEngine
// kind: class
// source: dump.cs lines 290814-290880

public sealed class TerrainData : Object // TypeDefIndex: 4551
{
	// Fields
	internal static readonly int k_MaximumResolution; // 0x0
	internal static readonly int k_MinimumDetailResolutionPerPatch; // 0x4
	internal static readonly int k_MaximumDetailResolutionPerPatch; // 0x8
	internal static readonly int k_MaximumDetailPatchCount; // 0xC
	internal static readonly int k_MaximumDetailsPerRes; // 0x10
	internal static readonly int k_MinimumAlphamapResolution; // 0x14
	internal static readonly int k_MaximumAlphamapResolution; // 0x18
	internal static readonly int k_MinimumBaseMapResolution; // 0x1C
	internal static readonly int k_MaximumBaseMapResolution; // 0x20

	// Properties
	public int heightmapResolution { get; }
	private int internalHeightmapResolution { get; }
	public Vector3 size { get; }
	internal Terrain[] users { get; }

	// Methods

	[ThreadSafeAttribute] // RVA: 0xDD320C Offset: 0xDD320C VA: 0xDD320C
	[StaticAccessorAttribute] // RVA: 0xDD320C Offset: 0xDD320C VA: 0xDD320C
	// RVA: 0x2BAA618 Offset: 0x2BAA618 VA: 0x2BAA618
	private static int GetBoundaryValue(TerrainData.BoundaryValueType type) { }

	// RVA: 0x2BAA658 Offset: 0x2BAA658 VA: 0x2BAA658
	public void .ctor() { }

	[FreeFunctionAttribute] // RVA: 0xDD325C Offset: 0xDD325C VA: 0xDD325C
	// RVA: 0x2BAA708 Offset: 0x2BAA708 VA: 0x2BAA708
	private static void Internal_Create(TerrainData terrainData) { }

	// RVA: 0x2BAA748 Offset: 0x2BAA748 VA: 0x2BAA748
	public int get_heightmapResolution() { }

	[NativeNameAttribute] // RVA: 0xDD3294 Offset: 0xDD3294 VA: 0xDD3294
	// RVA: 0x2BAA788 Offset: 0x2BAA788 VA: 0x2BAA788
	private int get_internalHeightmapResolution() { }

	[NativeNameAttribute] // RVA: 0xDD32CC Offset: 0xDD32CC VA: 0xDD32CC
	// RVA: 0x2BA9484 Offset: 0x2BA9484 VA: 0x2BA9484
	public Vector3 get_size() { }

	// RVA: 0x2BAA818 Offset: 0x2BAA818 VA: 0x2BAA818
	public float[,] GetHeights(int xBase, int yBase, int width, int height) { }

	[FreeFunctionAttribute] // RVA: 0xDD3304 Offset: 0xDD3304 VA: 0xDD3304
	// RVA: 0x2BAA964 Offset: 0x2BAA964 VA: 0x2BAA964
	private float[,] Internal_GetHeights(int xBase, int yBase, int width, int height) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDD3348 Offset: 0xDD3348 VA: 0xDD3348
	[NativeNameAttribute] // RVA: 0xDD3348 Offset: 0xDD3348 VA: 0xDD3348
	// RVA: 0x2BAA9D4 Offset: 0x2BAA9D4 VA: 0x2BAA9D4
	internal float GetAlphamapResolutionInternal() { }

	// RVA: 0x2BA7BB4 Offset: 0x2BA7BB4 VA: 0x2BA7BB4
	internal Terrain[] get_users() { }

	// RVA: 0x2BAAA14 Offset: 0x2BAAA14 VA: 0x2BAAA14
	private static void .cctor() { }

	// RVA: 0x2BAA7C8 Offset: 0x2BAA7C8 VA: 0x2BAA7C8
	private void get_size_Injected(out Vector3 ret) { }
}

// Namespace: 
