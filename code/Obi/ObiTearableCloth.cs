// namespace: Obi
// kind: class
// source: dump.cs lines 402808-402911

public class ObiTearableCloth : ObiClothBase // TypeDefIndex: 7411
{
	// Fields
	private static ProfilerMarker m_TearingPerfMarker; // 0x0
	public ObiTearableClothBlueprint m_TearableClothBlueprint; // 0xB0
	public bool tearingEnabled; // 0xB8
	public float tearResistanceMultiplier; // 0xBC
	public int tearRate; // 0xC0
	[RangeAttribute] // RVA: 0xE26958 Offset: 0xE26958 VA: 0xE26958
	public float tearDebilitation; // 0xC4
	[HideInInspector] // RVA: 0xE26970 Offset: 0xE26970 VA: 0xE26970
	public float[] tearResistance; // 0xC8
	[HideInInspector] // RVA: 0xE26980 Offset: 0xE26980 VA: 0xE26980
	public int[] deformableTriangles; // 0xD0
	[HideInInspector] // RVA: 0xE26990 Offset: 0xE26990 VA: 0xE26990
	public HalfEdgeMesh topology; // 0xD8
	[CompilerGeneratedAttribute] // RVA: 0xE269A0 Offset: 0xE269A0 VA: 0xE269A0
	private ObiTearableCloth.ClothTornCallback OnClothTorn; // 0xE0
	private int btch; // 0xE8
	private int ctr; // 0xEC

	// Properties
	public override ObiActorBlueprint blueprint { get; }
	public override ObiClothBlueprintBase clothBlueprintBase { get; }
	public ObiTearableClothBlueprint clothBlueprint { get; set; }

	// Methods

	// RVA: 0x1C8C6D8 Offset: 0x1C8C6D8 VA: 0x1C8C6D8 Slot: 15
	public override ObiActorBlueprint get_blueprint() { }

	// RVA: 0x1C8C6E0 Offset: 0x1C8C6E0 VA: 0x1C8C6E0 Slot: 31
	public override ObiClothBlueprintBase get_clothBlueprintBase() { }

	// RVA: 0x1C8C6E8 Offset: 0x1C8C6E8 VA: 0x1C8C6E8
	public ObiTearableClothBlueprint get_clothBlueprint() { }

	// RVA: 0x1C8C6F0 Offset: 0x1C8C6F0 VA: 0x1C8C6F0
	public void set_clothBlueprint(ObiTearableClothBlueprint value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE280F8 Offset: 0xE280F8 VA: 0xE280F8
	// RVA: 0x1C8C7A8 Offset: 0x1C8C7A8 VA: 0x1C8C7A8
	public void add_OnClothTorn(ObiTearableCloth.ClothTornCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE28108 Offset: 0xE28108 VA: 0xE28108
	// RVA: 0x1C8C84C Offset: 0x1C8C84C VA: 0x1C8C84C
	public void remove_OnClothTorn(ObiTearableCloth.ClothTornCallback value) { }

	// RVA: 0x1C8C8F0 Offset: 0x1C8C8F0 VA: 0x1C8C8F0 Slot: 24
	public override void LoadBlueprint(ObiSolver solver) { }

	// RVA: 0x1C8CB04 Offset: 0x1C8CB04 VA: 0x1C8CB04
	private void SetupRuntimeConstraints() { }

	// RVA: 0x1C8CB70 Offset: 0x1C8CB70 VA: 0x1C8CB70 Slot: 18
	protected override void OnValidate() { }

	// RVA: 0x1C8CB98 Offset: 0x1C8CB98 VA: 0x1C8CB98 Slot: 27
	public override void Substep(float substepTime) { }

	// RVA: 0x1C8CBF8 Offset: 0x1C8CBF8 VA: 0x1C8CBF8
	private void ApplyTearing(float substepTime) { }

	// RVA: 0x1C8D150 Offset: 0x1C8D150 VA: 0x1C8D150
	public bool Tear(StructuralConstraint edge) { }

	// RVA: 0x1C8D3AC Offset: 0x1C8D3AC VA: 0x1C8D3AC
	private bool TopologySplitAttempt(ref int splitSolverIndex, ref int intactSolverIndex, out Vector3 point, out Vector3 normal, List<HalfEdgeMesh.Face> updatedFaces, HashSet<int> updatedHalfEdges) { }

	// RVA: 0x1C8DD98 Offset: 0x1C8DD98 VA: 0x1C8DD98
	private void SplitParticle(int splitActorIndex) { }

	// RVA: 0x1C8D85C Offset: 0x1C8D85C VA: 0x1C8D85C
	private void WeakenCutPoint(int splitActorIndex, Vector3 point, Vector3 normal) { }

	// RVA: 0x1C8EF84 Offset: 0x1C8EF84 VA: 0x1C8EF84
	private void ClassifyFaces(HalfEdgeMesh.Vertex vertex, Plane plane, List<HalfEdgeMesh.Face> side1, List<HalfEdgeMesh.Face> side2) { }

	// RVA: 0x1C8E5F8 Offset: 0x1C8E5F8 VA: 0x1C8E5F8
	private bool SplitTopologyAtVertex(int vertexIndex, Plane plane, List<HalfEdgeMesh.Face> updatedFaces, HashSet<int> updatedEdgeIndices) { }

	// RVA: 0x1C8DF5C Offset: 0x1C8DF5C VA: 0x1C8DF5C
	private void UpdateTornDistanceConstraints(HashSet<int> updatedHalfEdges) { }

	// RVA: 0x1C8E3EC Offset: 0x1C8E3EC VA: 0x1C8E3EC
	private void UpdateTornBendConstraints(int splitSolverIndex) { }

	// RVA: 0x1C8F5B8 Offset: 0x1C8F5B8 VA: 0x1C8F5B8 Slot: 32
	public override void UpdateDeformableTriangles() { }

	// RVA: 0x1C8F750 Offset: 0x1C8F750 VA: 0x1C8F750
	public void OnDrawGizmosSelected() { }

	// RVA: 0x1C8F754 Offset: 0x1C8F754 VA: 0x1C8F754
	public void Update() { }

	// RVA: 0x1C8F758 Offset: 0x1C8F758 VA: 0x1C8F758
	public void .ctor() { }

	// RVA: 0x1C8F77C Offset: 0x1C8F77C VA: 0x1C8F77C
	private static void .cctor() { }
}

// Namespace: 
