using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ChartAndGraph;

internal class ChartItemTextBlend : ChartItemLerpEffect
{
	private Text mText;

	private Shadow[] mShadows;

	private Dictionary<Object, float> mInitialValues;

	private CanvasRenderer mRenderer;

	internal override Quaternion Rotation
	{
		get
		{
			throw null;
		}
	}

	internal override Vector3 ScaleMultiplier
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

	protected override void Start()
	{
		throw null;
	}

	protected override float GetStartValue()
	{
		throw null;
	}

	private CanvasRenderer EnsureRenderer()
	{
		throw null;
	}

	protected override void ApplyLerp(float value)
	{
		throw null;
	}

	public ChartItemTextBlend()
	{
		throw null;
	}
}
