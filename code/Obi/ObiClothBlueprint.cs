// namespace: Obi
// kind: class
// source: dump.cs lines 402966-403013

public class ObiClothBlueprint : ObiClothBlueprintBase // TypeDefIndex: 7415
{
	// Properties
	public override bool usesTethers { get; }

	// Methods

	// RVA: 0x198A138 Offset: 0x198A138 VA: 0x198A138 Slot: 13
	public override bool get_usesTethers() { }

	[IteratorStateMachineAttribute] // RVA: 0xE28118 Offset: 0xE28118 VA: 0xE28118
	// RVA: 0x198A140 Offset: 0x198A140 VA: 0x198A140 Slot: 17
	protected override IEnumerator Initialize() { }

	[IteratorStateMachineAttribute] // RVA: 0xE2817C Offset: 0xE2817C VA: 0xE2817C
	// RVA: 0x198A1DC Offset: 0x198A1DC VA: 0x198A1DC Slot: 19
	protected virtual IEnumerator CreateDistanceConstraints() { }

	[IteratorStateMachineAttribute] // RVA: 0xE281E0 Offset: 0xE281E0 VA: 0xE281E0
	// RVA: 0x198A278 Offset: 0x198A278 VA: 0x198A278 Slot: 20
	protected virtual IEnumerator CreateAerodynamicConstraints() { }

	[IteratorStateMachineAttribute] // RVA: 0xE28244 Offset: 0xE28244 VA: 0xE28244
	// RVA: 0x198A314 Offset: 0x198A314 VA: 0x198A314 Slot: 21
	protected virtual IEnumerator CreateBendingConstraints() { }

	[IteratorStateMachineAttribute] // RVA: 0xE282A8 Offset: 0xE282A8 VA: 0xE282A8
	// RVA: 0x198A3B0 Offset: 0x198A3B0 VA: 0x198A3B0 Slot: 22
	protected virtual IEnumerator CreateVolumeConstraints() { }

	// RVA: 0x198A44C Offset: 0x198A44C VA: 0x198A44C Slot: 16
	public override void ClearTethers() { }

	// RVA: 0x198A4A4 Offset: 0x198A4A4 VA: 0x198A4A4
	private List<HashSet<int>> GenerateIslands(IEnumerable<int> particles, Func<int, bool> condition) { }

	// RVA: 0x198AF60 Offset: 0x198AF60 VA: 0x198AF60 Slot: 15
	public override void GenerateTethers(bool[] selected) { }

	// RVA: 0x198B4C4 Offset: 0x198B4C4 VA: 0x198B4C4
	private void GenerateTethersForIsland(HashSet<int> particles, List<int> particleIndices, bool[] selected, int maxTethers) { }

	// RVA: 0x198BCC0 Offset: 0x198BCC0 VA: 0x198BCC0
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE264EC Offset: 0xE264EC VA: 0xE264EC
