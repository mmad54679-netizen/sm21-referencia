// namespace: UnityEngine.Experimental.TerrainAPI
// kind: class
// source: dump.cs lines 290897-290918

public static class TerrainCallbacks // TypeDefIndex: 4553
{
	// Fields
	[DebuggerBrowsableAttribute] // RVA: 0xDD3194 Offset: 0xDD3194 VA: 0xDD3194
	[CompilerGeneratedAttribute] // RVA: 0xDD3194 Offset: 0xDD3194 VA: 0xDD3194
	private static TerrainCallbacks.HeightmapChangedCallback heightmapChanged; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xDD31D0 Offset: 0xDD31D0 VA: 0xDD31D0
	[DebuggerBrowsableAttribute] // RVA: 0xDD31D0 Offset: 0xDD31D0 VA: 0xDD31D0
	private static TerrainCallbacks.TextureChangedCallback textureChanged; // 0x8

	// Methods

	[RequiredByNativeCodeAttribute] // RVA: 0xDD3394 Offset: 0xDD3394 VA: 0xDD3394
	// RVA: 0x2BA7A9C Offset: 0x2BA7A9C VA: 0x2BA7A9C
	internal static void InvokeHeightmapChangedCallback(TerrainData terrainData, RectInt heightRegion, bool synched) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDD33A4 Offset: 0xDD33A4 VA: 0xDD33A4
	// RVA: 0x2BA8048 Offset: 0x2BA8048 VA: 0x2BA8048
	internal static void InvokeTextureChangedCallback(TerrainData terrainData, string textureName, RectInt texelRegion, bool synched) { }
}

// Namespace: 
