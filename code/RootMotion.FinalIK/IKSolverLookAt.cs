// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 428886-429003

public class IKSolverLookAt : IKSolver // TypeDefIndex: 7987
{
	// Fields
	public Transform target; // 0x58
	public IKSolverLookAt.LookAtBone[] spine; // 0x60
	public IKSolverLookAt.LookAtBone head; // 0x68
	public IKSolverLookAt.LookAtBone[] eyes; // 0x70
	[RangeAttribute] // RVA: 0xE2ED30 Offset: 0xE2ED30 VA: 0xE2ED30
	public float bodyWeight; // 0x78
	[RangeAttribute] // RVA: 0xE2ED48 Offset: 0xE2ED48 VA: 0xE2ED48
	public float headWeight; // 0x7C
	[RangeAttribute] // RVA: 0xE2ED60 Offset: 0xE2ED60 VA: 0xE2ED60
	public float eyesWeight; // 0x80
	[RangeAttribute] // RVA: 0xE2ED78 Offset: 0xE2ED78 VA: 0xE2ED78
	public float clampWeight; // 0x84
	[RangeAttribute] // RVA: 0xE2ED90 Offset: 0xE2ED90 VA: 0xE2ED90
	public float clampWeightHead; // 0x88
	[RangeAttribute] // RVA: 0xE2EDA8 Offset: 0xE2EDA8 VA: 0xE2EDA8
	public float clampWeightEyes; // 0x8C
	[RangeAttribute] // RVA: 0xE2EDC0 Offset: 0xE2EDC0 VA: 0xE2EDC0
	public int clampSmoothing; // 0x90
	public AnimationCurve spineWeightCurve; // 0x98
	public Vector3 spineTargetOffset; // 0xA0
	private Vector3[] spineForwards; // 0xB0
	private Vector3[] headForwards; // 0xB8
	private Vector3[] eyeForward; // 0xC0

	// Properties
	private bool spineIsValid { get; }
	private bool spineIsEmpty { get; }
	private bool headIsValid { get; }
	private bool headIsEmpty { get; }
	private bool eyesIsValid { get; }
	private bool eyesIsEmpty { get; }

	// Methods

	// RVA: 0x2704AF4 Offset: 0x2704AF4 VA: 0x2704AF4
	public void SetLookAtWeight(float weight) { }

	// RVA: 0x2704B78 Offset: 0x2704B78 VA: 0x2704B78
	public void SetLookAtWeight(float weight, float bodyWeight) { }

	// RVA: 0x2704C24 Offset: 0x2704C24 VA: 0x2704C24
	public void SetLookAtWeight(float weight, float bodyWeight, float headWeight) { }

	// RVA: 0x2704CEC Offset: 0x2704CEC VA: 0x2704CEC
	public void SetLookAtWeight(float weight, float bodyWeight, float headWeight, float eyesWeight) { }

	// RVA: 0x2704DD8 Offset: 0x2704DD8 VA: 0x2704DD8
	public void SetLookAtWeight(float weight, float bodyWeight, float headWeight, float eyesWeight, float clampWeight) { }

	// RVA: 0x2704EE4 Offset: 0x2704EE4 VA: 0x2704EE4
	public void SetLookAtWeight(float weight, float bodyWeight = 0, float headWeight = 1, float eyesWeight = 0.5, float clampWeight = 0.5, float clampWeightHead = 0.5, float clampWeightEyes = 0.3) { }

	// RVA: 0x270502C Offset: 0x270502C VA: 0x270502C Slot: 9
	public override void StoreDefaultLocalState() { }

	// RVA: 0x270515C Offset: 0x270515C VA: 0x270515C Slot: 8
	public override void FixTransforms() { }

	// RVA: 0x27052A0 Offset: 0x27052A0 VA: 0x27052A0 Slot: 4
	public override bool IsValid(ref string message) { }

	// RVA: 0x27056D0 Offset: 0x27056D0 VA: 0x27056D0 Slot: 6
	public override IKSolver.Point[] GetPoints() { }

	// RVA: 0x2705908 Offset: 0x2705908 VA: 0x2705908 Slot: 7
	public override IKSolver.Point GetPoint(Transform transform) { }

	// RVA: 0x2705AA8 Offset: 0x2705AA8 VA: 0x2705AA8
	public bool SetChain(Transform[] spine, Transform head, Transform[] eyes, Transform root) { }

	// RVA: 0x2705CFC Offset: 0x2705CFC VA: 0x2705CFC Slot: 10
	protected override void OnInitiate() { }

	// RVA: 0x2706148 Offset: 0x2706148 VA: 0x2706148 Slot: 11
	protected override void OnUpdate() { }

	// RVA: 0x2705434 Offset: 0x2705434 VA: 0x2705434
	private bool get_spineIsValid() { }

	// RVA: 0x270560C Offset: 0x270560C VA: 0x270560C
	private bool get_spineIsEmpty() { }

	// RVA: 0x270624C Offset: 0x270624C VA: 0x270624C
	private void SolveSpine() { }

	// RVA: 0x2705518 Offset: 0x2705518 VA: 0x2705518
	private bool get_headIsValid() { }

	// RVA: 0x2705630 Offset: 0x2705630 VA: 0x2705630
	private bool get_headIsEmpty() { }

	// RVA: 0x2706478 Offset: 0x2706478 VA: 0x2706478
	private void SolveHead() { }

	// RVA: 0x2705528 Offset: 0x2705528 VA: 0x2705528
	private bool get_eyesIsValid() { }

	// RVA: 0x27056AC Offset: 0x27056AC VA: 0x27056AC
	private bool get_eyesIsEmpty() { }

	// RVA: 0x27066D4 Offset: 0x27066D4 VA: 0x27066D4
	private void SolveEyes() { }

	// RVA: 0x2706A00 Offset: 0x2706A00 VA: 0x2706A00
	private Vector3[] GetForwards(ref Vector3[] forwards, Vector3 baseForward, Vector3 targetForward, int bones, float clamp) { }

	// RVA: 0x2705B58 Offset: 0x2705B58 VA: 0x2705B58
	private void SetBones(Transform[] array, ref IKSolverLookAt.LookAtBone[] bones) { }

	// RVA: 0x2706EA0 Offset: 0x2706EA0 VA: 0x2706EA0
	public void .ctor() { }
}

// Namespace: 
[Serializable]
