// namespace: RootMotion.Demos
// kind: class
// source: dump.cs lines 423173-423205

public class AnimationWarping : OffsetModifier // TypeDefIndex: 7844
{
	// Fields
	[TooltipAttribute] // RVA: 0xE2C408 Offset: 0xE2C408 VA: 0xE2C408
	public Animator animator; // 0x30
	public AimIK lookIK; // 0x38
	[TooltipAttribute] // RVA: 0xE2C440 Offset: 0xE2C440 VA: 0xE2C440
	public AnimationWarping.EffectorMode effectorMode; // 0x40
	[SpaceAttribute] // RVA: 0xE2C478 Offset: 0xE2C478 VA: 0xE2C478
	[TooltipAttribute] // RVA: 0xE2C478 Offset: 0xE2C478 VA: 0xE2C478
	public AnimationWarping.Warp[] warps; // 0x48
	private AnimationWarping.EffectorMode lastMode; // 0x50

	// Methods

	// RVA: 0x1EB73D8 Offset: 0x1EB73D8 VA: 0x1EB73D8 Slot: 5
	protected override void Start() { }

	// RVA: 0x1EB7404 Offset: 0x1EB7404 VA: 0x1EB7404
	public float GetWarpWeight(int warpIndex) { }

	// RVA: 0x1EB7530 Offset: 0x1EB7530 VA: 0x1EB7530 Slot: 4
	protected override void OnModifyOffset() { }

	// RVA: 0x1EB7994 Offset: 0x1EB7994 VA: 0x1EB7994
	private void OnDisable() { }

	// RVA: 0x1EB7A34 Offset: 0x1EB7A34 VA: 0x1EB7A34
	public void .ctor() { }
}

// Namespace: 
[Serializable]
