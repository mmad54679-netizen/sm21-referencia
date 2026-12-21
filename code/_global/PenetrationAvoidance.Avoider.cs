// namespace: (global)
// kind: class
// source: dump.cs lines 432771-432809

public class PenetrationAvoidance.Avoider // TypeDefIndex: 8069
{
	// Fields
	[TooltipAttribute] // RVA: 0xE3342C Offset: 0xE3342C VA: 0xE3342C
	public Transform[] raycastFrom; // 0x10
	[TooltipAttribute] // RVA: 0xE33464 Offset: 0xE33464 VA: 0xE33464
	public Transform raycastTo; // 0x18
	[TooltipAttribute] // RVA: 0xE3349C Offset: 0xE3349C VA: 0xE3349C
	[RangeAttribute] // RVA: 0xE3349C Offset: 0xE3349C VA: 0xE3349C
	public float raycastRadius; // 0x20
	[TooltipAttribute] // RVA: 0xE334F0 Offset: 0xE334F0 VA: 0xE334F0
	public PenetrationAvoidance.Avoider.EffectorLink[] effectors; // 0x28
	[TooltipAttribute] // RVA: 0xE33528 Offset: 0xE33528 VA: 0xE33528
	public float smoothTimeIn; // 0x30
	[TooltipAttribute] // RVA: 0xE33560 Offset: 0xE33560 VA: 0xE33560
	public float smoothTimeOut; // 0x34
	[TooltipAttribute] // RVA: 0xE33598 Offset: 0xE33598 VA: 0xE33598
	public LayerMask layers; // 0x38
	private Vector3 offset; // 0x3C
	private Vector3 offsetTarget; // 0x48
	private Vector3 offsetV; // 0x54

	// Methods

	// RVA: 0x1F33B60 Offset: 0x1F33B60 VA: 0x1F33B60
	public void Solve(IKSolverFullBodyBiped solver, float weight) { }

	// RVA: 0x1F33D6C Offset: 0x1F33D6C VA: 0x1F33D6C
	private Vector3 GetOffsetTarget(IKSolverFullBodyBiped solver) { }

	// RVA: 0x1F33F04 Offset: 0x1F33F04 VA: 0x1F33F04
	private Vector3 Raycast(Vector3 from, Vector3 to) { }

	// RVA: 0x1F34178 Offset: 0x1F34178 VA: 0x1F34178
	public void .ctor() { }
}

// Namespace: 
[Serializable]
