// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 425229-425318

public class BipedIK : SolverManager // TypeDefIndex: 7914
{
	// Fields
	public BipedReferences references; // 0x38
	public BipedIKSolvers solvers; // 0x40

	// Methods

	[ContextMenu] // RVA: 0xE34E48 Offset: 0xE34E48 VA: 0xE34E48
	// RVA: 0x1D3A20C Offset: 0x1D3A20C VA: 0x1D3A20C
	private void OpenUserManual() { }

	[ContextMenu] // RVA: 0xE34E80 Offset: 0xE34E80 VA: 0xE34E80
	// RVA: 0x1D3A258 Offset: 0x1D3A258 VA: 0x1D3A258
	private void OpenScriptReference() { }

	[ContextMenu] // RVA: 0xE34EB8 Offset: 0xE34EB8 VA: 0xE34EB8
	// RVA: 0x1D3A2A4 Offset: 0x1D3A2A4 VA: 0x1D3A2A4
	private void SupportGroup() { }

	[ContextMenu] // RVA: 0xE34EF0 Offset: 0xE34EF0 VA: 0xE34EF0
	// RVA: 0x1D3A2F0 Offset: 0x1D3A2F0 VA: 0x1D3A2F0
	private void ASThread() { }

	// RVA: 0x1D3A33C Offset: 0x1D3A33C VA: 0x1D3A33C
	public float GetIKPositionWeight(AvatarIKGoal goal) { }

	// RVA: 0x1D3A3D8 Offset: 0x1D3A3D8 VA: 0x1D3A3D8
	public float GetIKRotationWeight(AvatarIKGoal goal) { }

	// RVA: 0x1D2396C Offset: 0x1D2396C VA: 0x1D2396C
	public void SetIKPositionWeight(AvatarIKGoal goal, float weight) { }

	// RVA: 0x1D2399C Offset: 0x1D2399C VA: 0x1D2399C
	public void SetIKRotationWeight(AvatarIKGoal goal, float weight) { }

	// RVA: 0x1D238E8 Offset: 0x1D238E8 VA: 0x1D238E8
	public void SetIKPosition(AvatarIKGoal goal, Vector3 IKPosition) { }

	// RVA: 0x1D23928 Offset: 0x1D23928 VA: 0x1D23928
	public void SetIKRotation(AvatarIKGoal goal, Quaternion IKRotation) { }

	// RVA: 0x1D3A3F8 Offset: 0x1D3A3F8 VA: 0x1D3A3F8
	public Vector3 GetIKPosition(AvatarIKGoal goal) { }

	// RVA: 0x1D3A41C Offset: 0x1D3A41C VA: 0x1D3A41C
	public Quaternion GetIKRotation(AvatarIKGoal goal) { }

	// RVA: 0x1D238C0 Offset: 0x1D238C0 VA: 0x1D238C0
	public void SetLookAtWeight(float weight, float bodyWeight, float headWeight, float eyesWeight, float clampWeight, float clampWeightHead, float clampWeightEyes) { }

	// RVA: 0x1D23894 Offset: 0x1D23894 VA: 0x1D23894
	public void SetLookAtPosition(Vector3 lookAtPosition) { }

	// RVA: 0x1D3A440 Offset: 0x1D3A440 VA: 0x1D3A440
	public void SetSpinePosition(Vector3 spinePosition) { }

	// RVA: 0x1D3A46C Offset: 0x1D3A46C VA: 0x1D3A46C
	public void SetSpineWeight(float weight) { }

	// RVA: 0x1D3A35C Offset: 0x1D3A35C VA: 0x1D3A35C
	public IKSolverLimb GetGoalIK(AvatarIKGoal goal) { }

	// RVA: 0x1D3A494 Offset: 0x1D3A494 VA: 0x1D3A494
	public void InitiateBipedIK() { }

	// RVA: 0x1D3A4A0 Offset: 0x1D3A4A0 VA: 0x1D3A4A0
	public void UpdateBipedIK() { }

	// RVA: 0x1D3A4AC Offset: 0x1D3A4AC VA: 0x1D3A4AC
	public void SetToDefaults() { }

	// RVA: 0x1D3A794 Offset: 0x1D3A794 VA: 0x1D3A794 Slot: 6
	protected override void FixTransforms() { }

	// RVA: 0x1D3A83C Offset: 0x1D3A83C VA: 0x1D3A83C Slot: 4
	protected override void InitiateSolver() { }

	// RVA: 0x1D3AB34 Offset: 0x1D3AB34 VA: 0x1D3AB34 Slot: 5
	protected override void UpdateSolver() { }

	// RVA: 0x1D3ACC0 Offset: 0x1D3ACC0 VA: 0x1D3ACC0
	public void LogWarning(string message) { }

	// RVA: 0x1D3ACF4 Offset: 0x1D3ACF4 VA: 0x1D3ACF4
	public void .ctor() { }
}

// Namespace: RootMotion.FinalIK
[Serializable]
