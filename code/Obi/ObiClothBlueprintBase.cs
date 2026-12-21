// namespace: Obi
// kind: class
// source: dump.cs lines 403265-403299

public abstract class ObiClothBlueprintBase : ObiMeshBasedActorBlueprint // TypeDefIndex: 7423
{
	// Fields
	[SerializeField] // RVA: 0xE269B0 Offset: 0xE269B0 VA: 0xE269B0
	[HideInInspector] // RVA: 0xE269B0 Offset: 0xE269B0 VA: 0xE269B0
	public HalfEdgeMesh topology; // 0x118
	[HideInInspector] // RVA: 0xE269E8 Offset: 0xE269E8 VA: 0xE269E8
	public int[] deformableTriangles; // 0x120
	[HideInInspector] // RVA: 0xE269F8 Offset: 0xE269F8 VA: 0xE269F8
	public Vector3[] restNormals; // 0x128
	[HideInInspector] // RVA: 0xE26A08 Offset: 0xE26A08 VA: 0xE26A08
	public float[] areaContribution; // 0x130
	public const float DEFAULT_PARTICLE_MASS = 0.1;

	// Properties
	public HalfEdgeMesh Topology { get; }

	// Methods

	// RVA: 0x198F3F8 Offset: 0x198F3F8 VA: 0x198F3F8
	public HalfEdgeMesh get_Topology() { }

	// RVA: 0x198F400 Offset: 0x198F400 VA: 0x198F400 Slot: 14
	protected override void SwapWithFirstInactiveParticle(int index) { }

	[IteratorStateMachineAttribute] // RVA: 0xE2830C Offset: 0xE2830C VA: 0xE2830C
	// RVA: 0x198F53C Offset: 0x198F53C VA: 0x198F53C Slot: 18
	protected virtual IEnumerator GenerateDeformableTriangles() { }

	// RVA: 0x198BCC4 Offset: 0x198BCC4 VA: 0x198BCC4
	protected void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE2655C Offset: 0xE2655C VA: 0xE2655C
