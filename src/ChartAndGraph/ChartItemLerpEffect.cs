using UnityEngine;

namespace ChartAndGraph;

public abstract class ChartItemLerpEffect : ChartItemEffect
{
	private const int NoOp = 0;

	private const int GrowOp = 1;

	private const int ShrinkOp = 2;

	private const int GrowShrinkOp = 3;

	public float TimeScale;

	public AnimationCurve GrowEaseFunction;

	public AnimationCurve ShrinkEaseFunction;

	private float mStartTime;

	private float mStartValue;

	private int Operation;

	private bool mDeactivateOnEnd;

	protected override void Start()
	{
		throw null;
	}

	public void GrowAndShrink()
	{
		throw null;
	}

	public bool CheckAnimationEnded(float time, AnimationCurve curve)
	{
		throw null;
	}

	private void FixEaseFunction(AnimationCurve curve)
	{
		throw null;
	}

	protected abstract void ApplyLerp(float value);

	protected abstract float GetStartValue();

	private void Update()
	{
		throw null;
	}

	public override void TriggerOut(bool deactivateOnEnd)
	{
		throw null;
	}

	public override void TriggerIn(bool deactivateOnEnd)
	{
		throw null;
	}

	public void Grow()
	{
		throw null;
	}

	public void Shrink()
	{
		throw null;
	}

	protected ChartItemLerpEffect()
	{
		throw null;
	}
}
