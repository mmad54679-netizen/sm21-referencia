// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 576780-576834

public abstract class ChartItemLerpEffect : ChartItemEffect // TypeDefIndex: 11650
{
	// Fields
	private const int NoOp = 0;
	private const int GrowOp = 1;
	private const int ShrinkOp = 2;
	private const int GrowShrinkOp = 3;
	public float TimeScale; // 0x38
	public AnimationCurve GrowEaseFunction; // 0x40
	public AnimationCurve ShrinkEaseFunction; // 0x48
	private float mStartTime; // 0x50
	private float mStartValue; // 0x54
	private int Operation; // 0x58
	private bool mDeactivateOnEnd; // 0x5C

	// Methods

	// RVA: 0x1D61188 Offset: 0x1D61188 VA: 0x1D61188 Slot: 6
	protected override void Start() { }

	// RVA: 0x1D611B4 Offset: 0x1D611B4 VA: 0x1D611B4
	public void GrowAndShrink() { }

	// RVA: 0x1D6126C Offset: 0x1D6126C VA: 0x1D6126C
	public bool CheckAnimationEnded(float time, AnimationCurve curve) { }

	// RVA: 0x1D61340 Offset: 0x1D61340 VA: 0x1D61340
	private void FixEaseFunction(AnimationCurve curve) { }

	// RVA: -1 Offset: -1 Slot: 13
	protected abstract void ApplyLerp(float value);

	// RVA: -1 Offset: -1 Slot: 14
	protected abstract float GetStartValue();

	// RVA: 0x1D61380 Offset: 0x1D61380 VA: 0x1D61380
	private void Update() { }

	// RVA: 0x1D616BC Offset: 0x1D616BC VA: 0x1D616BC Slot: 9
	public override void TriggerOut(bool deactivateOnEnd) { }

	// RVA: 0x1D616C8 Offset: 0x1D616C8 VA: 0x1D616C8 Slot: 8
	public override void TriggerIn(bool deactivateOnEnd) { }

	// RVA: 0x1D616D4 Offset: 0x1D616D4 VA: 0x1D616D4
	public void Grow() { }

	// RVA: 0x1D61604 Offset: 0x1D61604 VA: 0x1D61604
	public void Shrink() { }

	// RVA: 0x1D6178C Offset: 0x1D6178C VA: 0x1D6178C
	protected void .ctor() { }
}

// Namespace: ChartAndGraph
