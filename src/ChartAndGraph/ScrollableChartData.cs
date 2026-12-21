using System;
using System.Collections.Generic;

namespace ChartAndGraph;

public abstract class ScrollableChartData : IChartData, IMixedSeriesProxy
{
	protected List<BaseSlider> mSliders;

	protected Dictionary<string, BaseScrollableCategoryData> mData;

	protected bool mSuspendEvents;

	private double automaticVerticalViewGap;

	private bool automaticVerticallView;

	private double automaticcHorizontaViewGap;

	private bool automaticHorizontalView;

	private double horizontalViewSize;

	private double horizontalViewOrigin;

	private double verticalViewSize;

	private double verticalViewOrigin;

	public double AutomaticVerticallViewGap
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public bool AutomaticVerticallView
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public double AutomaticcHorizontaViewGap
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public bool AutomaticHorizontalView
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public double HorizontalViewSize
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public double HorizontalViewOrigin
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public double VerticalViewSize
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public double VerticalViewOrigin
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	protected event EventHandler DataChanged
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	protected event Action<int, string> RealtimeDataChanged
	{
		add
		{
			throw null;
		}
		remove
		{
			throw null;
		}
	}

	public void StartBatch()
	{
		throw null;
	}

	public void EndBatch()
	{
		throw null;
	}

	public void Clear()
	{
		throw null;
	}

	public void Update()
	{
		throw null;
	}

	public bool HasCategory(string category)
	{
		throw null;
	}

	protected void ModifyMinMax(BaseScrollableCategoryData data, DoubleVector3 point)
	{
		throw null;
	}

	public virtual double GetMaxValue(int axis, bool dataValue)
	{
		throw null;
	}

	public virtual double GetMinValue(int axis, bool dataValue)
	{
		throw null;
	}

	protected void RaiseRealtimeDataChanged(int index, string category)
	{
		throw null;
	}

	protected void RaiseDataChanged()
	{
		throw null;
	}

	public void RestoreDataValues()
	{
		throw null;
	}

	private void RestoreDataValues(int axis)
	{
		throw null;
	}

	protected abstract void InnerClearCategory(string category);

	protected abstract bool AddCategory(string category, BaseScrollableCategoryData data);

	protected abstract void AppendDatum(string category, MixedSeriesGenericValue value);

	protected abstract void AppendDatum(string category, IList<MixedSeriesGenericValue> value);

	public abstract BaseScrollableCategoryData GetDefaultCategory();

	public abstract void OnAfterDeserialize();

	public abstract void OnBeforeSerialize();

	bool IMixedSeriesProxy.AddCategory(string category, BaseScrollableCategoryData data)
	{
		throw null;
	}

	bool IMixedSeriesProxy.HasCategory(string catgeory)
	{
		throw null;
	}

	void IMixedSeriesProxy.ClearCategory(string category)
	{
		throw null;
	}

	void IMixedSeriesProxy.AppendDatum(string category, MixedSeriesGenericValue value)
	{
		throw null;
	}

	void IMixedSeriesProxy.AppendDatum(string category, IList<MixedSeriesGenericValue> value)
	{
		throw null;
	}

	protected ScrollableChartData()
	{
		throw null;
	}

	private bool _003CUpdate_003Eb__44_0(BaseSlider x)
	{
		throw null;
	}
}
