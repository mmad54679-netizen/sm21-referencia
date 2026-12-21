// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 428798-428857

public class IKSolverLimb : IKSolverTrigonometric // TypeDefIndex: 7984
{
	// Fields
	public AvatarIKGoal goal; // 0xA8
	public IKSolverLimb.BendModifier bendModifier; // 0xAC
	[RangeAttribute] // RVA: 0xE2ED00 Offset: 0xE2ED00 VA: 0xE2ED00
	public float maintainRotationWeight; // 0xB0
	[RangeAttribute] // RVA: 0xE2ED18 Offset: 0xE2ED18 VA: 0xE2ED18
	public float bendModifierWeight; // 0xB4
	public Transform bendGoal; // 0xB8
	private bool maintainBendFor1Frame; // 0xC0
	private bool maintainRotationFor1Frame; // 0xC1
	private Quaternion defaultRootRotation; // 0xC4
	private Quaternion parentDefaultRotation; // 0xD4
	private Quaternion bone3RotationBeforeSolve; // 0xE4
	private Quaternion maintainRotation; // 0xF4
	private Quaternion bone3DefaultRotation; // 0x104
	private Vector3 _bendNormal; // 0x114
	private Vector3 animationNormal; // 0x120
	private IKSolverLimb.AxisDirection[] axisDirectionsLeft; // 0x130
	private IKSolverLimb.AxisDirection[] axisDirectionsRight; // 0x138

	// Properties
	private IKSolverLimb.AxisDirection[] axisDirections { get; }

	// Methods

	// RVA: 0x2703374 Offset: 0x2703374 VA: 0x2703374
	public void MaintainRotation() { }

	// RVA: 0x27033C4 Offset: 0x27033C4 VA: 0x27033C4
	public void MaintainBend() { }

	// RVA: 0x27034D8 Offset: 0x27034D8 VA: 0x27034D8 Slot: 12
	protected override void OnInitiateVirtual() { }

	// RVA: 0x2703B48 Offset: 0x2703B48 VA: 0x2703B48 Slot: 13
	protected override void OnUpdateVirtual() { }

	// RVA: 0x2704724 Offset: 0x2704724 VA: 0x2704724 Slot: 14
	protected override void OnPostSolveVirtual() { }

	// RVA: 0x270486C Offset: 0x270486C VA: 0x270486C
	public void .ctor() { }

	// RVA: 0x27049F0 Offset: 0x27049F0 VA: 0x27049F0
	public void .ctor(AvatarIKGoal goal) { }

	// RVA: 0x2704A78 Offset: 0x2704A78 VA: 0x2704A78
	private IKSolverLimb.AxisDirection[] get_axisDirections() { }

	// RVA: 0x2703854 Offset: 0x2703854 VA: 0x2703854
	private void StoreAxisDirections(ref IKSolverLimb.AxisDirection[] axisDirections) { }

	// RVA: 0x2703C74 Offset: 0x2703C74 VA: 0x2703C74
	private Vector3 GetModifiedBendNormal() { }
}

// Namespace: 
[Serializable]
