// namespace: (global)
// kind: class
// source: dump.cs lines 444013-444046

public class AnimRecorder : MonoBehaviour // TypeDefIndex: 8449
{
	// Fields
	private Animator playerAnimator; // 0x18
	public PlayerAnimationData.ClipData clipData; // 0x20
	public PlayerAnimationData.CurveShape curveShape; // 0x28
	private PlayerAnimationData playerAnimData; // 0x30
	public bool inProgress; // 0x38
	private float numPoints; // 0x3C
	private float pointsAdded; // 0x40
	private Vector3 rootMotion; // 0x44
	private Vector3 eulerRootRotation; // 0x50
	private float footWeight; // 0x5C
	private float highestNrmTime; // 0x60

	// Methods

	// RVA: 0x1315A3C Offset: 0x1315A3C VA: 0x1315A3C
	private void Start() { }

	// RVA: 0x1315AD0 Offset: 0x1315AD0 VA: 0x1315AD0
	private void Update() { }

	// RVA: 0x1315B1C Offset: 0x1315B1C VA: 0x1315B1C Slot: 4
	public virtual void OnAnimatorMove() { }

	// RVA: 0x1315F30 Offset: 0x1315F30 VA: 0x1315F30
	private float AddNewKeyframe(AnimationCurve curve, float time, float value) { }

	// RVA: 0x1315F58 Offset: 0x1315F58 VA: 0x1315F58
	public void .ctor() { }
}

// Namespace: 
