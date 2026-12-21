// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 432517-432558

public abstract class OffsetModifier : MonoBehaviour // TypeDefIndex: 8061
{
	// Fields
	[TooltipAttribute] // RVA: 0xE3043C Offset: 0xE3043C VA: 0xE3043C
	public float weight; // 0x18
	[TooltipAttribute] // RVA: 0xE30474 Offset: 0xE30474 VA: 0xE30474
	public FullBodyBipedIK ik; // 0x20
	protected float lastTime; // 0x28

	// Properties
	protected float deltaTime { get; }

	// Methods

	// RVA: 0x1F32828 Offset: 0x1F32828 VA: 0x1F32828
	protected float get_deltaTime() { }

	// RVA: -1 Offset: -1 Slot: 4
	protected abstract void OnModifyOffset();

	// RVA: 0x1F32854 Offset: 0x1F32854 VA: 0x1F32854 Slot: 5
	protected virtual void Start() { }

	[IteratorStateMachineAttribute] // RVA: 0xE369B8 Offset: 0xE369B8 VA: 0xE369B8
	// RVA: 0x1F32880 Offset: 0x1F32880 VA: 0x1F32880
	private IEnumerator Initiate() { }

	// RVA: 0x1F3291C Offset: 0x1F3291C VA: 0x1F3291C
	private void ModifyOffset() { }

	// RVA: 0x1F32A28 Offset: 0x1F32A28 VA: 0x1F32A28
	protected void ApplyLimits(OffsetModifier.OffsetLimits[] limits) { }

	// RVA: 0x1F32D44 Offset: 0x1F32D44 VA: 0x1F32D44 Slot: 6
	protected virtual void OnDestroy() { }

	// RVA: 0x1F32E3C Offset: 0x1F32E3C VA: 0x1F32E3C
	protected void .ctor() { }
}

// Namespace: 
[Serializable]
