using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChartAndGraph;

[Serializable]
public class GraphData : ScrollableChartData, IInternalGraphData
{
	[Serializable]
	public class CategoryData : BaseScrollableCategoryData
	{
		private static List<DoubleVector3> mEmpty;

		public bool Enabled;

		public bool IsBezierCurve;

		public int SegmentsPerCurve;

		public List<DoubleVector3> mTmpCurveData;

		public List<DoubleVector3> Data;

		public bool Regenerate;

		public bool AllowNonFunctions;

		public ChartItemEffect LineHoverPrefab;

		public ChartItemEffect PointHoverPrefab;

		public Material LineMaterial;

		public MaterialTiling LineTiling;

		public double LineThickness;

		public Material FillMaterial;

		public bool StetchFill;

		public Material PointMaterial;

		public double PointSize;

		public PathGenerator LinePrefab;

		public FillPathGenerator FillPrefab;

		public GameObject DotPrefab;

		public double Depth;

		public List<DoubleVector3> getPoints()
		{
			throw null;
		}

		public void AddInnerCurve(DoubleVector3 p1, DoubleVector3 c1, DoubleVector3 c2, DoubleVector3 p2)
		{
			throw null;
		}

		public object Store()
		{
			throw null;
		}

		public void Restore(object store)
		{
			throw null;
		}

		public CategoryData()
		{
			throw null;
		}

		static CategoryData()
		{
			throw null;
		}
	}

	private class VectorComparer : IComparer<DoubleVector3>
	{
		public int Compare(DoubleVector3 x, DoubleVector3 y)
		{
			throw null;
		}

		public VectorComparer()
		{
			throw null;
		}
	}

	[Serializable]
	private class SerializedCategory
	{
		public string Name;

		public bool IsBezierCurve;

		public int SegmentsPerCurve;

		public double Depth;

		public DoubleVector3[] data;

		public double? MaxX;

		public double? MaxY;

		public double? MinX;

		public double? MinY;

		public double? MaxRadius;

		public ChartItemEffect LineHoverPrefab;

		public ChartItemEffect PointHoverPrefab;

		public PathGenerator LinePrefab;

		public Material Material;

		public MaterialTiling LineTiling;

		public FillPathGenerator FillPrefab;

		public Material InnerFill;

		public double LineThickness;

		public bool StetchFill;

		public GameObject DotPrefab;

		public Material PointMaterial;

		public double PointSize;

		public int ViewOrder;

		public bool AllowNonFunctionsBeta;

		public SerializedCategory()
		{
			throw null;
		}
	}

	private class Slider : BaseSlider
	{
		public string category;

		public int from;

		public DoubleVector3 To;

		public DoubleVector3 current;

		public int index;

		private GraphData mParent;

		public override string Category
		{
			get
			{
				throw null;
			}
		}

		public override DoubleVector2 Max
		{
			get
			{
				throw null;
			}
		}

		public override int MinIndex
		{
			get
			{
				throw null;
			}
		}

		public override DoubleVector2 Min
		{
			get
			{
				throw null;
			}
		}

		public Slider(GraphData parent)
		{
			throw null;
		}

		public override bool Update()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<BaseScrollableCategoryData, bool> _003C_003E9__20_0;

		public static Func<BaseScrollableCategoryData, int> _003C_003E9__20_1;

		public static Func<KeyValuePair<string, BaseScrollableCategoryData>, KeyValuePair<string, CategoryData>> _003C_003E9__63_1;

		public static Func<SerializedCategory, int> _003C_003E9__63_0;

		public static Func<BaseScrollableCategoryData, CategoryData> _003C_003E9__72_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal bool _003CStoreAllCategoriesinOrder_003Eb__20_0(BaseScrollableCategoryData x)
		{
			throw null;
		}

		internal int _003CStoreAllCategoriesinOrder_003Eb__20_1(BaseScrollableCategoryData x)
		{
			throw null;
		}

		internal KeyValuePair<string, CategoryData> _003COnBeforeSerialize_003Eb__63_1(KeyValuePair<string, BaseScrollableCategoryData> x)
		{
			throw null;
		}

		internal int _003COnBeforeSerialize_003Eb__63_0(SerializedCategory x)
		{
			throw null;
		}

		internal CategoryData _003CChartAndGraph_002EIInternalGraphData_002Eget_Categories_003Eb__72_0(BaseScrollableCategoryData x)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass25_0
	{
		public string category;

		public _003C_003Ec__DisplayClass25_0()
		{
			throw null;
		}

		internal bool _003CRemoveCategory_003Eb__0(BaseSlider x)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass30_0
	{
		public string category;

		public _003C_003Ec__DisplayClass30_0()
		{
			throw null;
		}

		internal bool _003CClearCategory_003Eb__0(BaseSlider x)
		{
			throw null;
		}
	}

	private List<DoubleVector3> mTmpDriv;

	private VectorComparer mComparer;

	private SerializedCategory[] mSerializedData;

	int IInternalGraphData.TotalCategories
	{
		get
		{
			throw null;
		}
	}

	IEnumerable<CategoryData> IInternalGraphData.Categories
	{
		get
		{
			throw null;
		}
	}

	event Action<int, string> IInternalGraphData.InternalRealTimeDataChanged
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

	event EventHandler IInternalGraphData.InternalDataChanged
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

	public void ClearAndMakeBezierCurve(string category)
	{
		throw null;
	}

	public void ClearAndMakeLinear(string category)
	{
		throw null;
	}

	public void RenameCategory(string prevName, string newName)
	{
		throw null;
	}

	public void AddCategory(string category, Material lineMaterial, double lineThickness, MaterialTiling lineTiling, Material innerFill, bool strechFill, Material pointMaterial, double pointSize)
	{
		throw null;
	}

	public void SetCategoryEnabled(string category, bool enabled)
	{
		throw null;
	}

	public object StoreCategory(string category)
	{
		throw null;
	}

	public void RestoreCategory(string category, object store)
	{
		throw null;
	}

	public object[] StoreAllCategoriesinOrder()
	{
		throw null;
	}

	public void ClearAndSetAllowNonFunctions(string category, bool AllowNonFunctions)
	{
		throw null;
	}

	public void Set2DCategoryPrefabs(string category, ChartItemEffect lineHover, ChartItemEffect pointHover)
	{
		throw null;
	}

	public void AddCategory3DGraph(string category, PathGenerator linePrefab, Material lineMaterial, double lineThickness, MaterialTiling lineTiling, FillPathGenerator fillPrefab, Material innerFill, bool strechFill, GameObject pointPrefab, Material pointMaterial, double pointSize, double depth, bool isCurve, int segmentsPerCurve)
	{
		throw null;
	}

	public void SetCategoryLine(string category, Material lineMaterial, double lineThickness, MaterialTiling lineTiling)
	{
		throw null;
	}

	public bool RemoveCategory(string category)
	{
		throw null;
	}

	public void SetCategoryPoint(string category, Material pointMaterial, double pointSize)
	{
		throw null;
	}

	public void Set3DCategoryPrefabs(string category, PathGenerator linePrefab, FillPathGenerator fillPrefab, GameObject dotPrefab)
	{
		throw null;
	}

	public void Set3DCategoryDepth(string category, double depth)
	{
		throw null;
	}

	public void SetCategoryFill(string category, Material fillMaterial, bool strechFill)
	{
		throw null;
	}

	public void ClearCategory(string category)
	{
		throw null;
	}

	public void AddPointToCategory(string category, DateTime x, DateTime y, double pointSize = -1.0)
	{
		throw null;
	}

	public bool GetLastPoint(string category, out DoubleVector3 point)
	{
		throw null;
	}

	public DoubleVector3 GetPoint(string category, int index)
	{
		throw null;
	}

	public static void AddPointToCategoryWithLabel(GraphChartBase chart, string category, DateTime x, double y, double pointSize = -1.0, string xLabel = null, string yLabel = null)
	{
		throw null;
	}

	public static void AddPointToCategoryWithLabel(GraphChartBase chart, string category, double x, DateTime y, double pointSize = -1.0, string xLabel = null, string yLabel = null)
	{
		throw null;
	}

	public static void AddPointToCategoryWithLabel(GraphChartBase chart, string category, DateTime x, DateTime y, double pointSize = -1.0, string xLabel = null, string yLabel = null)
	{
		throw null;
	}

	public static void AddPointToCategoryWithLabelRealtime(GraphChartBase chart, string category, DateTime x, double y, double slideTime = 0.0, double pointSize = -1.0, string xLabel = null, string yLabel = null)
	{
		throw null;
	}

	public static void AddPointToCategoryWithLabelRealtime(GraphChartBase chart, string category, double x, DateTime y, double slideTime = 0.0, double pointSize = -1.0, string xLabel = null, string yLabel = null)
	{
		throw null;
	}

	public static void AddPointToCategoryWithLabelRealtime(GraphChartBase chart, string category, DateTime x, DateTime y, double slideTime = 0.0, double pointSize = -1.0, string xLabel = null, string yLabel = null)
	{
		throw null;
	}

	public static void AddPointToCategoryWithLabelRealtime(GraphChartBase chart, string category, double x, double y, double slideTime = 0.0, double pointSize = -1.0, string xLabel = null, string yLabel = null)
	{
		throw null;
	}

	public static void AddPointToCategoryWithLabel(GraphChartBase chart, string category, double x, double y, double pointSize = -1.0, string xLabel = null, string yLabel = null)
	{
		throw null;
	}

	public void AddPointToCategory(string category, DateTime x, double y, double pointSize = -1.0)
	{
		throw null;
	}

	public void AddPointToCategory(string category, double x, DateTime y, double pointSize = -1.0)
	{
		throw null;
	}

	public void AddPointToCategoryRealtime(string category, DateTime x, DateTime y, double slideTime = 0.0, double pointSize = -1.0)
	{
		throw null;
	}

	public void AddPointToCategoryRealtime(string category, DateTime x, double y, double slideTime = 0.0, double pointSize = -1.0)
	{
		throw null;
	}

	public void AddPointToCategoryRealtime(string category, double x, DateTime y, double slideTime = 0.0, double pointSize = -1.0)
	{
		throw null;
	}

	public void AddPointToCategoryRealtime(string category, double x, double y, double slideTime = 0.0, double pointSize = -1.0)
	{
		throw null;
	}

	public void SetCurveInitialPoint(string category, DateTime x, double y, double pointSize = -1.0)
	{
		throw null;
	}

	public void SetCurveInitialPoint(string category, DateTime x, DateTime y, double pointSize = -1.0)
	{
		throw null;
	}

	public void SetCurveInitialPoint(string category, double x, DateTime y, double pointSize = -1.0)
	{
		throw null;
	}

	public void SetCurveInitialPoint(string category, double x, double y, double pointSize = -1.0)
	{
		throw null;
	}

	private double min3(double a, double b, double c)
	{
		throw null;
	}

	private double max3(double a, double b, double c)
	{
		throw null;
	}

	private DoubleVector2 max3(DoubleVector2 a, DoubleVector2 b, DoubleVector2 c)
	{
		throw null;
	}

	private DoubleVector2 min3(DoubleVector2 a, DoubleVector2 b, DoubleVector2 c)
	{
		throw null;
	}

	public void MakeCurveCategorySmooth(string category)
	{
		throw null;
	}

	public void AddLinearCurveToCategory(string category, DoubleVector2 toPoint, double pointSize = -1.0)
	{
		throw null;
	}

	public void AddCurveToCategory(string category, DoubleVector2 controlPointA, DoubleVector2 controlPointB, DoubleVector2 toPoint, double pointSize = -1.0)
	{
		throw null;
	}

	public void AddPointToCategory(string category, double x, double y, double pointSize = -1.0)
	{
		throw null;
	}

	double IInternalGraphData.GetMaxValue(int axis, bool dataValue)
	{
		throw null;
	}

	double IInternalGraphData.GetMinValue(int axis, bool dataValue)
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

	public override BaseScrollableCategoryData GetDefaultCategory()
	{
		throw null;
	}

	public GraphData()
	{
		throw null;
	}
}
