// namespace: RootMotion
// kind: class
// source: dump.cs lines 422699-422762

public class SolverManager : MonoBehaviour // TypeDefIndex: 7829
{
	// Fields
	[TooltipAttribute] // RVA: 0xE2C060 Offset: 0xE2C060 VA: 0xE2C060
	public bool fixTransforms; // 0x18
	private Animator animator; // 0x20
	private Animation legacy; // 0x28
	private bool updateFrame; // 0x30
	private bool componentInitiated; // 0x31
	private bool skipSolverUpdate; // 0x32

	// Properties
	private bool animatePhysics { get; }
	private bool isAnimated { get; }

	// Methods

	// RVA: 0x2AE8CAC Offset: 0x2AE8CAC VA: 0x2AE8CAC
	public void Disable() { }

	// RVA: 0x2AE8D44 Offset: 0x2AE8D44 VA: 0x2AE8D44 Slot: 4
	protected virtual void InitiateSolver() { }

	// RVA: 0x2AE8D48 Offset: 0x2AE8D48 VA: 0x2AE8D48 Slot: 5
	protected virtual void UpdateSolver() { }

	// RVA: 0x2AE8D4C Offset: 0x2AE8D4C VA: 0x2AE8D4C Slot: 6
	protected virtual void FixTransforms() { }

	// RVA: 0x2AE8D50 Offset: 0x2AE8D50 VA: 0x2AE8D50
	private void OnDisable() { }

	// RVA: 0x2AE8DE0 Offset: 0x2AE8DE0 VA: 0x2AE8DE0
	private void Start() { }

	// RVA: 0x2AE8DE4 Offset: 0x2AE8DE4 VA: 0x2AE8DE4
	private bool get_animatePhysics() { }

	// RVA: 0x2AE8D88 Offset: 0x2AE8D88 VA: 0x2AE8D88
	private void Initiate() { }

	// RVA: 0x2AE9094 Offset: 0x2AE9094 VA: 0x2AE9094
	private void Update() { }

	// RVA: 0x2AE8ED4 Offset: 0x2AE8ED4 VA: 0x2AE8ED4
	private void FindAnimatorRecursive(Transform t, bool findInChildren) { }

	// RVA: 0x2AE90E0 Offset: 0x2AE90E0 VA: 0x2AE90E0
	private bool get_isAnimated() { }

	// RVA: 0x2AE919C Offset: 0x2AE919C VA: 0x2AE919C
	private void FixedUpdate() { }

	// RVA: 0x2AE91F8 Offset: 0x2AE91F8 VA: 0x2AE91F8
	private void LateUpdate() { }

	// RVA: 0x2AE9254 Offset: 0x2AE9254 VA: 0x2AE9254
	public void UpdateSolverExternal() { }

	// RVA: 0x2AE929C Offset: 0x2AE929C VA: 0x2AE929C
	public void .ctor() { }
}

// Namespace: RootMotion
