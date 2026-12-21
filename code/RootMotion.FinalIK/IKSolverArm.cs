// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 428157-428213

public class IKSolverArm : IKSolver // TypeDefIndex: 7974
{
	// Fields
	[RangeAttribute] // RVA: 0xE2EC48 Offset: 0xE2EC48 VA: 0xE2EC48
	public float IKRotationWeight; // 0x58
	public Quaternion IKRotation; // 0x5C
	public IKSolver.Point chest; // 0x70
	public IKSolver.Point shoulder; // 0x78
	public IKSolver.Point upperArm; // 0x80
	public IKSolver.Point forearm; // 0x88
	public IKSolver.Point hand; // 0x90
	public bool isLeft; // 0x98
	public IKSolverVR.Arm arm; // 0xA0
	private Vector3[] positions; // 0xA8
	private Quaternion[] rotations; // 0xB0

	// Methods

	// RVA: 0x26D99C0 Offset: 0x26D99C0 VA: 0x26D99C0 Slot: 4
	public override bool IsValid(ref string message) { }

	// RVA: 0x26D9D34 Offset: 0x26D9D34 VA: 0x26D9D34
	public bool SetChain(Transform chest, Transform shoulder, Transform upperArm, Transform forearm, Transform hand, Transform root) { }

	// RVA: 0x26D9DA0 Offset: 0x26D9DA0 VA: 0x26D9DA0 Slot: 6
	public override IKSolver.Point[] GetPoints() { }

	// RVA: 0x26D9EFC Offset: 0x26D9EFC VA: 0x26D9EFC Slot: 7
	public override IKSolver.Point GetPoint(Transform transform) { }

	// RVA: 0x26DA094 Offset: 0x26DA094 VA: 0x26DA094 Slot: 9
	public override void StoreDefaultLocalState() { }

	// RVA: 0x26DA0E0 Offset: 0x26DA0E0 VA: 0x26DA0E0 Slot: 8
	public override void FixTransforms() { }

	// RVA: 0x26DA140 Offset: 0x26DA140 VA: 0x26DA140 Slot: 10
	protected override void OnInitiate() { }

	// RVA: 0x26DA4B0 Offset: 0x26DA4B0 VA: 0x26DA4B0 Slot: 11
	protected override void OnUpdate() { }

	// RVA: 0x26DA4DC Offset: 0x26DA4DC VA: 0x26DA4DC
	private void Solve() { }

	// RVA: 0x26DA1A4 Offset: 0x26DA1A4 VA: 0x26DA1A4
	private void Read() { }

	// RVA: 0x26DA548 Offset: 0x26DA548 VA: 0x26DA548
	private void Write() { }

	// RVA: 0x26DA6D4 Offset: 0x26DA6D4 VA: 0x26DA6D4
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
[Serializable]
