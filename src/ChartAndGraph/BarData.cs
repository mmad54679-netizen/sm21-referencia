using System;
using ChartAndGraph.DataSource;
using UnityEngine;

namespace ChartAndGraph;

[Serializable]
public class BarData : AbstractChartData, IInternalBarData, IChartData
{
	[Serializable]
	private class CategoryData
	{
		public string Name;

		public ChartDynamicMaterial Materials;

		public CategoryData()
		{
			throw null;
		}
	}

	[Serializable]
	private class DataEntry
	{
		public string GroupName;

		public string ColumnName;

		public double Amount;

		public DataEntry()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<ChartDataRow, string> _003C_003E9__47_0;

		public static Func<ChartDataColumn, string> _003C_003E9__48_0;

		public static Func<ChartDataRow, string> _003C_003E9__48_1;

		public static Func<ChartDataColumn, string> _003C_003E9__49_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal string _003CClearGroups_003Eb__47_0(ChartDataRow x)
		{
			throw null;
		}

		internal string _003CClearValues_003Eb__48_0(ChartDataColumn x)
		{
			throw null;
		}

		internal string _003CClearValues_003Eb__48_1(ChartDataRow x)
		{
			throw null;
		}

		internal string _003CClearCategories_003Eb__49_0(ChartDataColumn x)
		{
			throw null;
		}
	}

	private ChartSparseDataSource mDataSource;

	private CategoryData[] mCategories;

	private string[] mGroups;

	private DataEntry[] mData;

	private bool automaticMaxValue;

	private double maxValue;

	private bool automaticMinValue;

	private double minValue;

	ChartSparseDataSource IInternalBarData.InternalDataSource
	{
		get
		{
			throw null;
		}
	}

	public int TotalCategories
	{
		get
		{
			throw null;
		}
	}

	public int TotalGroups
	{
		get
		{
			throw null;
		}
	}

	public bool AutomaticMaxValue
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

	public double MaxValue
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

	public bool AutomaticMinValue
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

	public double MinValue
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

	public event Action ProperyUpdated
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

	protected void RaisePropertyUpdated()
	{
		throw null;
	}

	public void Update()
	{
		throw null;
	}

	public void RenameCategory(string prevName, string newName)
	{
		throw null;
	}

	public void RenameGroup(string prevName, string newName)
	{
		throw null;
	}

	public bool HasGroup(string groupName)
	{
		throw null;
	}

	public bool HasCategory(string category)
	{
		throw null;
	}

	void IInternalBarData.Update()
	{
		throw null;
	}

	public void StartBatch()
	{
		throw null;
	}

	public void EndBatch()
	{
		throw null;
	}

	public double GetMinValue()
	{
		throw null;
	}

	public double GetMaxValue()
	{
		throw null;
	}

	public string GetCategoryName(int index)
	{
		throw null;
	}

	public string GetGroupName(int index)
	{
		throw null;
	}

	public void OnBeforeSerialize()
	{
		throw null;
	}

	public void OnAfterDeserialize()
	{
		throw null;
	}

	public void AddCategory(string name, Material material)
	{
		throw null;
	}

	public void ClearGroups()
	{
		throw null;
	}

	public void ClearValues(double value = 0.0)
	{
		throw null;
	}

	public void ClearCategories()
	{
		throw null;
	}

	public void AddCategory(string name, ChartDynamicMaterial material)
	{
		throw null;
	}

	public void SetCategoryIndex(string name, int index)
	{
		throw null;
	}

	public void SetMaterial(string category, Material material)
	{
		throw null;
	}

	internal ChartDynamicMaterial GetMaterial(string category)
	{
		throw null;
	}

	public void SetMaterial(string category, ChartDynamicMaterial material)
	{
		throw null;
	}

	public void RemoveCategory(string name)
	{
		throw null;
	}

	public void RemoveGroup(string name)
	{
		throw null;
	}

	public void AddGroup(string name)
	{
		throw null;
	}

	public double GetValue(string category, string group)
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

	public void SlideValue(string category, string group, double slideTo, float totalTime, AnimationCurve curve)
	{
		throw null;
	}

	public void SlideValue(string category, string group, double slideTo, float time)
	{
		throw null;
	}

	public void SetValue(string category, string group, double amount)
	{
		throw null;
	}

	protected override void SetValueInternal(string category, string group, double amount)
	{
		throw null;
	}

	public BarData()
	{
		throw null;
	}
}
