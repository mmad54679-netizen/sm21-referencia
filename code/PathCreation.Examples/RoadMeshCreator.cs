// namespace: PathCreation.Examples
// kind: class
// source: dump.cs lines 433189-433229

public class RoadMeshCreator : PathSceneTool // TypeDefIndex: 8082
{
	// Fields
	[HeaderAttribute] // RVA: 0xE3083C Offset: 0xE3083C VA: 0xE3083C
	public float roadWidth; // 0x2C
	[RangeAttribute] // RVA: 0xE30874 Offset: 0xE30874 VA: 0xE30874
	public float thickness; // 0x30
	public bool flattenSurface; // 0x34
	[HeaderAttribute] // RVA: 0xE3088C Offset: 0xE3088C VA: 0xE3088C
	public Material roadMaterial; // 0x38
	public Material undersideMaterial; // 0x40
	public float textureTiling; // 0x48
	[SerializeField] // RVA: 0xE308C4 Offset: 0xE308C4 VA: 0xE308C4
	[HideInInspector] // RVA: 0xE308C4 Offset: 0xE308C4 VA: 0xE308C4
	private GameObject meshHolder; // 0x50
	private MeshFilter meshFilter; // 0x58
	private MeshRenderer meshRenderer; // 0x60
	private Mesh mesh; // 0x68

	// Methods

	// RVA: 0x1EAE4EC Offset: 0x1EAE4EC VA: 0x1EAE4EC Slot: 5
	protected override void PathUpdated() { }

	// RVA: 0x1EAE4F0 Offset: 0x1EAE4F0 VA: 0x1EAE4F0
	public void CreateRoads() { }

	// RVA: 0x1EAE880 Offset: 0x1EAE880 VA: 0x1EAE880
	private void CreateRoadMesh() { }

	// RVA: 0x1EAE580 Offset: 0x1EAE580 VA: 0x1EAE580
	private void AssignMeshComponents() { }

	// RVA: 0x1EAF160 Offset: 0x1EAF160 VA: 0x1EAF160
	private void AssignMaterials() { }

	// RVA: 0x1EAF364 Offset: 0x1EAF364 VA: 0x1EAF364
	public void .ctor() { }
}

// Namespace: MoodkieSecurity
