// namespace: Obi
// kind: class
// source: dump.cs lines 411424-411448

public class VoxelDistanceField // TypeDefIndex: 7605
{
	// Fields
	public Vector3Int[,,] distanceField; // 0x10
	private MeshVoxelizer voxelizer; // 0x18

	// Methods

	// RVA: 0x232CAD0 Offset: 0x232CAD0 VA: 0x232CAD0
	public void .ctor(MeshVoxelizer voxelizer) { }

	// RVA: 0x232CAFC Offset: 0x232CAFC VA: 0x232CAFC
	private bool VoxelExists(Vector3Int coords) { }

	// RVA: 0x232CC04 Offset: 0x232CC04 VA: 0x232CC04
	public void JumpFlood() { }

	// RVA: 0x232D038 Offset: 0x232D038 VA: 0x232D038
	private void JumpFloodPass(int stride, Vector3Int[,,] input, Vector3Int[,,] output) { }
}

// Namespace: Obi
[AddComponentMenu] // RVA: 0xE25ED8 Offset: 0xE25ED8 VA: 0xE25ED8
[ExecuteInEditMode] // RVA: 0xE25ED8 Offset: 0xE25ED8 VA: 0xE25ED8
[RequireComponent] // RVA: 0xE25ED8 Offset: 0xE25ED8 VA: 0xE25ED8
