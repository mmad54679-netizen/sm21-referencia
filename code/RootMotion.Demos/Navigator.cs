// namespace: RootMotion.Demos
// kind: class
// source: dump.cs lines 425144-425216

public class Navigator // TypeDefIndex: 7912
{
	// Fields
	[TooltipAttribute] // RVA: 0xE2D350 Offset: 0xE2D350 VA: 0xE2D350
	public bool activeTargetSeeking; // 0x10
	[TooltipAttribute] // RVA: 0xE2D388 Offset: 0xE2D388 VA: 0xE2D388
	public float cornerRadius; // 0x14
	[TooltipAttribute] // RVA: 0xE2D3C0 Offset: 0xE2D3C0 VA: 0xE2D3C0
	public float recalculateOnPathDistance; // 0x18
	[TooltipAttribute] // RVA: 0xE2D3F8 Offset: 0xE2D3F8 VA: 0xE2D3F8
	public float maxSampleDistance; // 0x1C
	[TooltipAttribute] // RVA: 0xE2D430 Offset: 0xE2D430 VA: 0xE2D430
	public float nextPathInterval; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE2D468 Offset: 0xE2D468 VA: 0xE2D468
	private Vector3 <normalizedDeltaPosition>k__BackingField; // 0x24
	[CompilerGeneratedAttribute] // RVA: 0xE2D478 Offset: 0xE2D478 VA: 0xE2D478
	private Navigator.State <state>k__BackingField; // 0x30
	private Transform transform; // 0x38
	private int cornerIndex; // 0x40
	private Vector3[] corners; // 0x48
	private NavMeshPath path; // 0x50
	private Vector3 lastTargetPosition; // 0x58
	private bool initiated; // 0x64
	private float nextPathTime; // 0x68

	// Properties
	public Vector3 normalizedDeltaPosition { get; set; }
	public Navigator.State state { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE34E08 Offset: 0xE34E08 VA: 0xE34E08
	// RVA: 0x1D30288 Offset: 0x1D30288 VA: 0x1D30288
	public Vector3 get_normalizedDeltaPosition() { }

	[CompilerGeneratedAttribute] // RVA: 0xE34E18 Offset: 0xE34E18 VA: 0xE34E18
	// RVA: 0x1D30294 Offset: 0x1D30294 VA: 0x1D30294
	private void set_normalizedDeltaPosition(Vector3 value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE34E28 Offset: 0xE34E28 VA: 0xE34E28
	// RVA: 0x1D302A0 Offset: 0x1D302A0 VA: 0x1D302A0
	public Navigator.State get_state() { }

	[CompilerGeneratedAttribute] // RVA: 0xE34E38 Offset: 0xE34E38 VA: 0xE34E38
	// RVA: 0x1D302A8 Offset: 0x1D302A8 VA: 0x1D302A8
	private void set_state(Navigator.State value) { }

	// RVA: 0x1D302B0 Offset: 0x1D302B0 VA: 0x1D302B0
	public void Initiate(Transform transform) { }

	// RVA: 0x1D30384 Offset: 0x1D30384 VA: 0x1D30384
	public void Update(Vector3 targetPosition) { }

	// RVA: 0x1D308C8 Offset: 0x1D308C8 VA: 0x1D308C8
	private void CalculatePath(Vector3 targetPosition) { }

	// RVA: 0x1D30938 Offset: 0x1D30938 VA: 0x1D30938
	private bool Find(Vector3 targetPosition) { }

	// RVA: 0x1D30790 Offset: 0x1D30790 VA: 0x1D30790
	private void Stop() { }

	// RVA: 0x1D30804 Offset: 0x1D30804 VA: 0x1D30804
	private float HorDistance(Vector3 p1, Vector3 p2) { }

	// RVA: 0x1D30A80 Offset: 0x1D30A80 VA: 0x1D30A80
	public void Visualize() { }

	// RVA: 0x1D30C30 Offset: 0x1D30C30 VA: 0x1D30C30
	public void .ctor() { }
}

// Namespace: 
