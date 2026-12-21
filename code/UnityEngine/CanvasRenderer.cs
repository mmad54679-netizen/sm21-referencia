// namespace: UnityEngine
// kind: class
// source: dump.cs lines 291163-291287

public sealed class CanvasRenderer : Component // TypeDefIndex: 4568
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDD495C Offset: 0xDD495C VA: 0xDD495C
	[DebuggerBrowsableAttribute] // RVA: 0xDD495C Offset: 0xDD495C VA: 0xDD495C
	private bool <isMask>k__BackingField; // 0x18

	// Properties
	public bool hasPopInstruction { set; }
	public int materialCount { get; set; }
	public int popMaterialCount { set; }
	public int absoluteDepth { get; }
	public bool hasMoved { get; }
	[NativePropertyAttribute] // RVA: 0xDD4C28 Offset: 0xDD4C28 VA: 0xDD4C28
	public bool cull { get; set; }
	public Vector2 clippingSoftness { set; }

	// Methods

	// RVA: 0x2BBB8B8 Offset: 0x2BBB8B8 VA: 0x2BBB8B8
	public void set_hasPopInstruction(bool value) { }

	// RVA: 0x2BBB908 Offset: 0x2BBB908 VA: 0x2BBB908
	public int get_materialCount() { }

	// RVA: 0x2BBB948 Offset: 0x2BBB948 VA: 0x2BBB948
	public void set_materialCount(int value) { }

	// RVA: 0x2BBB998 Offset: 0x2BBB998 VA: 0x2BBB998
	public void set_popMaterialCount(int value) { }

	// RVA: 0x2BBB9E8 Offset: 0x2BBB9E8 VA: 0x2BBB9E8
	public int get_absoluteDepth() { }

	// RVA: 0x2BBBA28 Offset: 0x2BBBA28 VA: 0x2BBBA28
	public bool get_hasMoved() { }

	// RVA: 0x2BBBA68 Offset: 0x2BBBA68 VA: 0x2BBBA68
	public bool get_cull() { }

	// RVA: 0x2BBBAA8 Offset: 0x2BBBAA8 VA: 0x2BBBAA8
	public void set_cull(bool value) { }

	// RVA: 0x2BBBAF8 Offset: 0x2BBBAF8 VA: 0x2BBBAF8
	public void SetColor(Color color) { }

	// RVA: 0x2BBBBA0 Offset: 0x2BBBBA0 VA: 0x2BBBBA0
	public Color GetColor() { }

	// RVA: 0x2BBBC4C Offset: 0x2BBBC4C VA: 0x2BBBC4C
	public void EnableRectClipping(Rect rect) { }

	// RVA: 0x2BBBCF4 Offset: 0x2BBBCF4 VA: 0x2BBBCF4
	public void set_clippingSoftness(Vector2 value) { }

	// RVA: 0x2BBBD98 Offset: 0x2BBBD98 VA: 0x2BBBD98
	public void DisableRectClipping() { }

	// RVA: 0x2BBBDD8 Offset: 0x2BBBDD8 VA: 0x2BBBDD8
	public void SetMaterial(Material material, int index) { }

	// RVA: 0x2BBBE30 Offset: 0x2BBBE30 VA: 0x2BBBE30
	public Material GetMaterial(int index) { }

	// RVA: 0x2BBBE80 Offset: 0x2BBBE80 VA: 0x2BBBE80
	public void SetPopMaterial(Material material, int index) { }

	// RVA: 0x2BBBED8 Offset: 0x2BBBED8 VA: 0x2BBBED8
	public void SetTexture(Texture texture) { }

	// RVA: 0x2BBBF28 Offset: 0x2BBBF28 VA: 0x2BBBF28
	public void SetAlphaTexture(Texture texture) { }

	// RVA: 0x2BBBF78 Offset: 0x2BBBF78 VA: 0x2BBBF78
	public void SetMesh(Mesh mesh) { }

	// RVA: 0x2BBBFC8 Offset: 0x2BBBFC8 VA: 0x2BBBFC8
	public void Clear() { }

	// RVA: 0x2BBC008 Offset: 0x2BBC008 VA: 0x2BBC008
	public void SetMaterial(Material material, Texture texture) { }

	// RVA: 0x2BBC148 Offset: 0x2BBC148 VA: 0x2BBC148
	public Material GetMaterial() { }

	// RVA: 0x2BBC18C Offset: 0x2BBC18C VA: 0x2BBC18C
	public static void SplitUIVertexStreams(List<UIVertex> verts, List<Vector3> positions, List<Color32> colors, List<Vector2> uv0S, List<Vector2> uv1S, List<Vector2> uv2S, List<Vector2> uv3S, List<Vector3> normals, List<Vector4> tangents, List<int> indices) { }

	// RVA: 0x2BBC358 Offset: 0x2BBC358 VA: 0x2BBC358
	public static void CreateUIVertexStream(List<UIVertex> verts, List<Vector3> positions, List<Color32> colors, List<Vector2> uv0S, List<Vector2> uv1S, List<Vector2> uv2S, List<Vector2> uv3S, List<Vector3> normals, List<Vector4> tangents, List<int> indices) { }

	// RVA: 0x2BBC4A0 Offset: 0x2BBC4A0 VA: 0x2BBC4A0
	public static void AddUIVertexStream(List<UIVertex> verts, List<Vector3> positions, List<Color32> colors, List<Vector2> uv0S, List<Vector2> uv1S, List<Vector2> uv2S, List<Vector2> uv3S, List<Vector3> normals, List<Vector4> tangents) { }

	[StaticAccessorAttribute] // RVA: 0xDD49D4 Offset: 0xDD49D4 VA: 0xDD49D4
	// RVA: 0x2BBC308 Offset: 0x2BBC308 VA: 0x2BBC308
	private static void SplitIndicesStreamsInternal(object verts, object indices) { }

	[StaticAccessorAttribute] // RVA: 0xDD4A10 Offset: 0xDD4A10 VA: 0xDD4A10
	// RVA: 0x2BBC268 Offset: 0x2BBC268 VA: 0x2BBC268
	private static void SplitUIVertexStreamsInternal(object verts, object positions, object colors, object uv0S, object uv1S, object uv2S, object uv3S, object normals, object tangents) { }

	[StaticAccessorAttribute] // RVA: 0xDD4A4C Offset: 0xDD4A4C VA: 0xDD4A4C
	// RVA: 0x2BBC3FC Offset: 0x2BBC3FC VA: 0x2BBC3FC
	private static void CreateUIVertexStreamInternal(object verts, object positions, object colors, object uv0S, object uv1S, object uv2S, object uv3S, object normals, object tangents, object indices) { }

	// RVA: 0x2BBBB50 Offset: 0x2BBBB50 VA: 0x2BBBB50
	private void SetColor_Injected(ref Color color) { }

	// RVA: 0x2BBBBFC Offset: 0x2BBBBFC VA: 0x2BBBBFC
	private void GetColor_Injected(out Color ret) { }

	// RVA: 0x2BBBCA4 Offset: 0x2BBBCA4 VA: 0x2BBBCA4
	private void EnableRectClipping_Injected(ref Rect rect) { }

	// RVA: 0x2BBBD48 Offset: 0x2BBBD48 VA: 0x2BBBD48
	private void set_clippingSoftness_Injected(ref Vector2 value) { }
}

// Namespace: UnityEngine
[NativeHeaderAttribute] // RVA: 0xDD4748 Offset: 0xDD4748 VA: 0xDD4748
[StaticAccessorAttribute] // RVA: 0xDD4748 Offset: 0xDD4748 VA: 0xDD4748
[NativeHeaderAttribute] // RVA: 0xDD4748 Offset: 0xDD4748 VA: 0xDD4748
[NativeHeaderAttribute] // RVA: 0xDD4748 Offset: 0xDD4748 VA: 0xDD4748
[NativeHeaderAttribute] // RVA: 0xDD4748 Offset: 0xDD4748 VA: 0xDD4748
