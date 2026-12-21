// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 428741-428797

public class IKSolverLeg : IKSolver // TypeDefIndex: 7983
{
	// Fields
	[RangeAttribute] // RVA: 0xE2ECE8 Offset: 0xE2ECE8 VA: 0xE2ECE8
	public float IKRotationWeight; // 0x58
	public Quaternion IKRotation; // 0x5C
	public IKSolver.Point pelvis; // 0x70
	public IKSolver.Point thigh; // 0x78
	public IKSolver.Point calf; // 0x80
	public IKSolver.Point foot; // 0x88
	public IKSolver.Point toe; // 0x90
	public IKSolverVR.Leg leg; // 0x98
	public Vector3 heelOffset; // 0xA0
	private Vector3[] positions; // 0xB0
	private Quaternion[] rotations; // 0xB8

	// Methods

	// RVA: 0x26E47F8 Offset: 0x26E47F8 VA: 0x26E47F8 Slot: 4
	public override bool IsValid(ref string message) { }

	// RVA: 0x26E4B6C Offset: 0x26E4B6C VA: 0x26E4B6C
	public bool SetChain(Transform pelvis, Transform thigh, Transform calf, Transform foot, Transform toe, Transform root) { }

	// RVA: 0x26E4BD8 Offset: 0x26E4BD8 VA: 0x26E4BD8 Slot: 6
	public override IKSolver.Point[] GetPoints() { }

	// RVA: 0x26E4D34 Offset: 0x26E4D34 VA: 0x26E4D34 Slot: 7
	public override IKSolver.Point GetPoint(Transform transform) { }

	// RVA: 0x26E4ECC Offset: 0x26E4ECC VA: 0x26E4ECC Slot: 9
	public override void StoreDefaultLocalState() { }

	// RVA: 0x26E4F18 Offset: 0x26E4F18 VA: 0x26E4F18 Slot: 8
	public override void FixTransforms() { }

	// RVA: 0x26E4F78 Offset: 0x26E4F78 VA: 0x26E4F78 Slot: 10
	protected override void OnInitiate() { }

	// RVA: 0x26E52E8 Offset: 0x26E52E8 VA: 0x26E52E8 Slot: 11
	protected override void OnUpdate() { }

	// RVA: 0x26E5314 Offset: 0x26E5314 VA: 0x26E5314
	private void Solve() { }

	// RVA: 0x26E4FDC Offset: 0x26E4FDC VA: 0x26E4FDC
	private void Read() { }

	// RVA: 0x26E541C Offset: 0x26E541C VA: 0x26E541C
	private void Write() { }

	// RVA: 0x26E55A8 Offset: 0x26E55A8 VA: 0x26E55A8
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
[Serializable]
