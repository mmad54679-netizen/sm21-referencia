// namespace: Obi
// kind: class
// source: dump.cs lines 412691-412721

public abstract class ObiExternalForce : MonoBehaviour // TypeDefIndex: 7639
{
	// Fields
	public float intensity; // 0x18
	public float turbulence; // 0x1C
	public float turbulenceFrequency; // 0x20
	public float turbulenceSeed; // 0x24
	public ObiSolver[] affectedSolvers; // 0x28

	// Methods

	// RVA: 0x199AE84 Offset: 0x199AE84 VA: 0x199AE84
	public void OnEnable() { }

	// RVA: 0x199AFA4 Offset: 0x199AFA4 VA: 0x199AFA4
	public void OnDisable() { }

	// RVA: 0x199B0C4 Offset: 0x199B0C4 VA: 0x199B0C4
	private void Solver_OnStepBegin(ObiSolver solver, float stepTime) { }

	// RVA: 0x199B208 Offset: 0x199B208 VA: 0x199B208
	protected float GetTurbulence(float turbulenceIntensity) { }

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void ApplyForcesToActor(ObiActor actor);

	// RVA: 0x199B2A0 Offset: 0x199B2A0 VA: 0x199B2A0
	protected void .ctor() { }
}

// Namespace: Obi
