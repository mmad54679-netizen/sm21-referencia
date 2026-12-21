// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 425396-425423

public class ConstraintPositionOffset : Constraint // TypeDefIndex: 7918
{
	// Fields
	public Vector3 offset; // 0x1C
	private Vector3 defaultLocalPosition; // 0x28
	private Vector3 lastLocalPosition; // 0x34
	private bool initiated; // 0x40

	// Properties
	private bool positionChanged { get; }

	// Methods

	// RVA: 0x2342E60 Offset: 0x2342E60 VA: 0x2342E60 Slot: 4
	public override void UpdateConstraint() { }

	// RVA: 0x23430B8 Offset: 0x23430B8 VA: 0x23430B8
	public void .ctor() { }

	// RVA: 0x23430C0 Offset: 0x23430C0 VA: 0x23430C0
	public void .ctor(Transform transform) { }

	// RVA: 0x2342FFC Offset: 0x2342FFC VA: 0x2342FFC
	private bool get_positionChanged() { }
}

// Namespace: RootMotion.FinalIK
[Serializable]
