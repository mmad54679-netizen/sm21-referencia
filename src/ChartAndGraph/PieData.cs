using System;
using ChartAndGraph.DataSource;
using UnityEngine;

namespace ChartAndGraph;

[Serializable]
public class PieData : AbstractChartData, IInternalPieData, IChartData
{
	[Serializable]
	internal class CategoryData
	{
		public string Name;

		public ChartDynamicMaterial Materials;

		public float RadiusScale;

		public float DepthScale;

		public float DepthOffset;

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

		public static Func<ChartDataColumn, string> _003C_003E9__28_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal string _003CClear_003Eb__28_0(ChartDataColumn x)
		{
			throw null;
		}
	}

	private ChartSparseDataSource mDataSource;

	private CategoryData[] mCategories;

	private string[] mGroups;

	private DataEntry[] mData;

	ChartSparseDataSource IInternalPieData.InternalDataSource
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

	public PieData()
	{
		throw null;
	}

	public void Update()
	{
		throw null;
	}

	public string GetCategoryName(int index)
	{
		throw null;
	}

	public void OnBeforeSerialize()
	{
		throw null;
	}

	protected void RaisePropertyUpdated()
	{
		throw null;
	}

	public bool HasCategory(string category)
	{
		throw null;
	}

	public void RenameCategory(string prevName, string newName)
	{
		throw null;
	}

	public object StoreCategory(string category)
	{
		throw null;
	}

	public void RestoreCategory(string category, object data)
	{
		throw null;
	}

	public void SetCateogryParams(string category, float radiusScale, float depthScale, float depthOffset)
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

	public void OnAfterDeserialize()
	{
		throw null;
	}

	private void AddGroup(string name)
	{
		throw null;
	}

	public void AddCategory(string name, Material material)
	{
		throw null;
	}

	public void Clear()
	{
		throw null;
	}

	public void AddCategory(string name, ChartDynamicMaterial material, float radiusScale, float depthScale, float depthOffset)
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

	public double GetValue(string category)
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

	public void SlideValue(string category, double slideTo, float timeScale, AnimationCurve curve)
	{
		throw null;
	}

	public void SlideValue(string category, double slideTo, float time)
	{
		throw null;
	}

	public void SetValue(string category, double amount)
	{
		throw null;
	}

	protected override void SetValueInternal(string column, string row, double value)
	{
		throw null;
	}
}
