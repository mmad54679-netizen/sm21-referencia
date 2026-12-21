// namespace: UnityEngine
// kind: class
// source: dump.cs lines 285432-285719

public class Animator : Behaviour // TypeDefIndex: 4429
{
	// Properties
	public bool isHuman { get; }
	public bool hasRootMotion { get; }
	public Vector3 deltaPosition { get; }
	public Quaternion deltaRotation { get; }
	public bool applyRootMotion { set; }
	public AnimatorUpdateMode updateMode { get; set; }
	public int layerCount { get; }
	public float pivotWeight { get; }
	public Vector3 pivotPosition { get; }
	public float speed { get; set; }
	public RuntimeAnimatorController runtimeAnimatorController { get; set; }
	public bool hasBoundPlayables { get; }
	public bool logWarnings { get; }

	// Methods

	[NativeMethodAttribute] // RVA: 0xDC6800 Offset: 0xDC6800 VA: 0xDC6800
	// RVA: 0x2B6CF5C Offset: 0x2B6CF5C VA: 0x2B6CF5C
	public bool get_isHuman() { }

	[NativeMethodAttribute] // RVA: 0xDC6838 Offset: 0xDC6838 VA: 0xDC6838
	// RVA: 0x2B6CF9C Offset: 0x2B6CF9C VA: 0x2B6CF9C
	public bool get_hasRootMotion() { }

	// RVA: 0x2B6CFDC Offset: 0x2B6CFDC VA: 0x2B6CFDC
	public float GetFloat(string name) { }

	// RVA: 0x2B6D07C Offset: 0x2B6D07C VA: 0x2B6D07C
	public void SetFloat(string name, float value) { }

	// RVA: 0x2B6D13C Offset: 0x2B6D13C VA: 0x2B6D13C
	public bool GetBool(string name) { }

	// RVA: 0x2B6D1DC Offset: 0x2B6D1DC VA: 0x2B6D1DC
	public void SetBool(string name, bool value) { }

	// RVA: 0x2B6D28C Offset: 0x2B6D28C VA: 0x2B6D28C
	public void SetTrigger(string name) { }

	// RVA: 0x2B6D32C Offset: 0x2B6D32C VA: 0x2B6D32C
	public void ResetTrigger(string name) { }

	// RVA: 0x2B6D3CC Offset: 0x2B6D3CC VA: 0x2B6D3CC
	public Vector3 get_deltaPosition() { }

	// RVA: 0x2B6D47C Offset: 0x2B6D47C VA: 0x2B6D47C
	public Quaternion get_deltaRotation() { }

	// RVA: 0x2B6D528 Offset: 0x2B6D528 VA: 0x2B6D528
	public void set_applyRootMotion(bool value) { }

	// RVA: 0x2B6D578 Offset: 0x2B6D578 VA: 0x2B6D578
	public AnimatorUpdateMode get_updateMode() { }

	// RVA: 0x2B6D5B8 Offset: 0x2B6D5B8 VA: 0x2B6D5B8
	public void set_updateMode(AnimatorUpdateMode value) { }

	// RVA: 0x2B6D608 Offset: 0x2B6D608 VA: 0x2B6D608
	public void SetIKPosition(AvatarIKGoal goal, Vector3 goalPosition) { }

	// RVA: 0x2B6D730 Offset: 0x2B6D730 VA: 0x2B6D730
	private void SetGoalPosition(AvatarIKGoal goal, Vector3 goalPosition) { }

	// RVA: 0x2B6D7F0 Offset: 0x2B6D7F0 VA: 0x2B6D7F0
	public void SetIKRotation(AvatarIKGoal goal, Quaternion goalRotation) { }

	// RVA: 0x2B6D84C Offset: 0x2B6D84C VA: 0x2B6D84C
	private void SetGoalRotation(AvatarIKGoal goal, Quaternion goalRotation) { }

	// RVA: 0x2B6D90C Offset: 0x2B6D90C VA: 0x2B6D90C
	public void SetIKPositionWeight(AvatarIKGoal goal, float value) { }

	// RVA: 0x2B6D970 Offset: 0x2B6D970 VA: 0x2B6D970
	private void SetGoalWeightPosition(AvatarIKGoal goal, float value) { }

	// RVA: 0x2B6D9D0 Offset: 0x2B6D9D0 VA: 0x2B6D9D0
	public void SetIKRotationWeight(AvatarIKGoal goal, float value) { }

	// RVA: 0x2B6DA34 Offset: 0x2B6DA34 VA: 0x2B6DA34
	private void SetGoalWeightRotation(AvatarIKGoal goal, float value) { }

	// RVA: 0x2B6DA94 Offset: 0x2B6DA94 VA: 0x2B6DA94
	public void SetLookAtPosition(Vector3 lookAtPosition) { }

	[NativeMethodAttribute] // RVA: 0xDC6870 Offset: 0xDC6870 VA: 0xDC6870
	// RVA: 0x2B6DAE0 Offset: 0x2B6DAE0 VA: 0x2B6DAE0
	private void SetLookAtPositionInternal(Vector3 lookAtPosition) { }

	// RVA: 0x2B6DB88 Offset: 0x2B6DB88 VA: 0x2B6DB88
	public void SetLookAtWeight(float weight, float bodyWeight, float headWeight, float eyesWeight, float clampWeight) { }

	[NativeMethodAttribute] // RVA: 0xDC68A8 Offset: 0xDC68A8 VA: 0xDC68A8
	// RVA: 0x2B6DC0C Offset: 0x2B6DC0C VA: 0x2B6DC0C
	private void SetLookAtWeightInternal(float weight, float bodyWeight, float headWeight, float eyesWeight, float clampWeight) { }

	// RVA: -1 Offset: -1
	private static T[] ConvertStateMachineBehaviour<T>(ScriptableObject[] rawObjects) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5B3C0 Offset: 0x1F5B3C0 VA: 0x1F5B3C0
	|-Animator.ConvertStateMachineBehaviour<object>
	*/

	// RVA: -1 Offset: -1
	public T[] GetBehaviours<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5B4C8 Offset: 0x1F5B4C8 VA: 0x1F5B4C8
	|-Animator.GetBehaviours<CardShower>
	|-Animator.GetBehaviours<object>
	*/

	[FreeFunctionAttribute] // RVA: 0xDC68E0 Offset: 0xDC68E0 VA: 0xDC68E0
	// RVA: 0x2B6DC8C Offset: 0x2B6DC8C VA: 0x2B6DC8C
	internal ScriptableObject[] InternalGetBehaviours(Type type) { }

	// RVA: 0x2B6DCDC Offset: 0x2B6DCDC VA: 0x2B6DCDC
	public int get_layerCount() { }

	// RVA: 0x2B6DD1C Offset: 0x2B6DD1C VA: 0x2B6DD1C
	public void SetLayerWeight(int layerIndex, float weight) { }

	// RVA: 0x2B6DD7C Offset: 0x2B6DD7C VA: 0x2B6DD7C
	private void GetAnimatorStateInfo(int layerIndex, StateInfoIndex stateInfoIndex, out AnimatorStateInfo info) { }

	// RVA: 0x2B6DDE4 Offset: 0x2B6DDE4 VA: 0x2B6DDE4
	public AnimatorStateInfo GetCurrentAnimatorStateInfo(int layerIndex) { }

	// RVA: 0x2B6DE70 Offset: 0x2B6DE70 VA: 0x2B6DE70
	public AnimatorStateInfo GetNextAnimatorStateInfo(int layerIndex) { }

	// RVA: 0x2B6DEFC Offset: 0x2B6DEFC VA: 0x2B6DEFC
	private void GetAnimatorTransitionInfo(int layerIndex, out AnimatorTransitionInfo info) { }

	// RVA: 0x2B6DF54 Offset: 0x2B6DF54 VA: 0x2B6DF54
	public AnimatorTransitionInfo GetAnimatorTransitionInfo(int layerIndex) { }

	// RVA: 0x2B6DFC8 Offset: 0x2B6DFC8 VA: 0x2B6DFC8
	internal int GetAnimatorClipInfoCount(int layerIndex, bool current) { }

	// RVA: 0x2B6E020 Offset: 0x2B6E020 VA: 0x2B6E020
	public int GetCurrentAnimatorClipInfoCount(int layerIndex) { }

	// RVA: 0x2B6E074 Offset: 0x2B6E074 VA: 0x2B6E074
	public int GetNextAnimatorClipInfoCount(int layerIndex) { }

	// RVA: 0x2B6E0C8 Offset: 0x2B6E0C8 VA: 0x2B6E0C8
	public void GetCurrentAnimatorClipInfo(int layerIndex, List<AnimatorClipInfo> clips) { }

	[FreeFunctionAttribute] // RVA: 0xDC6924 Offset: 0xDC6924 VA: 0xDC6924
	// RVA: 0x2B6E188 Offset: 0x2B6E188 VA: 0x2B6E188
	private void GetAnimatorClipInfoInternal(int layerIndex, bool isCurrent, object clips) { }

	// RVA: 0x2B6E1F0 Offset: 0x2B6E1F0 VA: 0x2B6E1F0
	public void GetNextAnimatorClipInfo(int layerIndex, List<AnimatorClipInfo> clips) { }

	// RVA: 0x2B6E2B0 Offset: 0x2B6E2B0 VA: 0x2B6E2B0
	public bool IsInTransition(int layerIndex) { }

	// RVA: 0x2B6E300 Offset: 0x2B6E300 VA: 0x2B6E300
	public float get_pivotWeight() { }

	// RVA: 0x2B6E340 Offset: 0x2B6E340 VA: 0x2B6E340
	public Vector3 get_pivotPosition() { }

	// RVA: 0x2B6E3F0 Offset: 0x2B6E3F0 VA: 0x2B6E3F0
	public float get_speed() { }

	// RVA: 0x2B6E430 Offset: 0x2B6E430 VA: 0x2B6E430
	public void set_speed(float value) { }

	// RVA: 0x2B6E480 Offset: 0x2B6E480 VA: 0x2B6E480
	public void CrossFade(string stateName, float normalizedTransitionDuration, int layer, float normalizedTimeOffset) { }

	// RVA: 0x2B6E534 Offset: 0x2B6E534 VA: 0x2B6E534
	public void CrossFade(string stateName, float normalizedTransitionDuration, int layer) { }

	// RVA: 0x2B6E488 Offset: 0x2B6E488 VA: 0x2B6E488
	public void CrossFade(string stateName, float normalizedTransitionDuration, int layer, float normalizedTimeOffset, float normalizedTransitionTime) { }

	[FreeFunctionAttribute] // RVA: 0xDC6968 Offset: 0xDC6968 VA: 0xDC6968
	// RVA: 0x2B6E584 Offset: 0x2B6E584 VA: 0x2B6E584
	public void CrossFade(int stateHashName, float normalizedTransitionDuration, int layer, float normalizedTimeOffset, float normalizedTransitionTime) { }

	// RVA: 0x2B6E604 Offset: 0x2B6E604 VA: 0x2B6E604
	public void Play(string stateName, int layer) { }

	// RVA: 0x2B6E6A4 Offset: 0x2B6E6A4 VA: 0x2B6E6A4
	public void Play(string stateName) { }

	// RVA: 0x2B6E610 Offset: 0x2B6E610 VA: 0x2B6E610
	public void Play(string stateName, int layer, float normalizedTime) { }

	[FreeFunctionAttribute] // RVA: 0xDC69AC Offset: 0xDC69AC VA: 0xDC69AC
	// RVA: 0x2B6E6B4 Offset: 0x2B6E6B4 VA: 0x2B6E6B4
	public void Play(int stateNameHash, int layer, float normalizedTime) { }

	// RVA: 0x2B6E71C Offset: 0x2B6E71C VA: 0x2B6E71C
	public Transform GetBoneTransform(HumanBodyBones humanBoneId) { }

	[NativeMethodAttribute] // RVA: 0xDC69F0 Offset: 0xDC69F0 VA: 0xDC69F0
	// RVA: 0x2B6E878 Offset: 0x2B6E878 VA: 0x2B6E878
	internal Transform GetBoneTransformInternal(int humanBoneId) { }

	// RVA: 0x2B6E8C8 Offset: 0x2B6E8C8 VA: 0x2B6E8C8
	public RuntimeAnimatorController get_runtimeAnimatorController() { }

	// RVA: 0x2B6E908 Offset: 0x2B6E908 VA: 0x2B6E908
	public void set_runtimeAnimatorController(RuntimeAnimatorController value) { }

	[NativeMethodAttribute] // RVA: 0xDC6A28 Offset: 0xDC6A28 VA: 0xDC6A28
	// RVA: 0x2B6E958 Offset: 0x2B6E958 VA: 0x2B6E958
	public bool get_hasBoundPlayables() { }

	[NativeMethodAttribute] // RVA: 0xDC6A60 Offset: 0xDC6A60 VA: 0xDC6A60
	// RVA: 0x2B6E544 Offset: 0x2B6E544 VA: 0x2B6E544
	public static int StringToHash(string name) { }

	// RVA: 0x2B6D65C Offset: 0x2B6D65C VA: 0x2B6D65C
	private void CheckIfInIKPass() { }

	// RVA: 0x2B6E9D8 Offset: 0x2B6E9D8 VA: 0x2B6E9D8
	private bool IsInIKPass() { }

	[FreeFunctionAttribute] // RVA: 0xDC6AA4 Offset: 0xDC6AA4 VA: 0xDC6AA4
	// RVA: 0x2B6D0DC Offset: 0x2B6D0DC VA: 0x2B6D0DC
	private void SetFloatString(string name, float value) { }

	[FreeFunctionAttribute] // RVA: 0xDC6AE8 Offset: 0xDC6AE8 VA: 0xDC6AE8
	// RVA: 0x2B6D02C Offset: 0x2B6D02C VA: 0x2B6D02C
	private float GetFloatString(string name) { }

	[FreeFunctionAttribute] // RVA: 0xDC6B2C Offset: 0xDC6B2C VA: 0xDC6B2C
	// RVA: 0x2B6D234 Offset: 0x2B6D234 VA: 0x2B6D234
	private void SetBoolString(string name, bool value) { }

	[FreeFunctionAttribute] // RVA: 0xDC6B70 Offset: 0xDC6B70 VA: 0xDC6B70
	// RVA: 0x2B6D18C Offset: 0x2B6D18C VA: 0x2B6D18C
	private bool GetBoolString(string name) { }

	[FreeFunctionAttribute] // RVA: 0xDC6BB4 Offset: 0xDC6BB4 VA: 0xDC6BB4
	// RVA: 0x2B6D2DC Offset: 0x2B6D2DC VA: 0x2B6D2DC
	private void SetTriggerString(string name) { }

	[FreeFunctionAttribute] // RVA: 0xDC6BF8 Offset: 0xDC6BF8 VA: 0xDC6BF8
	// RVA: 0x2B6D37C Offset: 0x2B6D37C VA: 0x2B6D37C
	private void ResetTriggerString(string name) { }

	[NativeMethodAttribute] // RVA: 0xDC6C3C Offset: 0xDC6C3C VA: 0xDC6C3C
	// RVA: 0x2B6EA18 Offset: 0x2B6EA18 VA: 0x2B6EA18
	public void Update(float deltaTime) { }

	// RVA: 0x2B6EA68 Offset: 0x2B6EA68 VA: 0x2B6EA68
	public void ApplyBuiltinRootMotion() { }

	// RVA: 0x2B6E998 Offset: 0x2B6E998 VA: 0x2B6E998
	public bool get_logWarnings() { }

	// RVA: 0x2B6EAA8 Offset: 0x2B6EAA8 VA: 0x2B6EAA8
	public void .ctor() { }

	// RVA: 0x2B6D42C Offset: 0x2B6D42C VA: 0x2B6D42C
	private void get_deltaPosition_Injected(out Vector3 ret) { }

	// RVA: 0x2B6D4D8 Offset: 0x2B6D4D8 VA: 0x2B6D4D8
	private void get_deltaRotation_Injected(out Quaternion ret) { }

	// RVA: 0x2B6D798 Offset: 0x2B6D798 VA: 0x2B6D798
	private void SetGoalPosition_Injected(AvatarIKGoal goal, ref Vector3 goalPosition) { }

	// RVA: 0x2B6D8B4 Offset: 0x2B6D8B4 VA: 0x2B6D8B4
	private void SetGoalRotation_Injected(AvatarIKGoal goal, ref Quaternion goalRotation) { }

	// RVA: 0x2B6DB38 Offset: 0x2B6DB38 VA: 0x2B6DB38
	private void SetLookAtPositionInternal_Injected(ref Vector3 lookAtPosition) { }

	// RVA: 0x2B6E3A0 Offset: 0x2B6E3A0 VA: 0x2B6E3A0
	private void get_pivotPosition_Injected(out Vector3 ret) { }
}

// Namespace: UnityEngine
[NativeHeaderAttribute] // RVA: 0xDC53FC Offset: 0xDC53FC VA: 0xDC53FC
[DefaultMemberAttribute] // RVA: 0xDC53FC Offset: 0xDC53FC VA: 0xDC53FC
[UsedByNativeCodeAttribute] // RVA: 0xDC53FC Offset: 0xDC53FC VA: 0xDC53FC
[NativeHeaderAttribute] // RVA: 0xDC53FC Offset: 0xDC53FC VA: 0xDC53FC
