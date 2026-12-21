// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 428093-428156

public class IKSolverAim : IKSolverHeuristic // TypeDefIndex: 7973
{
	// Fields
	public Transform transform; // 0x88
	public Vector3 axis; // 0x90
	public Vector3 poleAxis; // 0x9C
	public Vector3 polePosition; // 0xA8
	[RangeAttribute] // RVA: 0xE2EC00 Offset: 0xE2EC00 VA: 0xE2EC00
	public float poleWeight; // 0xB4
	public Transform poleTarget; // 0xB8
	[RangeAttribute] // RVA: 0xE2EC18 Offset: 0xE2EC18 VA: 0xE2EC18
	public float clampWeight; // 0xC0
	[RangeAttribute] // RVA: 0xE2EC30 Offset: 0xE2EC30 VA: 0xE2EC30
	public int clampSmoothing; // 0xC4
	public IKSolver.IterationDelegate OnPreIteration; // 0xC8
	private float step; // 0xD0
	private Vector3 clampedIKPosition; // 0xD4
	private RotationLimit transformLimit; // 0xE0
	private Transform lastTransform; // 0xE8

	// Properties
	public Vector3 transformAxis { get; }
	public Vector3 transformPoleAxis { get; }
	protected override int minBones { get; }
	protected override Vector3 localDirection { get; }

	// Methods

	// RVA: 0x26D835C Offset: 0x26D835C VA: 0x26D835C
	public float GetAngle() { }

	// RVA: 0x26D845C Offset: 0x26D845C VA: 0x26D845C
	public Vector3 get_transformAxis() { }

	// RVA: 0x26D8528 Offset: 0x26D8528 VA: 0x26D8528
	public Vector3 get_transformPoleAxis() { }

	// RVA: 0x26D85F4 Offset: 0x26D85F4 VA: 0x26D85F4 Slot: 10
	protected override void OnInitiate() { }

	// RVA: 0x26D8874 Offset: 0x26D8874 VA: 0x26D8874 Slot: 11
	protected override void OnUpdate() { }

	// RVA: 0x26D9298 Offset: 0x26D9298 VA: 0x26D9298 Slot: 12
	protected override int get_minBones() { }

	// RVA: 0x26D91E4 Offset: 0x26D91E4 VA: 0x26D91E4
	private void Solve() { }

	// RVA: 0x26D8E0C Offset: 0x26D8E0C VA: 0x26D8E0C
	private Vector3 GetClampedIKPosition() { }

	// RVA: 0x26D92A0 Offset: 0x26D92A0 VA: 0x26D92A0
	private void RotateToTarget(Vector3 targetPosition, IKSolver.Bone bone, float weight) { }

	// RVA: 0x26D983C Offset: 0x26D983C VA: 0x26D983C Slot: 15
	protected override Vector3 get_localDirection() { }

	// RVA: 0x26D98B0 Offset: 0x26D98B0 VA: 0x26D98B0
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
[Serializable]
