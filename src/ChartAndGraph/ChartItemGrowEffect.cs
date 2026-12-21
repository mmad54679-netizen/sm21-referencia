using UnityEngine;

namespace ChartAndGraph;

internal class ChartItemGrowEffect : ChartItemEffect
{
	private const int NoOp = 0;

	private const int GrowOp = 1;

	private const int ShrinkOp = 2;

	private const int GrowShrinkOp = 3;

	public float GrowMultiplier;

	public bool VerticalOnly;

	public bool HorizontalOnly;

	public float TimeScale;

	public AnimationCurve GrowEaseFunction;

	public AnimationCurve ShrinkEaseFunction;

	private float mScaleMultiplier;

	private float mStartTime;

	private float mStartValue;

	private int Operation;

	private bool mDeactivateOnEnd;

	internal override Vector3 ScaleMultiplier
	{
		get
		{
			throw null;
		}
	}

	internal override Quaternion Rotation
	{
		get
		{
			throw null;
		}
	}

	internal override Vector3 Translation
	{
		get
		{
			throw null;
		}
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

	public ChartItemGrowEffect()
	{
		throw null;
	}
}
