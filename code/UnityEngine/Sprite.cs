// namespace: UnityEngine
// kind: class
// source: dump.cs lines 275480-275616

public sealed class Sprite : Object // TypeDefIndex: 4042
{
	// Properties
	public Bounds bounds { get; }
	public Rect rect { get; }
	public Vector4 border { get; }
	public Texture2D texture { get; }
	public float pixelsPerUnit { get; }
	public Texture2D associatedAlphaSplitTexture { get; }
	public Vector2 pivot { get; }
	public bool packed { get; }
	public SpritePackingMode packingMode { get; }
	public Rect textureRect { get; }
	public Vector2[] vertices { get; }
	public ushort[] triangles { get; }
	public Vector2[] uv { get; }

	// Methods

	[RequiredByNativeCodeAttribute] // RVA: 0xDBA358 Offset: 0xDBA358 VA: 0xDBA358
	// RVA: 0x2AF391C Offset: 0x2AF391C VA: 0x2AF391C
	private void .ctor() { }

	// RVA: 0x2AF3984 Offset: 0x2AF3984 VA: 0x2AF3984
	internal int GetPackingMode() { }

	// RVA: 0x2AF39C4 Offset: 0x2AF39C4 VA: 0x2AF39C4
	internal int GetPacked() { }

	// RVA: 0x2AF3A04 Offset: 0x2AF3A04 VA: 0x2AF3A04
	internal Rect GetTextureRect() { }

	// RVA: 0x2AF3AB0 Offset: 0x2AF3AB0 VA: 0x2AF3AB0
	internal Vector4 GetInnerUVs() { }

	// RVA: 0x2AF3B5C Offset: 0x2AF3B5C VA: 0x2AF3B5C
	internal Vector4 GetOuterUVs() { }

	// RVA: 0x2AF3C08 Offset: 0x2AF3C08 VA: 0x2AF3C08
	internal Vector4 GetPadding() { }

	[FreeFunctionAttribute] // RVA: 0xDBA368 Offset: 0xDBA368 VA: 0xDBA368
	// RVA: 0x2AF3CB4 Offset: 0x2AF3CB4 VA: 0x2AF3CB4
	internal static Sprite CreateSprite(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border, bool generateFallbackPhysicsShape) { }

	// RVA: 0x2AF3DF0 Offset: 0x2AF3DF0 VA: 0x2AF3DF0
	public Bounds get_bounds() { }

	// RVA: 0x2AF3EAC Offset: 0x2AF3EAC VA: 0x2AF3EAC
	public Rect get_rect() { }

	// RVA: 0x2AF3F58 Offset: 0x2AF3F58 VA: 0x2AF3F58
	public Vector4 get_border() { }

	// RVA: 0x2AF4004 Offset: 0x2AF4004 VA: 0x2AF4004
	public Texture2D get_texture() { }

	[NativeMethodAttribute] // RVA: 0xDBA3A0 Offset: 0xDBA3A0 VA: 0xDBA3A0
	// RVA: 0x2AF4044 Offset: 0x2AF4044 VA: 0x2AF4044
	public float get_pixelsPerUnit() { }

	[NativeMethodAttribute] // RVA: 0xDBA3D8 Offset: 0xDBA3D8 VA: 0xDBA3D8
	// RVA: 0x2AF4084 Offset: 0x2AF4084 VA: 0x2AF4084
	public Texture2D get_associatedAlphaSplitTexture() { }

	[NativeMethodAttribute] // RVA: 0xDBA410 Offset: 0xDBA410 VA: 0xDBA410
	// RVA: 0x2AF40C4 Offset: 0x2AF40C4 VA: 0x2AF40C4
	public Vector2 get_pivot() { }

	// RVA: 0x2AF416C Offset: 0x2AF416C VA: 0x2AF416C
	public bool get_packed() { }

	// RVA: 0x2AF41B8 Offset: 0x2AF41B8 VA: 0x2AF41B8
	public SpritePackingMode get_packingMode() { }

	// RVA: 0x2AF41F8 Offset: 0x2AF41F8 VA: 0x2AF41F8
	public Rect get_textureRect() { }

	[FreeFunctionAttribute] // RVA: 0xDBA448 Offset: 0xDBA448 VA: 0xDBA448
	// RVA: 0x2AF4288 Offset: 0x2AF4288 VA: 0x2AF4288
	public Vector2[] get_vertices() { }

	[FreeFunctionAttribute] // RVA: 0xDBA48C Offset: 0xDBA48C VA: 0xDBA48C
	// RVA: 0x2AF42C8 Offset: 0x2AF42C8 VA: 0x2AF42C8
	public ushort[] get_triangles() { }

	[FreeFunctionAttribute] // RVA: 0xDBA4D0 Offset: 0xDBA4D0 VA: 0xDBA4D0
	// RVA: 0x2AF4308 Offset: 0x2AF4308 VA: 0x2AF4308
	public Vector2[] get_uv() { }

	// RVA: 0x2AF4348 Offset: 0x2AF4348 VA: 0x2AF4348
	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border, bool generateFallbackPhysicsShape) { }

	// RVA: 0x2AF471C Offset: 0x2AF471C VA: 0x2AF471C
	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, Vector4 border) { }

	// RVA: 0x2AF472C Offset: 0x2AF472C VA: 0x2AF472C
	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType) { }

	// RVA: 0x2AF4888 Offset: 0x2AF4888 VA: 0x2AF4888
	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit, uint extrude) { }

	// RVA: 0x2AF4890 Offset: 0x2AF4890 VA: 0x2AF4890
	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot, float pixelsPerUnit) { }

	// RVA: 0x2AF489C Offset: 0x2AF489C VA: 0x2AF489C
	public static Sprite Create(Texture2D texture, Rect rect, Vector2 pivot) { }

	// RVA: 0x2AF3A60 Offset: 0x2AF3A60 VA: 0x2AF3A60
	private void GetTextureRect_Injected(out Rect ret) { }

	// RVA: 0x2AF3B0C Offset: 0x2AF3B0C VA: 0x2AF3B0C
	private void GetInnerUVs_Injected(out Vector4 ret) { }

	// RVA: 0x2AF3BB8 Offset: 0x2AF3BB8 VA: 0x2AF3BB8
	private void GetOuterUVs_Injected(out Vector4 ret) { }

	// RVA: 0x2AF3C64 Offset: 0x2AF3C64 VA: 0x2AF3C64
	private void GetPadding_Injected(out Vector4 ret) { }

	// RVA: 0x2AF3D58 Offset: 0x2AF3D58 VA: 0x2AF3D58
	private static Sprite CreateSprite_Injected(Texture2D texture, ref Rect rect, ref Vector2 pivot, float pixelsPerUnit, uint extrude, SpriteMeshType meshType, ref Vector4 border, bool generateFallbackPhysicsShape) { }

	// RVA: 0x2AF3E5C Offset: 0x2AF3E5C VA: 0x2AF3E5C
	private void get_bounds_Injected(out Bounds ret) { }

	// RVA: 0x2AF3F08 Offset: 0x2AF3F08 VA: 0x2AF3F08
	private void get_rect_Injected(out Rect ret) { }

	// RVA: 0x2AF3FB4 Offset: 0x2AF3FB4 VA: 0x2AF3FB4
	private void get_border_Injected(out Vector4 ret) { }

	// RVA: 0x2AF411C Offset: 0x2AF411C VA: 0x2AF411C
	private void get_pivot_Injected(out Vector2 ret) { }
}

// Namespace: UnityEngine._Scripting.APIUpdating
