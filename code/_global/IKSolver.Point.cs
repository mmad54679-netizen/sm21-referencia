// namespace: (global)
// kind: class
// source: dump.cs lines 427954-427990

public class IKSolver.Point // TypeDefIndex: 7968
{
	// Fields
	public Transform transform; // 0x10
	[RangeAttribute] // RVA: 0xE30F70 Offset: 0xE30F70 VA: 0xE30F70
	public float weight; // 0x18
	public Vector3 solverPosition; // 0x1C
	public Quaternion solverRotation; // 0x28
	public Vector3 defaultLocalPosition; // 0x38
	public Quaternion defaultLocalRotation; // 0x44

	// Methods

	// RVA: 0x26D802C Offset: 0x26D802C VA: 0x26D802C
	public void StoreDefaultLocalState() { }

	// RVA: 0x26D807C Offset: 0x26D807C VA: 0x26D807C
	public void FixTransform() { }

	// RVA: 0x26D8204 Offset: 0x26D8204 VA: 0x26D8204
	public void UpdateSolverPosition() { }

	// RVA: 0x26D823C Offset: 0x26D823C VA: 0x26D823C
	public void UpdateSolverLocalPosition() { }

	// RVA: 0x26D8274 Offset: 0x26D8274 VA: 0x26D8274
	public void UpdateSolverState() { }

	// RVA: 0x26D82C4 Offset: 0x26D82C4 VA: 0x26D82C4
	public void UpdateSolverLocalState() { }

	// RVA: 0x26D7B00 Offset: 0x26D7B00 VA: 0x26D7B00
	public void .ctor() { }
}

// Namespace: 
[Serializable]
