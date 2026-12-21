using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChartAndGraph;

[Serializable]
public class CandleChartData : ScrollableChartData, IInternalCandleData
{
	[Serializable]
	public struct CandleValue
	{
		public double Open;

		public double High;

		public double Low;

		public double Close;

		public double Start;

		public double Duration;

		public bool isUp
		{
			get
			{
				throw null;
			}
		}

		public double End
		{
			get
			{
				throw null;
			}
		}

		public DoubleVector2 MidPoint
		{
			get
			{
				throw null;
			}
		}

		public double Max
		{
			get
			{
				throw null;
			}
		}

		public double LowBound
		{
			get
			{
				throw null;
			}
		}

		public double HighBound
		{
			get
			{
				throw null;
			}
		}

		public double Min
		{
			get
			{
				throw null;
			}
		}

		public CandleValue(double open, double high, double low, double close, DateTime start, TimeSpan duration)
		{
			throw null;
		}

		public CandleValue(double open, double high, double low, double close, double start, double duration)
		{
			throw null;
		}
	}

	[Serializable]
	public class CandleSettings
	{
		public double LineThickness;

		public double CandleThicknessMultiplier;

		public double OutlineThickness;

		public ChartItemEffect CandleHoverPrefab;

		public Material Outline;

		public Material Line;

		public Material Fill;

		public GameObject CandlePrefab;

		public CandleSettings()
		{
			throw null;
		}
	}

	[Serializable]
	public class CategoryData : BaseScrollableCategoryData
	{
		public List<CandleValue> Data;

		public CandleSettings UpCandle;

		public CandleSettings DownCandle;

		public double Depth;

		public CategoryData()
		{
			throw null;
		}
	}

	private class CandleComparer : IComparer<CandleValue>
	{
		public int Compare(CandleValue x, CandleValue y)
		{
			throw null;
		}

		public CandleComparer()
		{
			throw null;
		}
	}

	[Serializable]
	private class SerializedCategory
	{
		public string Name;

		public CandleValue[] Data;

		public double? MaxX;

		public double? MaxY;

		public double? MinX;

		public double? MinY;

		public CandleSettings UpCandle;

		public CandleSettings DownCandle;

		public double Depth;

		public SerializedCategory()
		{
			throw null;
		}
	}

	private class Slider : BaseSlider
	{
		public string category;

		public double from;

		public int index;

		public double to;

		public double current;

		public double y;

		private CandleChartData mParent;

		public override DoubleVector2 Max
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

		public override string Category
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

		public Slider(CandleChartData parent)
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

		public static Func<KeyValuePair<string, BaseScrollableCategoryData>, KeyValuePair<string, CategoryData>> _003C_003E9__29_0;

		public static Func<BaseScrollableCategoryData, CategoryData> _003C_003E9__41_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal KeyValuePair<string, CategoryData> _003COnBeforeSerialize_003Eb__29_0(KeyValuePair<string, BaseScrollableCategoryData> x)
		{
			throw null;
		}

		internal CategoryData _003CChartAndGraph_002EIInternalCandleData_002Eget_Categories_003Eb__41_0(BaseScrollableCategoryData x)
		{
			throw null;
		}
	}

	private CandleComparer mComparer;

	private SerializedCategory[] mSerializedData;

	int IInternalCandleData.TotalCategories
	{
		get
		{
			throw null;
		}
	}

	IEnumerable<CategoryData> IInternalCandleData.Categories
	{
		get
		{
			throw null;
		}
	}

	event EventHandler IInternalCandleData.InternalDataChanged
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

	event Action<int, string> IInternalCandleData.InternalRealTimeDataChanged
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

	public void RenameCategory(string prevName, string newName)
	{
		throw null;
	}

	public void AddCategory(string category, CandleSettings up, CandleSettings down, double depth)
	{
		throw null;
	}

	public void AddCategory3DCandle(string category, CandleSettings up, CandleSettings down, double depth)
	{
		throw null;
	}

	public bool RemoveCategory(string category)
	{
		throw null;
	}

	public void SetDownCandle(string category, CandleSettings down)
	{
		throw null;
	}

	public void SetUpCandle(string category, CandleSettings up)
	{
		throw null;
	}

	public void Set3DCategoryDepth(string category, double depth)
	{
		throw null;
	}

	public void ClearCategory(string category)
	{
		throw null;
	}

	public int GetCandleCount(string category)
	{
		throw null;
	}

	public CandleValue GetCandle(string category, int index)
	{
		throw null;
	}

	public int GetTotalCandlesInCategory(string category)
	{
		throw null;
	}

	public void ModifyCandleInCategory(string category, int candleIndex, double open, double high, double low, double close)
	{
		throw null;
	}

	public void RemoveCandleInCategory(string category, int candleIndex)
	{
		throw null;
	}

	public void ModifyLastCandleInCategory(string category, double open, double high, double low, double close)
	{
		throw null;
	}

	public void AddCandleToCategory(string category, CandleValue candle, float autoScrollSlideTime = 0f)
	{
		throw null;
	}

	double IInternalCandleData.GetMaxValue(int axis, bool dataValue)
	{
		throw null;
	}

	double IInternalCandleData.GetMinValue(int axis, bool dataValue)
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

	public override BaseScrollableCategoryData GetDefaultCategory()
	{
		throw null;
	}

	protected override void InnerClearCategory(string category)
	{
		throw null;
	}

	protected override void AppendDatum(string category, MixedSeriesGenericValue value)
	{
		throw null;
	}

	protected override void AppendDatum(string category, IList<MixedSeriesGenericValue> value)
	{
		throw null;
	}

	protected override bool AddCategory(string category, BaseScrollableCategoryData data)
	{
		throw null;
	}

	public CandleChartData()
	{
		throw null;
	}
}
