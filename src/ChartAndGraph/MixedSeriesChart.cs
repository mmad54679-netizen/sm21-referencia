using System;
using System.Collections.Generic;

namespace ChartAndGraph;

internal abstract class MixedSeriesChart : ScrollableAxisChart, IMixedChartDelegate
{
	private HashSet<ScrollableAxisChart> mContainedCharts;

	private List<MixedSeriesGenericValue> mFilteredData;

	private MixedSeriesData mData;

	private Dictionary<string, BaseScrollableCategoryData> mCategories;

	private static Dictionary<string, ScrollableAxisChart> mPrefabs;

	public MixedSeriesData Data
	{
		get
		{
			throw null;
		}
	}

	public override bool SupportRealtimeGeneration
	{
		get
		{
			throw null;
		}
	}

	protected override IChartData DataLink
	{
		get
		{
			throw null;
		}
	}

	protected override LegenedData LegendInfo
	{
		get
		{
			throw null;
		}
	}

	protected override bool SupportsCategoryLabels
	{
		get
		{
			throw null;
		}
	}

	protected override bool SupportsGroupLables
	{
		get
		{
			throw null;
		}
	}

	protected override bool SupportsItemLabels
	{
		get
		{
			throw null;
		}
	}

	protected override float TotalDepthLink
	{
		get
		{
			throw null;
		}
	}

	protected override float TotalHeightLink
	{
		get
		{
			throw null;
		}
	}

	protected override float TotalWidthLink
	{
		get
		{
			throw null;
		}
	}

	public static void EnsureLoadPrefabs()
	{
		throw null;
	}

	public MixedSeriesChart()
	{
		throw null;
	}

	protected override void Start()
	{
		throw null;
	}

	protected override float GetScrollingRange(int axis)
	{
		throw null;
	}

	protected override bool HasValues(AxisBase axis)
	{
		throw null;
	}

	protected override double MaxValue(AxisBase axis)
	{
		throw null;
	}

	protected override double MinValue(AxisBase axis)
	{
		throw null;
	}

	protected override void ClearChart()
	{
		throw null;
	}

	public override void InternalGenerateChart()
	{
		throw null;
	}

	ScrollableAxisChart IMixedChartDelegate.CreateCategoryView(Type t, ScrollableAxisChart prefab)
	{
		throw null;
	}

	void IMixedChartDelegate.RealaseChart(ScrollableAxisChart chart)
	{
		throw null;
	}

	void IMixedChartDelegate.DeactivateChart(ScrollableAxisChart chart)
	{
		throw null;
	}

	void IMixedChartDelegate.SetData(Dictionary<string, BaseScrollableCategoryData> data)
	{
		throw null;
	}

	void IMixedChartDelegate.ReactivateChart(ScrollableAxisChart chart)
	{
		throw null;
	}

	static MixedSeriesChart()
	{
		throw null;
	}
}
