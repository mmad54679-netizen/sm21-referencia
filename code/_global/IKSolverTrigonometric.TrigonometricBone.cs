// namespace: (global)
// kind: class
// source: dump.cs lines 429117-429139

public class IKSolverTrigonometric.TrigonometricBone : IKSolver.Bone // TypeDefIndex: 7990
{
	// Fields
	private Quaternion targetToLocalSpace; // 0x74
	private Vector3 defaultLocalBendNormal; // 0x84

	// Methods

	// RVA: 0x2708658 Offset: 0x2708658 VA: 0x2708658
	public void Initiate(Vector3 childPosition, Vector3 bendNormal) { }

	// RVA: 0x2709200 Offset: 0x2709200 VA: 0x2709200
	public Quaternion GetRotation(Vector3 direction, Vector3 bendNormal) { }

	// RVA: 0x270340C Offset: 0x270340C VA: 0x270340C
	public Vector3 GetBendNormalFromCurrentRotation() { }

	// RVA: 0x27092C8 Offset: 0x27092C8 VA: 0x27092C8
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
[Serializable]
