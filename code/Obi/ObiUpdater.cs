// namespace: Obi
// kind: class
// source: dump.cs lines 412377-412408

public abstract class ObiUpdater : MonoBehaviour // TypeDefIndex: 7624
{
	// Fields
	private static ProfilerMarker m_BeginStepPerfMarker; // 0x0
	private static ProfilerMarker m_SubstepPerfMarker; // 0x8
	private static ProfilerMarker m_EndStepPerfMarker; // 0x10
	private static ProfilerMarker m_InterpolatePerfMarker; // 0x18
	public List<ObiSolver> solvers; // 0x18

	// Methods

	// RVA: 0x2324954 Offset: 0x2324954 VA: 0x2324954
	protected void BeginStep(float stepDeltaTime) { }

	// RVA: 0x2324CF8 Offset: 0x2324CF8 VA: 0x2324CF8
	protected void Substep(float substepDeltaTime) { }

	// RVA: 0x2325128 Offset: 0x2325128 VA: 0x2325128
	protected void EndStep() { }

	// RVA: 0x23252F0 Offset: 0x23252F0 VA: 0x23252F0
	protected void Interpolate(float stepDeltaTime, float accumulatedTime) { }

	// RVA: 0x23254D0 Offset: 0x23254D0 VA: 0x23254D0
	protected void .ctor() { }

	// RVA: 0x2325540 Offset: 0x2325540 VA: 0x2325540
	private static void .cctor() { }
}

// Namespace: Obi
[AttributeUsageAttribute] // RVA: 0xE261F8 Offset: 0xE261F8 VA: 0xE261F8
