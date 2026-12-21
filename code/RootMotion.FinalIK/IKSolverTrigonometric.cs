// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 429029-429116

public class IKSolverTrigonometric : IKSolver // TypeDefIndex: 7989
{
	// Fields
	public Transform target; // 0x58
	[RangeAttribute] // RVA: 0xE2EDD8 Offset: 0xE2EDD8 VA: 0xE2EDD8
	public float IKRotationWeight; // 0x60
	public Quaternion IKRotation; // 0x64
	public Vector3 bendNormal; // 0x74
	public IKSolverTrigonometric.TrigonometricBone bone1; // 0x80
	public IKSolverTrigonometric.TrigonometricBone bone2; // 0x88
	public IKSolverTrigonometric.TrigonometricBone bone3; // 0x90
	protected Vector3 weightIKPosition; // 0x98
	protected bool directHierarchy; // 0xA4

	// Methods

	// RVA: 0x2707088 Offset: 0x2707088 VA: 0x2707088
	public void SetBendGoalPosition(Vector3 goalPosition, float weight) { }

	// RVA: 0x2707278 Offset: 0x2707278 VA: 0x2707278
	public void SetBendPlaneToCurrent() { }

	// RVA: 0x270742C Offset: 0x270742C VA: 0x270742C
	public void SetIKRotation(Quaternion rotation) { }

	// RVA: 0x2707438 Offset: 0x2707438 VA: 0x2707438
	public void SetIKRotationWeight(float weight) { }

	// RVA: 0x27074BC Offset: 0x27074BC VA: 0x27074BC
	public Quaternion GetIKRotation() { }

	// RVA: 0x27074C8 Offset: 0x27074C8 VA: 0x27074C8
	public float GetIKRotationWeight() { }

	// RVA: 0x27074D0 Offset: 0x27074D0 VA: 0x27074D0 Slot: 6
	public override IKSolver.Point[] GetPoints() { }

	// RVA: 0x27075D4 Offset: 0x27075D4 VA: 0x27075D4 Slot: 7
	public override IKSolver.Point GetPoint(Transform transform) { }

	// RVA: 0x27076F4 Offset: 0x27076F4 VA: 0x27076F4 Slot: 9
	public override void StoreDefaultLocalState() { }

	// RVA: 0x2707740 Offset: 0x2707740 VA: 0x2707740 Slot: 8
	public override void FixTransforms() { }

	// RVA: 0x27077A0 Offset: 0x27077A0 VA: 0x27077A0 Slot: 4
	public override bool IsValid(ref string message) { }

	// RVA: 0x2707B7C Offset: 0x2707B7C VA: 0x2707B7C
	public bool SetChain(Transform bone1, Transform bone2, Transform bone3, Transform root) { }

	// RVA: 0x2707BD4 Offset: 0x2707BD4 VA: 0x2707BD4
	public static void Solve(Transform bone1, Transform bone2, Transform bone3, Vector3 targetPosition, Vector3 bendNormal, float weight) { }

	// RVA: 0x270817C Offset: 0x270817C VA: 0x270817C
	private static Vector3 GetDirectionToBendPoint(Vector3 direction, float directionMag, Vector3 bendDirection, float sqrMag1, float sqrMag2) { }

	// RVA: 0x2708394 Offset: 0x2708394 VA: 0x2708394 Slot: 10
	protected override void OnInitiate() { }

	// RVA: 0x2708550 Offset: 0x2708550 VA: 0x2708550
	private bool IsDirectHierarchy() { }

	// RVA: 0x27084CC Offset: 0x27084CC VA: 0x27084CC
	private void InitiateBones() { }

	// RVA: 0x27087F8 Offset: 0x27087F8 VA: 0x27087F8 Slot: 11
	protected override void OnUpdate() { }

	// RVA: 0x27092BC Offset: 0x27092BC VA: 0x27092BC Slot: 12
	protected virtual void OnInitiateVirtual() { }

	// RVA: 0x27092C0 Offset: 0x27092C0 VA: 0x27092C0 Slot: 13
	protected virtual void OnUpdateVirtual() { }

	// RVA: 0x27092C4 Offset: 0x27092C4 VA: 0x27092C4 Slot: 14
	protected virtual void OnPostSolveVirtual() { }

	// RVA: 0x2708F04 Offset: 0x2708F04 VA: 0x2708F04
	protected Vector3 GetBendDirection(Vector3 IKPosition, Vector3 bendNormal) { }

	// RVA: 0x27048E0 Offset: 0x27048E0 VA: 0x27048E0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
