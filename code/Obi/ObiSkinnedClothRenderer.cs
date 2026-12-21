// namespace: Obi
// kind: class
// source: dump.cs lines 404370-404407

public class ObiSkinnedClothRenderer : ObiClothRendererBase // TypeDefIndex: 7451
{
	// Fields
	private SkinnedMeshRenderer skin; // 0xA0
	private Matrix4x4 local2Root; // 0xA8
	private List<Material> rendererMaterials; // 0xE8

	// Properties
	public override Matrix4x4 renderMatrix { get; }

	// Methods

	// RVA: 0x1C817AC Offset: 0x1C817AC VA: 0x1C817AC Slot: 5
	public override Matrix4x4 get_renderMatrix() { }

	// RVA: 0x1C8187C Offset: 0x1C8187C VA: 0x1C8187C Slot: 6
	protected override void Awake() { }

	// RVA: 0x1C818DC Offset: 0x1C818DC VA: 0x1C818DC Slot: 12
	protected override void OnBlueprintLoaded(ObiActor actor, ObiActorBlueprint blueprint) { }

	// RVA: 0x1C81A38 Offset: 0x1C81A38 VA: 0x1C81A38 Slot: 14
	protected override void SetupUpdate() { }

	// RVA: 0x1C81B90 Offset: 0x1C81B90 VA: 0x1C81B90 Slot: 16
	protected override void UpdateInactiveVertex(ObiSolver solver, int actorIndex, int meshVertexIndex) { }

	// RVA: 0x1C81DE4 Offset: 0x1C81DE4 VA: 0x1C81DE4 Slot: 17
	public override void UpdateRenderer(ObiActor actor) { }

	// RVA: 0x1C820C8 Offset: 0x1C820C8 VA: 0x1C820C8
	public void .ctor() { }
}

// Namespace: Obi
[AddComponentMenu] // RVA: 0xE25AB4 Offset: 0xE25AB4 VA: 0xE25AB4
[ExecuteInEditMode] // RVA: 0xE25AB4 Offset: 0xE25AB4 VA: 0xE25AB4
[RequireComponent] // RVA: 0xE25AB4 Offset: 0xE25AB4 VA: 0xE25AB4
