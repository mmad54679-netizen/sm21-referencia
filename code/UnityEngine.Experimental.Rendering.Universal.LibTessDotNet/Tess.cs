// namespace: UnityEngine.Experimental.Rendering.Universal.LibTessDotNet
// kind: class
// source: dump.cs lines 347703-347898

internal class Tess // TypeDefIndex: 5915
{
	// Fields
	private Mesh _mesh; // 0x10
	private Vec3 _normal; // 0x18
	private Vec3 _sUnit; // 0x24
	private Vec3 _tUnit; // 0x30
	private float _bminX; // 0x3C
	private float _bminY; // 0x40
	private float _bmaxX; // 0x44
	private float _bmaxY; // 0x48
	private WindingRule _windingRule; // 0x4C
	private Dict<Tess.ActiveRegion> _dict; // 0x50
	private PriorityQueue<MeshUtils.Vertex> _pq; // 0x58
	private MeshUtils.Vertex _event; // 0x60
	private CombineCallback _combineCallback; // 0x68
	private ContourVertex[] _vertices; // 0x70
	private int _vertexCount; // 0x78
	private int[] _elements; // 0x80
	private int _elementCount; // 0x88
	public float SUnitX; // 0x8C
	public float SUnitY; // 0x90
	public float SentinelCoord; // 0x94
	public bool NoEmptyPolygons; // 0x98
	public bool UsePooling; // 0x99

	// Properties
	public Vec3 Normal { get; set; }
	public ContourVertex[] Vertices { get; }
	public int VertexCount { get; }
	public int[] Elements { get; }
	public int ElementCount { get; }

	// Methods

	// RVA: 0x1C22618 Offset: 0x1C22618 VA: 0x1C22618
	private Tess.ActiveRegion RegionBelow(Tess.ActiveRegion reg) { }

	// RVA: 0x1C22644 Offset: 0x1C22644 VA: 0x1C22644
	private Tess.ActiveRegion RegionAbove(Tess.ActiveRegion reg) { }

	// RVA: 0x1C22670 Offset: 0x1C22670 VA: 0x1C22670
	private bool EdgeLeq(Tess.ActiveRegion reg1, Tess.ActiveRegion reg2) { }

	// RVA: 0x1C22784 Offset: 0x1C22784 VA: 0x1C22784
	private void DeleteRegion(Tess.ActiveRegion reg) { }

	// RVA: 0x1C227FC Offset: 0x1C227FC VA: 0x1C227FC
	private void FixUpperEdge(Tess.ActiveRegion reg, MeshUtils.Edge newEdge) { }

	// RVA: 0x1C22844 Offset: 0x1C22844 VA: 0x1C22844
	private Tess.ActiveRegion TopLeftRegion(Tess.ActiveRegion reg) { }

	// RVA: 0x1C22904 Offset: 0x1C22904 VA: 0x1C22904
	private Tess.ActiveRegion TopRightRegion(Tess.ActiveRegion reg) { }

	// RVA: 0x1C22964 Offset: 0x1C22964 VA: 0x1C22964
	private Tess.ActiveRegion AddRegionBelow(Tess.ActiveRegion regAbove, MeshUtils.Edge eNewUp) { }

	// RVA: 0x1C22A20 Offset: 0x1C22A20 VA: 0x1C22A20
	private void ComputeWinding(Tess.ActiveRegion reg) { }

	// RVA: 0x1C22A78 Offset: 0x1C22A78 VA: 0x1C22A78
	private void FinishRegion(Tess.ActiveRegion reg) { }

	// RVA: 0x1C22AAC Offset: 0x1C22AAC VA: 0x1C22AAC
	private MeshUtils.Edge FinishLeftRegions(Tess.ActiveRegion regFirst, Tess.ActiveRegion regLast) { }

	// RVA: 0x1C22BE0 Offset: 0x1C22BE0 VA: 0x1C22BE0
	private void AddRightEdges(Tess.ActiveRegion regUp, MeshUtils.Edge eFirst, MeshUtils.Edge eLast, MeshUtils.Edge eTopLeft, bool cleanUp) { }

	// RVA: 0x1C2316C Offset: 0x1C2316C VA: 0x1C2316C
	private void SpliceMergeVertices(MeshUtils.Edge e1, MeshUtils.Edge e2) { }

	// RVA: 0x1C23184 Offset: 0x1C23184 VA: 0x1C23184
	private void VertexWeights(MeshUtils.Vertex isect, MeshUtils.Vertex org, MeshUtils.Vertex dst, out float w0, out float w1) { }

	// RVA: 0x1C23280 Offset: 0x1C23280 VA: 0x1C23280
	private void GetIntersectData(MeshUtils.Vertex isect, MeshUtils.Vertex orgUp, MeshUtils.Vertex dstUp, MeshUtils.Vertex orgLo, MeshUtils.Vertex dstLo) { }

	// RVA: 0x1C22DA0 Offset: 0x1C22DA0 VA: 0x1C22DA0
	private bool CheckForRightSplice(Tess.ActiveRegion regUp) { }

	// RVA: 0x1C234F8 Offset: 0x1C234F8 VA: 0x1C234F8
	private bool CheckForLeftSplice(Tess.ActiveRegion regUp) { }

	// RVA: 0x1C23668 Offset: 0x1C23668 VA: 0x1C23668
	private bool CheckForIntersect(Tess.ActiveRegion regUp) { }

	// RVA: 0x1C22F3C Offset: 0x1C22F3C VA: 0x1C22F3C
	private void WalkDirtyRegions(Tess.ActiveRegion regUp) { }

	// RVA: 0x1C23C54 Offset: 0x1C23C54 VA: 0x1C23C54
	private void ConnectRightVertex(Tess.ActiveRegion regUp, MeshUtils.Edge eBottomLeft) { }

	// RVA: 0x1C23E54 Offset: 0x1C23E54 VA: 0x1C23E54
	private void ConnectLeftDegenerate(Tess.ActiveRegion regUp, MeshUtils.Vertex vEvent) { }

	// RVA: 0x1C2403C Offset: 0x1C2403C VA: 0x1C2403C
	private void ConnectLeftVertex(MeshUtils.Vertex vEvent) { }

	// RVA: 0x1C23F64 Offset: 0x1C23F64 VA: 0x1C23F64
	private void SweepEvent(MeshUtils.Vertex vEvent) { }

	// RVA: 0x1C2425C Offset: 0x1C2425C VA: 0x1C2425C
	private void AddSentinel(float smin, float smax, float t) { }

	// RVA: 0x1C24374 Offset: 0x1C24374 VA: 0x1C24374
	private void InitEdgeDict() { }

	// RVA: 0x1C24440 Offset: 0x1C24440 VA: 0x1C24440
	private void DoneEdgeDict() { }

	// RVA: 0x1C244BC Offset: 0x1C244BC VA: 0x1C244BC
	private void RemoveDegenerateEdges() { }

	// RVA: 0x1C24600 Offset: 0x1C24600 VA: 0x1C24600
	private void InitPriorityQ() { }

	// RVA: 0x1C247BC Offset: 0x1C247BC VA: 0x1C247BC
	private void DonePriorityQ() { }

	// RVA: 0x1C247C4 Offset: 0x1C247C4 VA: 0x1C247C4
	private void RemoveDegenerateFaces() { }

	// RVA: 0x1C2485C Offset: 0x1C2485C VA: 0x1C2485C
	protected void ComputeInterior() { }

	// RVA: 0x1C24960 Offset: 0x1C24960 VA: 0x1C24960
	public Vec3 get_Normal() { }

	// RVA: 0x1C2496C Offset: 0x1C2496C VA: 0x1C2496C
	public void set_Normal(Vec3 value) { }

	// RVA: 0x1C24978 Offset: 0x1C24978 VA: 0x1C24978
	public ContourVertex[] get_Vertices() { }

	// RVA: 0x1C24980 Offset: 0x1C24980 VA: 0x1C24980
	public int get_VertexCount() { }

	// RVA: 0x1C24988 Offset: 0x1C24988 VA: 0x1C24988
	public int[] get_Elements() { }

	// RVA: 0x1C24990 Offset: 0x1C24990 VA: 0x1C24990
	public int get_ElementCount() { }

	// RVA: 0x1C24998 Offset: 0x1C24998 VA: 0x1C24998
	public void .ctor() { }

	// RVA: 0x1C24A4C Offset: 0x1C24A4C VA: 0x1C24A4C
	private void ComputeNormal(ref Vec3 norm) { }

	// RVA: 0x1C25270 Offset: 0x1C25270 VA: 0x1C25270
	private void CheckOrientation() { }

	// RVA: 0x1C253A0 Offset: 0x1C253A0 VA: 0x1C253A0
	private void ProjectPolygon() { }

	// RVA: 0x1C25764 Offset: 0x1C25764 VA: 0x1C25764
	private void TessellateMonoRegion(MeshUtils.Face face) { }

	// RVA: 0x1C25954 Offset: 0x1C25954 VA: 0x1C25954
	private void TessellateInterior() { }

	// RVA: 0x1C259C0 Offset: 0x1C259C0 VA: 0x1C259C0
	private void DiscardExterior() { }

	// RVA: 0x1C25A28 Offset: 0x1C25A28 VA: 0x1C25A28
	private void SetWindingNumber(int value, bool keepOnlyBoundary) { }

	// RVA: 0x1C25AF8 Offset: 0x1C25AF8 VA: 0x1C25AF8
	private int GetNeighbourFace(MeshUtils.Edge edge) { }

	// RVA: 0x1C25B34 Offset: 0x1C25B34 VA: 0x1C25B34
	private void OutputPolymesh(ElementType elementType, int polySize) { }

	// RVA: 0x1C25F68 Offset: 0x1C25F68 VA: 0x1C25F68
	private void OutputContours() { }

	// RVA: 0x1C2617C Offset: 0x1C2617C VA: 0x1C2617C
	private float SignedArea(ContourVertex[] vertices) { }

	// RVA: 0x1C2621C Offset: 0x1C2621C VA: 0x1C2621C
	public void AddContour(ContourVertex[] vertices) { }

	// RVA: 0x1C26224 Offset: 0x1C26224 VA: 0x1C26224
	public void AddContour(ContourVertex[] vertices, ContourOrientation forceOrientation) { }

	// RVA: 0x1C263F4 Offset: 0x1C263F4 VA: 0x1C263F4
	public void Tessellate(WindingRule windingRule, ElementType elementType, int polySize) { }

	// RVA: 0x1C263FC Offset: 0x1C263FC VA: 0x1C263FC
	public void Tessellate(WindingRule windingRule, ElementType elementType, int polySize, CombineCallback combineCallback) { }
}

// Namespace: 
