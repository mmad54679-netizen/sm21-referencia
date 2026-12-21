// namespace: Obi
// kind: class
// source: dump.cs lines 403450-403498

public class ObiTearableClothBlueprint : ObiClothBlueprint // TypeDefIndex: 7428
{
	// Fields
	[TooltipAttribute] // RVA: 0xE26A18 Offset: 0xE26A18 VA: 0xE26A18
	[RangeAttribute] // RVA: 0xE26A18 Offset: 0xE26A18 VA: 0xE26A18
	public float tearCapacity; // 0x138
	[HideInInspector] // RVA: 0xE26A6C Offset: 0xE26A6C VA: 0xE26A6C
	[SerializeField] // RVA: 0xE26A6C Offset: 0xE26A6C VA: 0xE26A6C
	private int pooledParticles; // 0x13C
	[HideInInspector] // RVA: 0xE26AA4 Offset: 0xE26AA4 VA: 0xE26AA4
	public float[] tearResistance; // 0x140
	[HideInInspector] // RVA: 0xE26AB4 Offset: 0xE26AB4 VA: 0xE26AB4
	[SerializeField] // RVA: 0xE26AB4 Offset: 0xE26AB4 VA: 0xE26AB4
	public Vector2Int[] distanceConstraintMap; // 0x148

	// Properties
	public int PooledParticles { get; }
	public override bool usesTethers { get; }

	// Methods

	// RVA: 0x231C52C Offset: 0x231C52C VA: 0x231C52C
	public int get_PooledParticles() { }

	// RVA: 0x231C534 Offset: 0x231C534 VA: 0x231C534 Slot: 13
	public override bool get_usesTethers() { }

	[IteratorStateMachineAttribute] // RVA: 0xE28438 Offset: 0xE28438 VA: 0xE28438
	// RVA: 0x231C53C Offset: 0x231C53C VA: 0x231C53C Slot: 17
	protected override IEnumerator Initialize() { }

	[IteratorStateMachineAttribute] // RVA: 0xE2849C Offset: 0xE2849C VA: 0xE2849C
	// RVA: 0x231C5D8 Offset: 0x231C5D8 VA: 0x231C5D8 Slot: 19
	protected override IEnumerator CreateDistanceConstraints() { }

	[IteratorStateMachineAttribute] // RVA: 0xE28500 Offset: 0xE28500 VA: 0xE28500
	// RVA: 0x231C674 Offset: 0x231C674 VA: 0x231C674
	private IEnumerator CreateInitialDistanceConstraints(List<int> edges) { }

	[IteratorStateMachineAttribute] // RVA: 0xE28564 Offset: 0xE28564 VA: 0xE28564
	// RVA: 0x231C71C Offset: 0x231C71C VA: 0x231C71C
	private IEnumerator CreatePooledDistanceConstraints(List<int> edges) { }

	// RVA: 0x231C7C4 Offset: 0x231C7C4 VA: 0x231C7C4
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE2658C Offset: 0xE2658C VA: 0xE2658C
