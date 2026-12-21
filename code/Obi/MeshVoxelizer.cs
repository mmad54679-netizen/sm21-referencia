// namespace: Obi
// kind: class
// source: dump.cs lines 411369-411413

public class MeshVoxelizer // TypeDefIndex: 7603
{
	// Fields
	public Mesh input; // 0x10
	public float voxelSize; // 0x18
	public MeshVoxelizer.Voxel[,,] voxels; // 0x20
	private Vector3Int origin; // 0x28

	// Properties
	public Vector3Int Origin { get; }

	// Methods

	// RVA: 0x1DFEE24 Offset: 0x1DFEE24 VA: 0x1DFEE24
	public Vector3Int get_Origin() { }

	// RVA: 0x1DFEE34 Offset: 0x1DFEE34 VA: 0x1DFEE34
	public void .ctor(Mesh input, float voxelSize) { }

	// RVA: 0x1DFEE70 Offset: 0x1DFEE70 VA: 0x1DFEE70
	private Bounds GetTriangleBounds(Vector3 v1, Vector3 v2, Vector3 v3) { }

	// RVA: 0x1DFEF8C Offset: 0x1DFEF8C VA: 0x1DFEF8C
	private Vector3Int GetPointVoxel(Vector3 point) { }

	// RVA: 0x1DFF078 Offset: 0x1DFF078 VA: 0x1DFF078
	private bool VoxelExists(Vector3Int coords) { }

	// RVA: 0x1DFF1F8 Offset: 0x1DFF1F8 VA: 0x1DFF1F8
	private void AppendOverlappingVoxels(Bounds bounds, Vector3 v1, Vector3 v2, Vector3 v3) { }

	// RVA: 0x1DFFD2C Offset: 0x1DFFD2C VA: 0x1DFFD2C
	public void Voxelize(Vector3 scale) { }

	// RVA: 0x1E00318 Offset: 0x1E00318 VA: 0x1E00318
	private void FloodFill() { }

	// RVA: 0x1DFF514 Offset: 0x1DFF514 VA: 0x1DFF514
	public static bool IsIntersecting(Bounds box, Vector3 v1, Vector3 v2, Vector3 v3) { }

	// RVA: 0x1E00D24 Offset: 0x1E00D24 VA: 0x1E00D24
	private static void Project(IEnumerable<Vector3> points, Vector3 axis, out double min, out double max) { }
}

// Namespace: 
