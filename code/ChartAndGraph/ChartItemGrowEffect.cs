// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 576716-576779

internal class ChartItemGrowEffect : ChartItemEffect // TypeDefIndex: 11649
{
	// Fields
	private const int NoOp = 0;
	private const int GrowOp = 1;
	private const int ShrinkOp = 2;
	private const int GrowShrinkOp = 3;
	public float GrowMultiplier; // 0x38
	public bool VerticalOnly; // 0x3C
	public bool HorizontalOnly; // 0x3D
	public float TimeScale; // 0x40
	public AnimationCurve GrowEaseFunction; // 0x48
	public AnimationCurve ShrinkEaseFunction; // 0x50
	private float mScaleMultiplier; // 0x58
	private float mStartTime; // 0x5C
	private float mStartValue; // 0x60
	private int Operation; // 0x64
	private bool mDeactivateOnEnd; // 0x68

	// Properties
	internal override Vector3 ScaleMultiplier { get; }
	internal override Quaternion Rotation { get; }
	internal override Vector3 Translation { get; }

	// Methods

	// RVA: 0x1D60B0C Offset: 0x1D60B0C VA: 0x1D60B0C Slot: 10
	internal override Vector3 get_ScaleMultiplier() { }

	// RVA: 0x1D60B94 Offset: 0x1D60B94 VA: 0x1D60B94 Slot: 11
	internal override Quaternion get_Rotation() { }

	// RVA: 0x1D60BF4 Offset: 0x1D60BF4 VA: 0x1D60BF4 Slot: 12
	internal override Vector3 get_Translation() { }

	// RVA: 0x1D60C54 Offset: 0x1D60C54 VA: 0x1D60C54
	public void GrowAndShrink() { }

	// RVA: 0x1D60C94 Offset: 0x1D60C94 VA: 0x1D60C94
	public bool CheckAnimationEnded(float time, AnimationCurve curve) { }

	// RVA: 0x1D60D84 Offset: 0x1D60D84 VA: 0x1D60D84
	private void FixEaseFunction(AnimationCurve curve) { }

	// RVA: 0x1D60DC4 Offset: 0x1D60DC4 VA: 0x1D60DC4
	private void Update() { }

	// RVA: 0x1D61038 Offset: 0x1D61038 VA: 0x1D61038 Slot: 9
	public override void TriggerOut(bool deactivateOnEnd) { }

	// RVA: 0x1D61080 Offset: 0x1D61080 VA: 0x1D61080 Slot: 8
	public override void TriggerIn(bool deactivateOnEnd) { }

	// RVA: 0x1D610C8 Offset: 0x1D610C8 VA: 0x1D610C8
	public void Grow() { }

	// RVA: 0x1D60FF8 Offset: 0x1D60FF8 VA: 0x1D60FF8
	public void Shrink() { }

	// RVA: 0x1D61108 Offset: 0x1D61108 VA: 0x1D61108
	public void .ctor() { }
}

// Namespace: ChartAndGraph
