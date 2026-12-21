// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 425443-425472

public class ConstraintRotationOffset : Constraint // TypeDefIndex: 7920
{
	// Fields
	public Quaternion offset; // 0x1C
	private Quaternion defaultRotation; // 0x2C
	private Quaternion defaultLocalRotation; // 0x3C
	private Quaternion lastLocalRotation; // 0x4C
	private Quaternion defaultTargetLocalRotation; // 0x5C
	private bool initiated; // 0x6C

	// Properties
	private bool rotationChanged { get; }

	// Methods

	// RVA: 0x2343248 Offset: 0x2343248 VA: 0x2343248 Slot: 4
	public override void UpdateConstraint() { }

	// RVA: 0x23434B8 Offset: 0x23434B8 VA: 0x23434B8
	public void .ctor() { }

	// RVA: 0x23434C0 Offset: 0x23434C0 VA: 0x23434C0
	public void .ctor(Transform transform) { }

	// RVA: 0x23433E8 Offset: 0x23433E8 VA: 0x23433E8
	private bool get_rotationChanged() { }
}

// Namespace: RootMotion.FinalIK
[Serializable]
