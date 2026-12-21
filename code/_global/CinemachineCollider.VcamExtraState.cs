// namespace: (global)
// kind: class
// source: dump.cs lines 355843-355877

private class CinemachineCollider.VcamExtraState // TypeDefIndex: 6148
{
	// Fields
	public Vector3 m_previousDisplacement; // 0x10
	public Vector3 m_previousDisplacementCorrection; // 0x1C
	public float colliderDisplacement; // 0x28
	public bool targetObscured; // 0x2C
	public float occlusionStartTime; // 0x30
	public List<Vector3> debugResolutionPath; // 0x38
	private float m_SmoothedDistance; // 0x40
	private float m_SmoothedTime; // 0x44

	// Methods

	// RVA: 0x228A22C Offset: 0x228A22C VA: 0x228A22C
	public void AddPointToDebugPath(Vector3 p) { }

	// RVA: 0x2288D64 Offset: 0x2288D64 VA: 0x2288D64
	public float ApplyDistanceSmoothing(float distance, float smoothingTime) { }

	// RVA: 0x2288D1C Offset: 0x2288D1C VA: 0x2288D1C
	public void UpdateDistanceSmoothing(float distance, float smoothingTime) { }

	// RVA: 0x2288E2C Offset: 0x2288E2C VA: 0x2288E2C
	public void ResetDistanceSmoothing(float smoothingTime) { }

	// RVA: 0x228BBC0 Offset: 0x228BBC0 VA: 0x228BBC0
	public void .ctor() { }
}

// Namespace: Cinemachine
[DocumentationSortingAttribute] // RVA: 0xE05944 Offset: 0xE05944 VA: 0xE05944
[AddComponentMenu] // RVA: 0xE05944 Offset: 0xE05944 VA: 0xE05944
[SaveDuringPlayAttribute] // RVA: 0xE05944 Offset: 0xE05944 VA: 0xE05944
[ExecuteAlways] // RVA: 0xE05944 Offset: 0xE05944 VA: 0xE05944
