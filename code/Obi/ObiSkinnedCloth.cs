// namespace: Obi
// kind: class
// source: dump.cs lines 402706-402807

public class ObiSkinnedCloth : ObiClothBase // TypeDefIndex: 7410
{
	// Fields
	private static ProfilerMarker m_SetTargetSkinPerfMarker; // 0x0
	private static ProfilerMarker m_SortSkinInputsPerfMarker; // 0x8
	private static ProfilerMarker m_SetSkinInputsPerfMarker; // 0x10
	private static ProfilerMarker m_BakeMeshPerfMarker; // 0x18
	[SerializeField] // RVA: 0xE268A4 Offset: 0xE268A4 VA: 0xE268A4
	protected ObiSkinnedClothBlueprint m_SkinnedClothBlueprint; // 0xB0
	[SerializeField] // RVA: 0xE268B4 Offset: 0xE268B4 VA: 0xE268B4
	protected bool _tetherConstraintsEnabled; // 0xB8
	[SerializeField] // RVA: 0xE268C4 Offset: 0xE268C4 VA: 0xE268C4
	protected float _tetherCompliance; // 0xBC
	[SerializeField] // RVA: 0xE268D4 Offset: 0xE268D4 VA: 0xE268D4
	[RangeAttribute] // RVA: 0xE268D4 Offset: 0xE268D4 VA: 0xE268D4
	protected float _tetherScale; // 0xC0
	private SkinnedMeshRenderer skin; // 0xC8
	[HideInInspector] // RVA: 0xE26918 Offset: 0xE26918 VA: 0xE26918
	public List<Vector3> bakedVertices; // 0xD0
	[HideInInspector] // RVA: 0xE26928 Offset: 0xE26928 VA: 0xE26928
	public List<Vector3> bakedNormals; // 0xD8
	[HideInInspector] // RVA: 0xE26938 Offset: 0xE26938 VA: 0xE26938
	public List<Vector4> bakedTangents; // 0xE0
	[HideInInspector] // RVA: 0xE26948 Offset: 0xE26948 VA: 0xE26948
	public Mesh bakedMesh; // 0xE8
	private Vector3[] sortedPoints; // 0xF0
	private Vector3[] sortedNormals; // 0xF8

	// Properties
	public override ObiActorBlueprint blueprint { get; }
	public override ObiClothBlueprintBase clothBlueprintBase { get; }
	public bool tetherConstraintsEnabled { get; set; }
	public float tetherCompliance { get; set; }
	public float tetherScale { get; set; }
	public ObiSkinnedClothBlueprint skinnedClothBlueprint { get; set; }

	// Methods

	// RVA: 0x1C7EB88 Offset: 0x1C7EB88 VA: 0x1C7EB88 Slot: 15
	public override ObiActorBlueprint get_blueprint() { }

	// RVA: 0x1C7EB90 Offset: 0x1C7EB90 VA: 0x1C7EB90 Slot: 31
	public override ObiClothBlueprintBase get_clothBlueprintBase() { }

	// RVA: 0x1C7EB98 Offset: 0x1C7EB98 VA: 0x1C7EB98
	public bool get_tetherConstraintsEnabled() { }

	// RVA: 0x1C7EBA0 Offset: 0x1C7EBA0 VA: 0x1C7EBA0
	public void set_tetherConstraintsEnabled(bool value) { }

	// RVA: 0x1C7EBCC Offset: 0x1C7EBCC VA: 0x1C7EBCC
	public float get_tetherCompliance() { }

	// RVA: 0x1C7EBD4 Offset: 0x1C7EBD4 VA: 0x1C7EBD4
	public void set_tetherCompliance(float value) { }

	// RVA: 0x1C7EBE8 Offset: 0x1C7EBE8 VA: 0x1C7EBE8
	public float get_tetherScale() { }

	// RVA: 0x1C7EBF0 Offset: 0x1C7EBF0 VA: 0x1C7EBF0
	public void set_tetherScale(float value) { }

	// RVA: 0x1C7EC10 Offset: 0x1C7EC10 VA: 0x1C7EC10
	public ObiSkinnedClothBlueprint get_skinnedClothBlueprint() { }

	// RVA: 0x1C7EC18 Offset: 0x1C7EC18 VA: 0x1C7EC18
	public void set_skinnedClothBlueprint(ObiSkinnedClothBlueprint value) { }

	// RVA: 0x1C7ECD0 Offset: 0x1C7ECD0 VA: 0x1C7ECD0 Slot: 24
	public override void LoadBlueprint(ObiSolver solver) { }

	// RVA: 0x1C7EE70 Offset: 0x1C7EE70 VA: 0x1C7EE70 Slot: 18
	protected override void OnValidate() { }

	// RVA: 0x1C7EDF0 Offset: 0x1C7EDF0 VA: 0x1C7EDF0
	private void SetupRuntimeConstraints() { }

	// RVA: 0x1C7EE98 Offset: 0x1C7EE98 VA: 0x1C7EE98 Slot: 16
	protected override void OnEnable() { }

	// RVA: 0x1C7EFF4 Offset: 0x1C7EFF4 VA: 0x1C7EFF4 Slot: 17
	protected override void OnDisable() { }

	// RVA: 0x1C7EF04 Offset: 0x1C7EF04 VA: 0x1C7EF04
	private void CreateBakedMeshIfNeeded() { }

	// RVA: 0x1C7F0C4 Offset: 0x1C7F0C4 VA: 0x1C7F0C4
	private void SetTargetSkin() { }

	// RVA: 0x1C7F9D4 Offset: 0x1C7F9D4 VA: 0x1C7F9D4 Slot: 26
	public override void BeginStep(float stepTime) { }

	// RVA: 0x1C7FBD8 Offset: 0x1C7FBD8 VA: 0x1C7FBD8
	public void .ctor() { }

	// RVA: 0x1C7FCA0 Offset: 0x1C7FCA0 VA: 0x1C7FCA0
	private static void .cctor() { }
}

// Namespace: Obi
[AddComponentMenu] // RVA: 0xE256B0 Offset: 0xE256B0 VA: 0xE256B0
[RequireComponent] // RVA: 0xE256B0 Offset: 0xE256B0 VA: 0xE256B0
