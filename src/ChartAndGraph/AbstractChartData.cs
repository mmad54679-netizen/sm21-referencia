using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChartAndGraph;

[Serializable]
public abstract class AbstractChartData
{
	protected class Slider
	{
		public string category;

		public string group;

		public double from;

		public double to;

		public float startTime;

		public float totalTime;

		public float timeScale;

		public AnimationCurve curve;

		public bool UpdateSlider(AbstractChartData data)
		{
			throw null;
		}

		public Slider()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass2_0
	{
		public string group;

		public _003C_003Ec__DisplayClass2_0()
		{
			throw null;
		}

		internal bool _003CRemoveSliderForGroup_003Eb__0(Slider x)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass3_0
	{
		public string category;

		public _003C_003Ec__DisplayClass3_0()
		{
			throw null;
		}

		internal bool _003CRemoveSliderForCategory_003Eb__0(Slider x)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass4_0
	{
		public string category;

		public string group;

		public _003C_003Ec__DisplayClass4_0()
		{
			throw null;
		}

		internal bool _003CRemoveSlider_003Eb__0(Slider x)
		{
			throw null;
		}
	}

	protected List<Slider> mSliders;

	protected void RemoveSliderForGroup(string group)
	{
		throw null;
	}

	protected void RemoveSliderForCategory(string category)
	{
		throw null;
	}

	protected void RemoveSlider(string category, string group)
	{
		throw null;
	}

	private bool DoSlider(Slider s)
	{
		throw null;
	}

	protected void UpdateSliders()
	{
		throw null;
	}

	protected abstract void SetValueInternal(string column, string row, double value);

	protected AbstractChartData()
	{
		throw null;
	}
}
