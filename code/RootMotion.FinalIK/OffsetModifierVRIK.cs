// namespace: RootMotion.FinalIK
// kind: class
// source: dump.cs lines 432640-432678

public abstract class OffsetModifierVRIK : MonoBehaviour // TypeDefIndex: 8064
{
	// Fields
	[TooltipAttribute] // RVA: 0xE304AC Offset: 0xE304AC VA: 0xE304AC
	public float weight; // 0x18
	[TooltipAttribute] // RVA: 0xE304E4 Offset: 0xE304E4 VA: 0xE304E4
	public VRIK ik; // 0x20
	private float lastTime; // 0x28

	// Properties
	protected float deltaTime { get; }

	// Methods

	// RVA: 0x1F3310C Offset: 0x1F3310C VA: 0x1F3310C
	protected float get_deltaTime() { }

	// RVA: -1 Offset: -1 Slot: 4
	protected abstract void OnModifyOffset();

	// RVA: 0x1F33138 Offset: 0x1F33138 VA: 0x1F33138 Slot: 5
	protected virtual void Start() { }

	[IteratorStateMachineAttribute] // RVA: 0xE36A1C Offset: 0xE36A1C VA: 0xE36A1C
	// RVA: 0x1F33164 Offset: 0x1F33164 VA: 0x1F33164
	private IEnumerator Initiate() { }

	// RVA: 0x1F33200 Offset: 0x1F33200 VA: 0x1F33200
	private void ModifyOffset() { }

	// RVA: 0x1F3330C Offset: 0x1F3330C VA: 0x1F3330C Slot: 6
	protected virtual void OnDestroy() { }

	// RVA: 0x1F33404 Offset: 0x1F33404 VA: 0x1F33404
	protected void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE2BB24 Offset: 0xE2BB24 VA: 0xE2BB24
