using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Events;

namespace ChartAndGraph;

public abstract class CandleChart : ScrollableAxisChart
{
	[Serializable]
	public class CandleEvent : UnityEvent<CandleEventArgs>
	{
		public CandleEvent()
		{
			throw null;
		}
	}

	public enum CandleThicknessMode
	{
		Fill,
		Constant,
		Proportional
	}

	public class CandleEventArgs
	{
		private int mType;

		private Rect _003CSelectionRect_003Ek__BackingField;

		private Vector3 _003CPosition_003Ek__BackingField;

		private int _003CIndex_003Ek__BackingField;

		private CandleChartData.CandleValue _003CCandleValue_003Ek__BackingField;

		private string _003CCategory_003Ek__BackingField;

		public bool IsHighEvent
		{
			get
			{
				throw null;
			}
		}

		public bool IsLowEvent
		{
			get
			{
				throw null;
			}
		}

		public bool IsBodyEvent
		{
			get
			{
				throw null;
			}
		}

		public Rect SelectionRect
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public Vector3 Position
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public int Index
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public CandleChartData.CandleValue CandleValue
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public string Category
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public CandleEventArgs(int index, int type, Rect selectionRect, Vector3 position, CandleChartData.CandleValue value, string category)
		{
			throw null;
		}
	}

	protected float heightRatio;

	protected float widthRatio;

	public CandleEvent CandleClicked;

	public CandleEvent CandleHovered;

	public UnityEvent NonHovered;

	protected CandleThicknessMode thicknessMode;

	protected float thicknessConstant;

	private string itemFormat;

	private string bodyFormat;

	private string highFormat;

	private string lowFormat;

	protected CandleChartData Data;

	private StringBuilder mTmpBuilder;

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

	public CandleThicknessMode ThicknessMode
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

	protected override IChartData DataLink
	{
		get
		{
			throw null;
		}
	}

	public float ThicknessConstant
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

	public string ItemFormat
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

	public string BodyFormat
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

	public string HighFormat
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

	public string LowFormat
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

	public CandleChartData DataSource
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

	public void FormatCandleValue(CandleChartData.CandleValue candleVal, int fractionDigits, out string open, out string high, out string low, out string close)
	{
		throw null;
	}

	public void FormatCandleValue(CandleChartData.CandleValue candleVal, int fractionDigits, out string start, out string duration)
	{
		throw null;
	}

	public void FormatCandleValue(CandleChartData.CandleValue candleVal, int fractionDigits, out string open, out string high, out string low, out string close, out string start, out string duration)
	{
		throw null;
	}

	protected override float GetScrollingRange(int axis)
	{
		throw null;
	}

	protected override void Start()
	{
		throw null;
	}

	protected override void OnValidate()
	{
		throw null;
	}

	protected void HookEvents()
	{
		throw null;
	}

	private void CandleChart_InternalRealTimeDataChanged(int index, string str)
	{
		throw null;
	}

	private void CandleChart_InternalDataChanged(object sender, EventArgs e)
	{
		throw null;
	}

	protected override void OnLabelSettingChanged()
	{
		throw null;
	}

	protected override void OnAxisValuesChanged()
	{
		throw null;
	}

	protected override void OnLabelSettingsSet()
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

	private void Deflate(ref double start, ref double duration, double amount)
	{
		throw null;
	}

	private CandleChartData.CandleValue NormalizeCandle(CandleChartData.CandleValue candle, DoubleVector3 min, DoubleVector3 range)
	{
		throw null;
	}

	public CandleChartData.CandleValue InterpolateCandleInRect(CandleChartData.CandleValue candle, Rect viewRect)
	{
		throw null;
	}

	protected string FormatItemWithFormat(string format, string open, string close, string high, string low, string start, string duration)
	{
		throw null;
	}

	public string FormatItem(string open, string close, string high, string low, string start, string duration)
	{
		throw null;
	}

	public string FormatLow(string open, string close, string high, string low, string start, string duration)
	{
		throw null;
	}

	public string FormatHigh(string open, string close, string high, string low, string start, string duration)
	{
		throw null;
	}

	public string FormatBody(string open, string close, string high, string low, string start, string duration)
	{
		throw null;
	}

	protected void FormatItem(StringBuilder builder, string open, string close, string high, string low, string start, string duration)
	{
		throw null;
	}

	protected void FormatItemWithFormat(StringBuilder builder, string format, string open, string close, string high, string low, string start, string duration)
	{
		throw null;
	}

	protected void TransformCandles(IList<CandleChartData.CandleValue> candles, List<CandleChartData.CandleValue> output, Rect viewRect, DoubleVector3 min, DoubleVector3 max)
	{
		throw null;
	}

	protected int ClipCandles(IList<CandleChartData.CandleValue> candles, List<CandleChartData.CandleValue> result)
	{
		throw null;
	}

	protected override void OnNonHoverted()
	{
		throw null;
	}

	protected override void OnItemSelected(object userData)
	{
		throw null;
	}

	protected override void OnItemHoverted(object userData)
	{
		throw null;
	}

	protected CandleChart()
	{
		throw null;
	}
}
