using System;
using ChartAndGraph.DataSource;
using UnityEngine;

namespace ChartAndGraph;

[Serializable]
public class RadarChartData : AbstractChartData, IInternalRadarData, IChartData
{
	[Serializable]
	internal class CategoryData
	{
		public string Name;

		public float Seperation;

		public float Curve;

		public Material FillMaterial;

		public int FillSmoothing;

		public PathGenerator LinePrefab;

		public ChartItemEffect LineHover;

		public float LineThickness;

		public Material LineMaterial;

		public GameObject PointPrefab;

		public ChartItemEffect PointHover;

		public float PointSize;

		public Material PointMaterial;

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

		public static Func<ChartDataRow, string> _003C_003E9__43_0;

		public static Func<ChartDataColumn, string> _003C_003E9__44_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal string _003CClearGroups_003Eb__43_0(ChartDataRow x)
		{
			throw null;
		}

		internal string _003CClearCategories_003Eb__44_0(ChartDataColumn x)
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

	ChartSparseDataSource IInternalRadarData.InternalDataSource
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

	private event EventHandler DataChanged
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

	event EventHandler IInternalRadarData.InternalDataChanged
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

	private void RaiseDataChanged()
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

	public void Update()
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

	public bool HasGroup(string groupName)
	{
		throw null;
	}

	public double GetMaxValue()
	{
		throw null;
	}

	public bool HasCategory(string category)
	{
		throw null;
	}

	public string GetCategoryName(int index)
	{
		throw null;
	}

	public int GetGroupIndex(string name)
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

	private void AddCategory(string name, CategoryData data)
	{
		throw null;
	}

	public void ClearGroups()
	{
		throw null;
	}

	public void ClearCategories()
	{
		throw null;
	}

	public void AddCategory(string name, PathGenerator linePrefab, Material lineMaterial, float lineThickness, GameObject pointPrefab, Material pointMaterial, float pointSize, Material fillMaterial)
	{
		throw null;
	}

	public void Add3DCategory(string name, PathGenerator linePrefab, Material lineMaterial, float lineThickness, GameObject pointPrefab, Material pointMaterial, float pointSize, Material fillMaterial, int fillSmoothing, float curve, float seperation)
	{
		throw null;
	}

	public void SetCategoryHover(string category, ChartItemEffect lineHover, ChartItemEffect pointHover)
	{
		throw null;
	}

	public void Set3DCategoryOrientation(string category, float seperation, float curve)
	{
		throw null;
	}

	public void Set3DCategoryFill(string category, Material fillMaterial, int fillSmoothing)
	{
		throw null;
	}

	public void SetCategoryFill(string category, Material fillMaterial)
	{
		throw null;
	}

	public void SetCategoryLine(string category, Material lineMaterial, float lineThickness)
	{
		throw null;
	}

	public void Set3DCategoryLine(string category, PathGenerator linePrefab, Material lineMaterial, float lineThickness)
	{
		throw null;
	}

	public void Set3DCategoryPoint(string category, GameObject prefab, Material pointMaterial, float pointSize)
	{
		throw null;
	}

	public void SetCategoryPoint(string category, Material pointMaterial, float pointSize)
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

	private void SlideValue(string category, string group, double slideTo, float totalTime, AnimationCurve curve)
	{
		throw null;
	}

	private void SlideValue(string category, string group, double slideTo, float time)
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

	CategoryData IInternalRadarData.getCategoryData(int i)
	{
		throw null;
	}

	public RadarChartData()
	{
		throw null;
	}
}
