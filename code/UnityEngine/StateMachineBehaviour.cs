// namespace: UnityEngine
// kind: class
// source: dump.cs lines 285171-285223

public abstract class StateMachineBehaviour : ScriptableObject // TypeDefIndex: 4421
{
	// Methods

	// RVA: 0x2B6F104 Offset: 0x2B6F104 VA: 0x2B6F104 Slot: 4
	public virtual void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0x2B6F108 Offset: 0x2B6F108 VA: 0x2B6F108 Slot: 5
	public virtual void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0x2B6F10C Offset: 0x2B6F10C VA: 0x2B6F10C Slot: 6
	public virtual void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0x2B6F110 Offset: 0x2B6F110 VA: 0x2B6F110 Slot: 7
	public virtual void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0x2B6F114 Offset: 0x2B6F114 VA: 0x2B6F114 Slot: 8
	public virtual void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0x2B6F118 Offset: 0x2B6F118 VA: 0x2B6F118 Slot: 9
	public virtual void OnStateMachineEnter(Animator animator, int stateMachinePathHash) { }

	// RVA: 0x2B6F11C Offset: 0x2B6F11C VA: 0x2B6F11C Slot: 10
	public virtual void OnStateMachineExit(Animator animator, int stateMachinePathHash) { }

	// RVA: 0x2B6F120 Offset: 0x2B6F120 VA: 0x2B6F120 Slot: 11
	public virtual void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller) { }

	// RVA: 0x2B6F124 Offset: 0x2B6F124 VA: 0x2B6F124 Slot: 12
	public virtual void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller) { }

	// RVA: 0x2B6F128 Offset: 0x2B6F128 VA: 0x2B6F128 Slot: 13
	public virtual void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller) { }

	// RVA: 0x2B6F12C Offset: 0x2B6F12C VA: 0x2B6F12C Slot: 14
	public virtual void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller) { }

	// RVA: 0x2B6F130 Offset: 0x2B6F130 VA: 0x2B6F130 Slot: 15
	public virtual void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller) { }

	// RVA: 0x2B6F134 Offset: 0x2B6F134 VA: 0x2B6F134 Slot: 16
	public virtual void OnStateMachineEnter(Animator animator, int stateMachinePathHash, AnimatorControllerPlayable controller) { }

	// RVA: 0x2B6F138 Offset: 0x2B6F138 VA: 0x2B6F138 Slot: 17
	public virtual void OnStateMachineExit(Animator animator, int stateMachinePathHash, AnimatorControllerPlayable controller) { }

	// RVA: 0x2B6F13C Offset: 0x2B6F13C VA: 0x2B6F13C
	protected void .ctor() { }
}

// Namespace: UnityEngine
[NativeTypeAttribute] // RVA: 0xDC5200 Offset: 0xDC5200 VA: 0xDC5200
[NativeHeaderAttribute] // RVA: 0xDC5200 Offset: 0xDC5200 VA: 0xDC5200
