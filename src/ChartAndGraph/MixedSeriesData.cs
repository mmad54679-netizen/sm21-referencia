using System;
using System.Collections.Generic;

namespace ChartAndGraph;

internal class MixedSeriesData : ScrollableChartData
{
	internal class CategoryChartView
	{
		public Type mType;

		public bool IsPrefabed;

		public BaseScrollableCategoryData mCategory;

		public ScrollableAxisChart mObject;

		public CategoryFilter Filter;

		public CategoryChartView()
		{
			throw null;
		}
	}

	internal class CategoryData : BaseScrollableCategoryData
	{
		public Type Selected;

		public Dictionary<string, CategoryChartView> CategoryViews;

		public List<MixedSeriesGenericValue> Data;

		public float Depth;

		public CategoryChartView getCurrent()
		{
			throw null;
		}

		public CategoryData()
		{
			throw null;
		}
	}

	public abstract class CategoryFilter
	{
		public abstract void FilterCategory(IList<MixedSeriesGenericValue> input, List<MixedSeriesGenericValue> output);

		protected CategoryFilter()
		{
			throw null;
		}
	}

	private IMixedChartDelegate mParent;

	public MixedSeriesData(MixedSeriesChart parent)
	{
		throw null;
	}

	private CategoryChartView CreateCategoryView(Type t, ScrollableAxisChart prefab)
	{
		throw null;
	}

	public void ClearCateogory(string category)
	{
		throw null;
	}

	public void SetCategoryFilter<T>(string category, CategoryFilter filter)
	{
		throw null;
	}

	public void AppendDatumToCategory(string category, MixedSeriesGenericValue data)
	{
		throw null;
	}

	public void AddCategory<T>(string category, float depth, CategoryFilter filter = null, T prefab = null) where T : ScrollableAxisChart
	{
		throw null;
	}

	public void ChangeCategory<T>(string category, T prefab = null) where T : ScrollableAxisChart
	{
		throw null;
	}

	public T GetDataSource<T>(string category) where T : ScrollableChartData
	{
		throw null;
	}

	public override void OnAfterDeserialize()
	{
		throw null;
	}

	public override void OnBeforeSerialize()
	{
		throw null;
	}

	protected override void AppendDatum(string category, MixedSeriesGenericValue value)
	{
		throw null;
	}

	public override BaseScrollableCategoryData GetDefaultCategory()
	{
		throw null;
	}

	protected override void InnerClearCategory(string category)
	{
		throw null;
	}

	protected override bool AddCategory(string category, BaseScrollableCategoryData data)
	{
		throw null;
	}

	protected override void AppendDatum(string category, IList<MixedSeriesGenericValue> value)
	{
		throw null;
	}
}
