// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 425354-425376

public abstract class Constraint // TypeDefIndex: 7916
{
	// Fields
	public Transform transform; // 0x10
	public float weight; // 0x18

	// Properties
	public bool isValid { get; }

	// Methods

	// RVA: 0x2342CA8 Offset: 0x2342CA8 VA: 0x2342CA8
	public bool get_isValid() { }

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void UpdateConstraint();

	// RVA: 0x2342D18 Offset: 0x2342D18 VA: 0x2342D18
	protected void .ctor() { }
}

// Namespace: RootMotion.FinalIK
[Serializable]
