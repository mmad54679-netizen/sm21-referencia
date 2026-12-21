// namespace: Obi
// kind: class
// source: dump.cs lines 404251-404331

public abstract class ObiClothRendererBase : MonoBehaviour // TypeDefIndex: 7448
{
	// Fields
	private static ProfilerMarker m_UpdateClothRendererPerfMarker; // 0x0
	protected ObiClothBase cloth; // 0x18
	protected List<Vector3> restNormals; // 0x20
	protected List<Vector4> restTangents; // 0x28
	protected List<Vector3> clothVertices; // 0x30
	protected List<Vector3> clothNormals; // 0x38
	protected List<Vector4> clothTangents; // 0x40
	public ObiClothRendererBase.TangentSpaceUpdateMode tangentSpaceUpdate; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE26E14 Offset: 0xE26E14 VA: 0xE26E14
	private ObiActor.ActorCallback OnRendererUpdated; // 0x50
	private Matrix4x4 space; // 0x58
	[HideInInspector] // RVA: 0xE26E24 Offset: 0xE26E24 VA: 0xE26E24
	public Mesh clothMesh; // 0x98

	// Properties
	public virtual HalfEdgeMesh topology { get; }
	public virtual Matrix4x4 renderMatrix { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE28758 Offset: 0xE28758 VA: 0xE28758
	// RVA: 0x198FDE4 Offset: 0x198FDE4 VA: 0x198FDE4
	public void add_OnRendererUpdated(ObiActor.ActorCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE28768 Offset: 0xE28768 VA: 0xE28768
	// RVA: 0x198FD40 Offset: 0x198FD40 VA: 0x198FD40
	public void remove_OnRendererUpdated(ObiActor.ActorCallback value) { }

	// RVA: 0x1990AD8 Offset: 0x1990AD8 VA: 0x1990AD8 Slot: 4
	public virtual HalfEdgeMesh get_topology() { }

	// RVA: 0x1990B0C Offset: 0x1990B0C VA: 0x1990B0C Slot: 5
	public virtual Matrix4x4 get_renderMatrix() { }

	// RVA: 0x1990B48 Offset: 0x1990B48 VA: 0x1990B48 Slot: 6
	protected virtual void Awake() { }

	// RVA: 0x1990C70 Offset: 0x1990C70 VA: 0x1990C70 Slot: 7
	protected virtual void OnDestroy() { }

	// RVA: 0x1990DAC Offset: 0x1990DAC VA: 0x1990DAC Slot: 8
	protected virtual void OnEnable() { }

	// RVA: 0x1990E38 Offset: 0x1990E38 VA: 0x1990E38 Slot: 9
	protected virtual void OnDisable() { }

	// RVA: 0x1990EC4 Offset: 0x1990EC4 VA: 0x1990EC4 Slot: 10
	protected virtual void GetClothMeshData() { }

	// RVA: 0x1990F84 Offset: 0x1990F84 VA: 0x1990F84 Slot: 11
	protected virtual void SetClothMeshData() { }

	// RVA: 0x1991044 Offset: 0x1991044 VA: 0x1991044 Slot: 12
	protected virtual void OnBlueprintLoaded(ObiActor actor, ObiActorBlueprint blueprint) { }

	// RVA: 0x1991048 Offset: 0x1991048 VA: 0x1991048 Slot: 13
	protected virtual void OnBlueprintUnloaded(ObiActor actor, ObiActorBlueprint blueprint) { }

	// RVA: 0x199104C Offset: 0x199104C VA: 0x199104C Slot: 14
	protected virtual void SetupUpdate() { }

	// RVA: 0x1991050 Offset: 0x1991050 VA: 0x1991050 Slot: 15
	protected virtual void UpdateActiveVertex(ObiSolver solver, int actorIndex, int meshVertexIndex) { }

	// RVA: 0x19915D8 Offset: 0x19915D8 VA: 0x19915D8 Slot: 16
	protected virtual void UpdateInactiveVertex(ObiSolver solver, int actorIndex, int meshVertexIndex) { }

	// RVA: 0x19915DC Offset: 0x19915DC VA: 0x19915DC Slot: 17
	public virtual void UpdateRenderer(ObiActor actor) { }

	// RVA: 0x1991980 Offset: 0x1991980 VA: 0x1991980
	protected void .ctor() { }

	// RVA: 0x1991A78 Offset: 0x1991A78 VA: 0x1991A78
	private static void .cctor() { }
}

// Namespace: 
