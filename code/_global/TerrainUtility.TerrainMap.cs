// namespace: (global)
// kind: class
// source: dump.cs lines 290974-291008

public class TerrainUtility.TerrainMap // TypeDefIndex: 4557
{
	// Fields
	private Vector3 m_patchSize; // 0x10
	public TerrainUtility.TerrainMap.ErrorCode m_errorCode; // 0x1C
	public Dictionary<TerrainUtility.TerrainMap.TileCoord, Terrain> m_terrainTiles; // 0x20

	// Methods

	// RVA: 0x2BA92C0 Offset: 0x2BA92C0 VA: 0x2BA92C0
	public Terrain GetTerrain(int tileX, int tileZ) { }

	// RVA: 0x2BA8CE8 Offset: 0x2BA8CE8 VA: 0x2BA8CE8
	public static TerrainUtility.TerrainMap CreateFromPlacement(Terrain originTerrain, TerrainUtility.TerrainMap.TerrainFilter filter, bool fullValidation = True) { }

	// RVA: 0x2BA94E4 Offset: 0x2BA94E4 VA: 0x2BA94E4
	public static TerrainUtility.TerrainMap CreateFromPlacement(Vector2 gridOrigin, Vector2 gridSize, TerrainUtility.TerrainMap.TerrainFilter filter, bool fullValidation = True) { }

	// RVA: 0x2BA979C Offset: 0x2BA979C VA: 0x2BA979C
	public void .ctor() { }

	// RVA: 0x2BA9DEC Offset: 0x2BA9DEC VA: 0x2BA9DEC
	private void AddTerrainInternal(int x, int z, Terrain terrain) { }

	// RVA: 0x2BA9BB4 Offset: 0x2BA9BB4 VA: 0x2BA9BB4
	private bool TryToAddTerrain(int tileX, int tileZ, Terrain terrain) { }

	// RVA: 0x2BA9F48 Offset: 0x2BA9F48 VA: 0x2BA9F48
	private void ValidateTerrain(int tileX, int tileZ) { }

	// RVA: 0x2BA9CE8 Offset: 0x2BA9CE8 VA: 0x2BA9CE8
	private TerrainUtility.TerrainMap.ErrorCode Validate() { }
}

// Namespace: 
