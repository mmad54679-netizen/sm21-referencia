// namespace: UnityEngine
// kind: class
// source: dump.cs lines 267903-268449

public sealed class Mesh : Object // TypeDefIndex: 3905
{
	// Properties
	public int blendShapeCount { get; }
	[NativeNameAttribute] // RVA: 0xDBE448 Offset: 0xDBE448 VA: 0xDBE448
	public Matrix4x4[] bindposes { get; set; }
	public bool isReadable { get; }
	internal bool canAccess { get; }
	public int vertexCount { get; }
	public int subMeshCount { get; set; }
	public Bounds bounds { get; set; }
	public Vector3[] vertices { get; set; }
	public Vector3[] normals { get; set; }
	public Vector4[] tangents { get; set; }
	public Vector2[] uv { get; set; }
	public Vector2[] uv2 { get; set; }
	public Vector2[] uv3 { get; }
	public Vector2[] uv4 { get; }
	public Color[] colors { set; }
	public Color32[] colors32 { get; set; }
	public int[] triangles { get; set; }
	public BoneWeight[] boneWeights { get; set; }

	// Methods

	[FreeFunctionAttribute] // RVA: 0xDB696C Offset: 0xDB696C VA: 0xDB696C
	// RVA: 0x24D5394 Offset: 0x24D5394 VA: 0x24D5394
	private static void Internal_Create(Mesh mono) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDB69A4 Offset: 0xDB69A4 VA: 0xDB69A4
	// RVA: 0x24D53D4 Offset: 0x24D53D4 VA: 0x24D53D4
	public void .ctor() { }

	[FreeFunctionAttribute] // RVA: 0xDB69B4 Offset: 0xDB69B4 VA: 0xDB69B4
	// RVA: 0x24D5464 Offset: 0x24D5464 VA: 0x24D5464
	private uint GetTrianglesCountImpl(int submesh) { }

	[FreeFunctionAttribute] // RVA: 0xDB69F8 Offset: 0xDB69F8 VA: 0xDB69F8
	// RVA: 0x24D54B4 Offset: 0x24D54B4 VA: 0x24D54B4
	private int[] GetTrianglesImpl(int submesh, bool applyBaseVertex) { }

	[FreeFunctionAttribute] // RVA: 0xDB6A3C Offset: 0xDB6A3C VA: 0xDB6A3C
	// RVA: 0x24D550C Offset: 0x24D550C VA: 0x24D550C
	private int[] GetIndicesImpl(int submesh, bool applyBaseVertex) { }

	[FreeFunctionAttribute] // RVA: 0xDB6A80 Offset: 0xDB6A80 VA: 0xDB6A80
	// RVA: 0x24D5564 Offset: 0x24D5564 VA: 0x24D5564
	private void SetIndicesImpl(int submesh, MeshTopology topology, IndexFormat indicesFormat, Array indices, int arrayStart, int arraySize, bool calculateBounds, int baseVertex) { }

	[FreeFunctionAttribute] // RVA: 0xDB6AC4 Offset: 0xDB6AC4 VA: 0xDB6AC4
	// RVA: 0x24D5604 Offset: 0x24D5604 VA: 0x24D5604
	private void GetTrianglesNonAllocImpl([Out] int[] values, int submesh, bool applyBaseVertex) { }

	[FreeFunctionAttribute] // RVA: 0xDB6B08 Offset: 0xDB6B08 VA: 0xDB6B08
	// RVA: 0x24D566C Offset: 0x24D566C VA: 0x24D566C
	private void PrintErrorCantAccessChannel(VertexAttribute ch) { }

	[FreeFunctionAttribute] // RVA: 0xDB6B4C Offset: 0xDB6B4C VA: 0xDB6B4C
	// RVA: 0x24D56BC Offset: 0x24D56BC VA: 0x24D56BC
	public bool HasVertexAttribute(VertexAttribute attr) { }

	[FreeFunctionAttribute] // RVA: 0xDB6B90 Offset: 0xDB6B90 VA: 0xDB6B90
	// RVA: 0x24D570C Offset: 0x24D570C VA: 0x24D570C
	private void SetArrayForChannelImpl(VertexAttribute channel, VertexAttributeFormat format, int dim, Array values, int arraySize, int valuesStart, int valuesCount) { }

	[FreeFunctionAttribute] // RVA: 0xDB6BD4 Offset: 0xDB6BD4 VA: 0xDB6BD4
	// RVA: 0x24D57A4 Offset: 0x24D57A4 VA: 0x24D57A4
	private Array GetAllocArrayFromChannelImpl(VertexAttribute channel, VertexAttributeFormat format, int dim) { }

	[FreeFunctionAttribute] // RVA: 0xDB6C18 Offset: 0xDB6C18 VA: 0xDB6C18
	// RVA: 0x24D580C Offset: 0x24D580C VA: 0x24D580C
	private void GetArrayFromChannelImpl(VertexAttribute channel, VertexAttributeFormat format, int dim, Array values) { }

	[NativeMethodAttribute] // RVA: 0xDB6C5C Offset: 0xDB6C5C VA: 0xDB6C5C
	// RVA: 0x24D587C Offset: 0x24D587C VA: 0x24D587C
	public int get_blendShapeCount() { }

	[FreeFunctionAttribute] // RVA: 0xDB6C98 Offset: 0xDB6C98 VA: 0xDB6C98
	// RVA: 0x24D58BC Offset: 0x24D58BC VA: 0x24D58BC
	private BoneWeight[] GetBoneWeightsImpl() { }

	[FreeFunctionAttribute] // RVA: 0xDB6CDC Offset: 0xDB6CDC VA: 0xDB6CDC
	// RVA: 0x24D58FC Offset: 0x24D58FC VA: 0x24D58FC
	private void SetBoneWeightsImpl(BoneWeight[] weights) { }

	// RVA: 0x24D594C Offset: 0x24D594C VA: 0x24D594C
	public Matrix4x4[] get_bindposes() { }

	// RVA: 0x24D598C Offset: 0x24D598C VA: 0x24D598C
	public void set_bindposes(Matrix4x4[] value) { }

	[NativeMethodAttribute] // RVA: 0xDB6D20 Offset: 0xDB6D20 VA: 0xDB6D20
	// RVA: 0x24D59DC Offset: 0x24D59DC VA: 0x24D59DC
	public bool get_isReadable() { }

	[NativeMethodAttribute] // RVA: 0xDB6D58 Offset: 0xDB6D58 VA: 0xDB6D58
	// RVA: 0x24D5A1C Offset: 0x24D5A1C VA: 0x24D5A1C
	internal bool get_canAccess() { }

	[NativeMethodAttribute] // RVA: 0xDB6D90 Offset: 0xDB6D90 VA: 0xDB6D90
	// RVA: 0x24D5A5C Offset: 0x24D5A5C VA: 0x24D5A5C
	public int get_vertexCount() { }

	[NativeMethodAttribute] // RVA: 0xDB6DC8 Offset: 0xDB6DC8 VA: 0xDB6DC8
	// RVA: 0x24D5A9C Offset: 0x24D5A9C VA: 0x24D5A9C
	public int get_subMeshCount() { }

	[FreeFunctionAttribute] // RVA: 0xDB6E04 Offset: 0xDB6E04 VA: 0xDB6E04
	// RVA: 0x24D5ADC Offset: 0x24D5ADC VA: 0x24D5ADC
	public void set_subMeshCount(int value) { }

	// RVA: 0x24D5B2C Offset: 0x24D5B2C VA: 0x24D5B2C
	public Bounds get_bounds() { }

	// RVA: 0x24D5BE8 Offset: 0x24D5BE8 VA: 0x24D5BE8
	public void set_bounds(Bounds value) { }

	[NativeMethodAttribute] // RVA: 0xDB6E48 Offset: 0xDB6E48 VA: 0xDB6E48
	// RVA: 0x24D5C88 Offset: 0x24D5C88 VA: 0x24D5C88
	private void ClearImpl(bool keepVertexLayout) { }

	[NativeMethodAttribute] // RVA: 0xDB6E80 Offset: 0xDB6E80 VA: 0xDB6E80
	// RVA: 0x24D5CD8 Offset: 0x24D5CD8 VA: 0x24D5CD8
	private void RecalculateBoundsImpl() { }

	[NativeMethodAttribute] // RVA: 0xDB6EB8 Offset: 0xDB6EB8 VA: 0xDB6EB8
	// RVA: 0x24D5D18 Offset: 0x24D5D18 VA: 0x24D5D18
	private void RecalculateNormalsImpl() { }

	[NativeMethodAttribute] // RVA: 0xDB6EF0 Offset: 0xDB6EF0 VA: 0xDB6EF0
	// RVA: 0x24D5D58 Offset: 0x24D5D58 VA: 0x24D5D58
	private void RecalculateTangentsImpl() { }

	[NativeMethodAttribute] // RVA: 0xDB6F28 Offset: 0xDB6F28 VA: 0xDB6F28
	// RVA: 0x24D5D98 Offset: 0x24D5D98 VA: 0x24D5D98
	private void MarkDynamicImpl() { }

	[NativeMethodAttribute] // RVA: 0xDB6F60 Offset: 0xDB6F60 VA: 0xDB6F60
	// RVA: 0x24D5DD8 Offset: 0x24D5DD8 VA: 0x24D5DD8
	private void UploadMeshDataImpl(bool markNoLongerReadable) { }

	[FreeFunctionAttribute] // RVA: 0xDB6F98 Offset: 0xDB6F98 VA: 0xDB6F98
	// RVA: 0x24D5E28 Offset: 0x24D5E28 VA: 0x24D5E28
	private void CombineMeshesImpl(CombineInstance[] combine, bool mergeSubMeshes, bool useMatrices, bool hasLightmapData) { }

	// RVA: 0x24D5E98 Offset: 0x24D5E98 VA: 0x24D5E98
	internal VertexAttribute GetUVChannel(int uvIndex) { }

	// RVA: 0x24D5F2C Offset: 0x24D5F2C VA: 0x24D5F2C
	internal static int DefaultDimensionForChannel(VertexAttribute channel) { }

	// RVA: -1 Offset: -1
	private T[] GetAllocArrayFromChannel<T>(VertexAttribute channel, VertexAttributeFormat format, int dim) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5BF1C Offset: 0x1F5BF1C VA: 0x1F5BF1C
	|-Mesh.GetAllocArrayFromChannel<object>
	|
	|-RVA: 0x1F5C010 Offset: 0x1F5C010 VA: 0x1F5C010
	|-Mesh.GetAllocArrayFromChannel<Color32>
	|
	|-RVA: 0x1F5C160 Offset: 0x1F5C160 VA: 0x1F5C160
	|-Mesh.GetAllocArrayFromChannel<Vector2>
	|
	|-RVA: 0x1F5C2B0 Offset: 0x1F5C2B0 VA: 0x1F5C2B0
	|-Mesh.GetAllocArrayFromChannel<Vector3>
	|
	|-RVA: 0x1F5C400 Offset: 0x1F5C400 VA: 0x1F5C400
	|-Mesh.GetAllocArrayFromChannel<Vector4>
	*/

	// RVA: -1 Offset: -1
	private T[] GetAllocArrayFromChannel<T>(VertexAttribute channel) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5BEC0 Offset: 0x1F5BEC0 VA: 0x1F5BEC0
	|-Mesh.GetAllocArrayFromChannel<object>
	|
	|-RVA: 0x1F5C104 Offset: 0x1F5C104 VA: 0x1F5C104
	|-Mesh.GetAllocArrayFromChannel<Vector2>
	|
	|-RVA: 0x1F5C254 Offset: 0x1F5C254 VA: 0x1F5C254
	|-Mesh.GetAllocArrayFromChannel<Vector3>
	|
	|-RVA: 0x1F5C3A4 Offset: 0x1F5C3A4 VA: 0x1F5C3A4
	|-Mesh.GetAllocArrayFromChannel<Vector4>
	*/

	// RVA: 0x24D5FE8 Offset: 0x24D5FE8 VA: 0x24D5FE8
	private void SetSizedArrayForChannel(VertexAttribute channel, VertexAttributeFormat format, int dim, Array values, int valuesArrayLength, int valuesStart, int valuesCount) { }

	// RVA: -1 Offset: -1
	private void SetArrayForChannel<T>(VertexAttribute channel, VertexAttributeFormat format, int dim, T[] values) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193A6B0 Offset: 0x193A6B0 VA: 0x193A6B0
	|-Mesh.SetArrayForChannel<object>
	|
	|-RVA: 0x193A730 Offset: 0x193A730 VA: 0x193A730
	|-Mesh.SetArrayForChannel<Color32>
	*/

	// RVA: -1 Offset: -1
	private void SetArrayForChannel<T>(VertexAttribute channel, T[] values) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193A630 Offset: 0x193A630 VA: 0x193A630
	|-Mesh.SetArrayForChannel<object>
	|
	|-RVA: 0x193A7B0 Offset: 0x193A7B0 VA: 0x193A7B0
	|-Mesh.SetArrayForChannel<Color>
	|
	|-RVA: 0x193A830 Offset: 0x193A830 VA: 0x193A830
	|-Mesh.SetArrayForChannel<Vector2>
	|
	|-RVA: 0x193A8B0 Offset: 0x193A8B0 VA: 0x193A8B0
	|-Mesh.SetArrayForChannel<Vector3>
	|
	|-RVA: 0x193A930 Offset: 0x193A930 VA: 0x193A930
	|-Mesh.SetArrayForChannel<Vector4>
	*/

	// RVA: -1 Offset: -1
	private void SetListForChannel<T>(VertexAttribute channel, VertexAttributeFormat format, int dim, List<T> values, int start, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193AA64 Offset: 0x193AA64 VA: 0x193AA64
	|-Mesh.SetListForChannel<object>
	|
	|-RVA: 0x193AB10 Offset: 0x193AB10 VA: 0x193AB10
	|-Mesh.SetListForChannel<Color32>
	|
	|-RVA: 0x193AC70 Offset: 0x193AC70 VA: 0x193AC70
	|-Mesh.SetListForChannel<Vector2>
	|
	|-RVA: 0x193AE84 Offset: 0x193AE84 VA: 0x193AE84
	|-Mesh.SetListForChannel<Vector4>
	*/

	// RVA: -1 Offset: -1
	private void SetListForChannel<T>(VertexAttribute channel, List<T> values, int start, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193A9B0 Offset: 0x193A9B0 VA: 0x193A9B0
	|-Mesh.SetListForChannel<object>
	|
	|-RVA: 0x193ABBC Offset: 0x193ABBC VA: 0x193ABBC
	|-Mesh.SetListForChannel<Color>
	|
	|-RVA: 0x193AD1C Offset: 0x193AD1C VA: 0x193AD1C
	|-Mesh.SetListForChannel<Vector3>
	|
	|-RVA: 0x193ADD0 Offset: 0x193ADD0 VA: 0x193ADD0
	|-Mesh.SetListForChannel<Vector4>
	*/

	// RVA: -1 Offset: -1
	private void GetListForChannel<T>(List<T> buffer, int capacity, VertexAttribute channel, int dim) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1939E04 Offset: 0x1939E04 VA: 0x1939E04
	|-Mesh.GetListForChannel<object>
	|
	|-RVA: 0x1939F30 Offset: 0x1939F30 VA: 0x1939F30
	|-Mesh.GetListForChannel<Color>
	|
	|-RVA: 0x193A05C Offset: 0x193A05C VA: 0x193A05C
	|-Mesh.GetListForChannel<Vector2>
	|
	|-RVA: 0x193A188 Offset: 0x193A188 VA: 0x193A188
	|-Mesh.GetListForChannel<Vector3>
	|
	|-RVA: 0x193A2B4 Offset: 0x193A2B4 VA: 0x193A2B4
	|-Mesh.GetListForChannel<Vector4>
	*/

	// RVA: -1 Offset: -1
	private void GetListForChannel<T>(List<T> buffer, int capacity, VertexAttribute channel, int dim, VertexAttributeFormat channelType) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1939E28 Offset: 0x1939E28 VA: 0x1939E28
	|-Mesh.GetListForChannel<object>
	|
	|-RVA: 0x1939F54 Offset: 0x1939F54 VA: 0x1939F54
	|-Mesh.GetListForChannel<Color>
	|
	|-RVA: 0x193A080 Offset: 0x193A080 VA: 0x193A080
	|-Mesh.GetListForChannel<Vector2>
	|
	|-RVA: 0x193A1AC Offset: 0x193A1AC VA: 0x193A1AC
	|-Mesh.GetListForChannel<Vector3>
	|
	|-RVA: 0x193A2D8 Offset: 0x193A2D8 VA: 0x193A2D8
	|-Mesh.GetListForChannel<Vector4>
	*/

	// RVA: 0x24D6274 Offset: 0x24D6274 VA: 0x24D6274
	public Vector3[] get_vertices() { }

	// RVA: 0x24D62C8 Offset: 0x24D62C8 VA: 0x24D62C8
	public void set_vertices(Vector3[] value) { }

	// RVA: 0x24D632C Offset: 0x24D632C VA: 0x24D632C
	public Vector3[] get_normals() { }

	// RVA: 0x24D6380 Offset: 0x24D6380 VA: 0x24D6380
	public void set_normals(Vector3[] value) { }

	// RVA: 0x24D63E4 Offset: 0x24D63E4 VA: 0x24D63E4
	public Vector4[] get_tangents() { }

	// RVA: 0x24D6438 Offset: 0x24D6438 VA: 0x24D6438
	public void set_tangents(Vector4[] value) { }

	// RVA: 0x24D649C Offset: 0x24D649C VA: 0x24D649C
	public Vector2[] get_uv() { }

	// RVA: 0x24D64F0 Offset: 0x24D64F0 VA: 0x24D64F0
	public void set_uv(Vector2[] value) { }

	// RVA: 0x24D6554 Offset: 0x24D6554 VA: 0x24D6554
	public Vector2[] get_uv2() { }

	// RVA: 0x24D65A8 Offset: 0x24D65A8 VA: 0x24D65A8
	public void set_uv2(Vector2[] value) { }

	// RVA: 0x24D660C Offset: 0x24D660C VA: 0x24D660C
	public Vector2[] get_uv3() { }

	// RVA: 0x24D6660 Offset: 0x24D6660 VA: 0x24D6660
	public Vector2[] get_uv4() { }

	// RVA: 0x24D66B4 Offset: 0x24D66B4 VA: 0x24D66B4
	public void set_colors(Color[] value) { }

	// RVA: 0x24D6718 Offset: 0x24D6718 VA: 0x24D6718
	public Color32[] get_colors32() { }

	// RVA: 0x24D6774 Offset: 0x24D6774 VA: 0x24D6774
	public void set_colors32(Color32[] value) { }

	// RVA: 0x24D67E0 Offset: 0x24D67E0 VA: 0x24D67E0
	public void GetVertices(List<Vector3> vertices) { }

	// RVA: 0x24D68E8 Offset: 0x24D68E8 VA: 0x24D68E8
	public void SetVertices(List<Vector3> inVertices) { }

	// RVA: 0x24D6958 Offset: 0x24D6958 VA: 0x24D6958
	public void SetVertices(List<Vector3> inVertices, int start, int length) { }

	// RVA: 0x24D69D4 Offset: 0x24D69D4 VA: 0x24D69D4
	public void GetNormals(List<Vector3> normals) { }

	// RVA: 0x24D6ADC Offset: 0x24D6ADC VA: 0x24D6ADC
	public void SetNormals(List<Vector3> inNormals) { }

	// RVA: 0x24D6B4C Offset: 0x24D6B4C VA: 0x24D6B4C
	public void SetNormals(List<Vector3> inNormals, int start, int length) { }

	// RVA: 0x24D6BC8 Offset: 0x24D6BC8 VA: 0x24D6BC8
	public void GetTangents(List<Vector4> tangents) { }

	// RVA: 0x24D6CD0 Offset: 0x24D6CD0 VA: 0x24D6CD0
	public void SetTangents(List<Vector4> inTangents) { }

	// RVA: 0x24D6D40 Offset: 0x24D6D40 VA: 0x24D6D40
	public void SetTangents(List<Vector4> inTangents, int start, int length) { }

	// RVA: 0x24D6DBC Offset: 0x24D6DBC VA: 0x24D6DBC
	public void GetColors(List<Color> colors) { }

	// RVA: 0x24D6EC4 Offset: 0x24D6EC4 VA: 0x24D6EC4
	public void SetColors(List<Color> inColors) { }

	// RVA: 0x24D6F34 Offset: 0x24D6F34 VA: 0x24D6F34
	public void SetColors(List<Color> inColors, int start, int length) { }

	// RVA: 0x24D6FB0 Offset: 0x24D6FB0 VA: 0x24D6FB0
	public void SetColors(List<Color32> inColors) { }

	// RVA: 0x24D7020 Offset: 0x24D7020 VA: 0x24D7020
	public void SetColors(List<Color32> inColors, int start, int length) { }

	// RVA: -1 Offset: -1
	private void SetUvsImpl<T>(int uvIndex, int dim, List<T> uvs, int start, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193AF30 Offset: 0x193AF30 VA: 0x193AF30
	|-Mesh.SetUvsImpl<object>
	|
	|-RVA: 0x193B030 Offset: 0x193B030 VA: 0x193B030
	|-Mesh.SetUvsImpl<Vector2>
	|
	|-RVA: 0x193B130 Offset: 0x193B130 VA: 0x193B130
	|-Mesh.SetUvsImpl<Vector4>
	*/

	// RVA: 0x24D70A4 Offset: 0x24D70A4 VA: 0x24D70A4
	public void SetUVs(int channel, List<Vector2> uvs) { }

	// RVA: 0x24D71A0 Offset: 0x24D71A0 VA: 0x24D71A0
	public void SetUVs(int channel, List<Vector4> uvs) { }

	// RVA: 0x24D711C Offset: 0x24D711C VA: 0x24D711C
	public void SetUVs(int channel, List<Vector2> uvs, int start, int length) { }

	// RVA: 0x24D7218 Offset: 0x24D7218 VA: 0x24D7218
	public void SetUVs(int channel, List<Vector4> uvs, int start, int length) { }

	// RVA: -1 Offset: -1
	private void GetUVsImpl<T>(int uvIndex, List<T> uvs, int dim) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193A3E0 Offset: 0x193A3E0 VA: 0x193A3E0
	|-Mesh.GetUVsImpl<object>
	|
	|-RVA: 0x193A508 Offset: 0x193A508 VA: 0x193A508
	|-Mesh.GetUVsImpl<Vector2>
	*/

	// RVA: 0x24D729C Offset: 0x24D729C VA: 0x24D729C
	public void GetUVs(int channel, List<Vector2> uvs) { }

	// RVA: 0x24D7308 Offset: 0x24D7308 VA: 0x24D7308
	private void PrintErrorCantAccessIndices() { }

	// RVA: 0x24D7420 Offset: 0x24D7420 VA: 0x24D7420
	private bool CheckCanAccessSubmesh(int submesh, bool errorAboutTriangles) { }

	// RVA: 0x24D7550 Offset: 0x24D7550 VA: 0x24D7550
	private bool CheckCanAccessSubmeshTriangles(int submesh) { }

	// RVA: 0x24D7558 Offset: 0x24D7558 VA: 0x24D7558
	private bool CheckCanAccessSubmeshIndices(int submesh) { }

	// RVA: 0x24D7560 Offset: 0x24D7560 VA: 0x24D7560
	public int[] get_triangles() { }

	// RVA: 0x24D761C Offset: 0x24D761C VA: 0x24D761C
	public void set_triangles(int[] value) { }

	// RVA: 0x24D77A0 Offset: 0x24D77A0 VA: 0x24D77A0
	public int[] GetTriangles(int submesh) { }

	// RVA: 0x24D77A8 Offset: 0x24D77A8 VA: 0x24D77A8
	public int[] GetTriangles(int submesh, bool applyBaseVertex) { }

	// RVA: 0x24D7858 Offset: 0x24D7858 VA: 0x24D7858
	public void GetTriangles(List<int> triangles, int submesh) { }

	// RVA: 0x24D7860 Offset: 0x24D7860 VA: 0x24D7860
	public void GetTriangles(List<int> triangles, int submesh, bool applyBaseVertex) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB6FDC Offset: 0xDB6FDC VA: 0xDB6FDC
	// RVA: 0x24D79F4 Offset: 0x24D79F4 VA: 0x24D79F4
	public int[] GetIndices(int submesh) { }

	// RVA: 0x24D79FC Offset: 0x24D79FC VA: 0x24D79FC
	public int[] GetIndices(int submesh, bool applyBaseVertex) { }

	// RVA: 0x24D7AAC Offset: 0x24D7AAC VA: 0x24D7AAC
	private void CheckIndicesArrayRange(int valuesLength, int start, int length) { }

	// RVA: 0x24D76F4 Offset: 0x24D76F4 VA: 0x24D76F4
	private void SetTrianglesImpl(int submesh, IndexFormat indicesFormat, Array triangles, int trianglesArrayLength, int start, int length, bool calculateBounds, int baseVertex) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB6FEC Offset: 0xDB6FEC VA: 0xDB6FEC
	// RVA: 0x24D7C5C Offset: 0x24D7C5C VA: 0x24D7C5C
	public void SetTriangles(int[] triangles, int submesh) { }

	// RVA: 0x24D7C68 Offset: 0x24D7C68 VA: 0x24D7C68
	public void SetTriangles(int[] triangles, int submesh, bool calculateBounds, int baseVertex) { }

	// RVA: 0x24D7CD8 Offset: 0x24D7CD8 VA: 0x24D7CD8
	public void SetTriangles(int[] triangles, int trianglesStart, int trianglesLength, int submesh, bool calculateBounds = True, int baseVertex = 0) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB6FFC Offset: 0xDB6FFC VA: 0xDB6FFC
	// RVA: 0x24D7D7C Offset: 0x24D7D7C VA: 0x24D7D7C
	public void SetTriangles(List<int> triangles, int submesh) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB700C Offset: 0xDB700C VA: 0xDB700C
	// RVA: 0x24D7E18 Offset: 0x24D7E18 VA: 0x24D7E18
	public void SetTriangles(List<int> triangles, int submesh, bool calculateBounds) { }

	// RVA: 0x24D7D88 Offset: 0x24D7D88 VA: 0x24D7D88
	public void SetTriangles(List<int> triangles, int submesh, bool calculateBounds, int baseVertex) { }

	// RVA: 0x24D7E24 Offset: 0x24D7E24 VA: 0x24D7E24
	public void SetTriangles(List<int> triangles, int trianglesStart, int trianglesLength, int submesh, bool calculateBounds = True, int baseVertex = 0) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB701C Offset: 0xDB701C VA: 0xDB701C
	// RVA: 0x24D7F58 Offset: 0x24D7F58 VA: 0x24D7F58
	public void SetIndices(int[] indices, MeshTopology topology, int submesh) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB702C Offset: 0xDB702C VA: 0xDB702C
	// RVA: 0x24D7FE8 Offset: 0x24D7FE8 VA: 0x24D7FE8
	public void SetIndices(int[] indices, MeshTopology topology, int submesh, bool calculateBounds) { }

	// RVA: 0x24D7F64 Offset: 0x24D7F64 VA: 0x24D7F64
	public void SetIndices(int[] indices, MeshTopology topology, int submesh, bool calculateBounds, int baseVertex) { }

	// RVA: 0x24D7FF4 Offset: 0x24D7FF4 VA: 0x24D7FF4
	public void SetIndices(int[] indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, bool calculateBounds = True, int baseVertex = 0) { }

	// RVA: 0x24D80E4 Offset: 0x24D80E4 VA: 0x24D80E4
	public BoneWeight[] get_boneWeights() { }

	// RVA: 0x24D8124 Offset: 0x24D8124 VA: 0x24D8124
	public void set_boneWeights(BoneWeight[] value) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB703C Offset: 0xDB703C VA: 0xDB703C
	// RVA: 0x24D8174 Offset: 0x24D8174 VA: 0x24D8174
	public void Clear() { }

	// RVA: 0x24D81B8 Offset: 0x24D81B8 VA: 0x24D81B8
	public void RecalculateBounds() { }

	// RVA: 0x24D82A8 Offset: 0x24D82A8 VA: 0x24D82A8
	public void RecalculateNormals() { }

	// RVA: 0x24D8398 Offset: 0x24D8398 VA: 0x24D8398
	public void RecalculateTangents() { }

	// RVA: 0x24D8488 Offset: 0x24D8488 VA: 0x24D8488
	public void MarkDynamic() { }

	// RVA: 0x24D8500 Offset: 0x24D8500 VA: 0x24D8500
	public void UploadMeshData(bool markNoLongerReadable) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB704C Offset: 0xDB704C VA: 0xDB704C
	// RVA: 0x24D858C Offset: 0x24D858C VA: 0x24D858C
	public void CombineMeshes(CombineInstance[] combine, bool mergeSubMeshes, bool useMatrices) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB705C Offset: 0xDB705C VA: 0xDB705C
	// RVA: 0x24D85F8 Offset: 0x24D85F8 VA: 0x24D85F8
	public void CombineMeshes(CombineInstance[] combine, bool mergeSubMeshes) { }

	// RVA: 0x24D5B98 Offset: 0x24D5B98 VA: 0x24D5B98
	private void get_bounds_Injected(out Bounds ret) { }

	// RVA: 0x24D5C38 Offset: 0x24D5C38 VA: 0x24D5C38
	private void set_bounds_Injected(ref Bounds value) { }
}

// Namespace: UnityEngine
[UsedByNativeCodeAttribute] // RVA: 0xDAE528 Offset: 0xDAE528 VA: 0xDAE528
[Serializable]
