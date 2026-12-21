// namespace: Obi
// kind: class
// source: dump.cs lines 408189-408213

public class ObiHeightFieldContainer // TypeDefIndex: 7552
{
	// Fields
	public Dictionary<TerrainData, ObiHeightFieldHandle> handles; // 0x10
	public ObiNativeHeightFieldHeaderList headers; // 0x18
	public ObiNativeFloatList samples; // 0x20

	// Methods

	// RVA: 0x199384C Offset: 0x199384C VA: 0x199384C
	public void .ctor() { }

	// RVA: 0x1994E90 Offset: 0x1994E90 VA: 0x1994E90
	public ObiHeightFieldHandle GetOrCreateHeightField(TerrainData source) { }

	// RVA: 0x19950E4 Offset: 0x19950E4 VA: 0x19950E4
	public void DestroyHeightField(ObiHeightFieldHandle handle) { }

	// RVA: 0x1993EE8 Offset: 0x1993EE8 VA: 0x1993EE8
	public void Dispose() { }
}

// Namespace: Obi
[ExecuteInEditMode] // RVA: 0xE25D38 Offset: 0xE25D38 VA: 0xE25D38
[RequireComponent] // RVA: 0xE25D38 Offset: 0xE25D38 VA: 0xE25D38
