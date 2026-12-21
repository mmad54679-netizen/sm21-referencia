using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace ChartAndGraph;

internal class CanvasCandleChart : CandleChart
{
	private class CategoryObject
	{
		private sealed class _003C_003Ec__DisplayClass17_0
		{
			public CategoryObject _003C_003E4__this;

			public CanvasCandle candle;

			public bool isUp;

			public _003C_003Ec__DisplayClass17_0()
			{
				throw null;
			}

			internal void _003CHookEvents_003Eb__0()
			{
				throw null;
			}

			internal void _003CHookEvents_003Eb__1(int index, int type, object data, Vector2 position)
			{
				throw null;
			}

			internal void _003CHookEvents_003Eb__2(int index, int type, object data, Vector2 position)
			{
				throw null;
			}
		}

		public CanvasChartMesh mItemLabels;

		public CanvasCandle mUp;

		public CanvasCandle mDown;

		public Dictionary<int, string> mCahced;

		public HashSet<CanvasCandle> mOccupiedCandles;

		private CanvasCandleChart mParent;

		public event EventHandlingGraphic.GraphicEvent Hover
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

		public event EventHandlingGraphic.GraphicEvent Click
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

		public event Action Leave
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

		public CategoryObject(CanvasCandleChart parent)
		{
			throw null;
		}

		public void HookEvents()
		{
			throw null;
		}

		private void HookEvents(CanvasCandle candle, bool isUp)
		{
			throw null;
		}

		private void mClick(CanvasCandle candle, int index, int type, object data, Vector2 position)
		{
			throw null;
		}

		private void mHover(CanvasCandle candle, int index, int type, object data, Vector2 position)
		{
			throw null;
		}

		private void mLeave(CanvasCandle candle)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass29_0
	{
		public string catName;

		public CanvasCandleChart _003C_003E4__this;

		public _003C_003Ec__DisplayClass29_0()
		{
			throw null;
		}

		internal void _003CInternalGenerateChart_003Eb__0(int idx, int t, object d, Vector2 pos)
		{
			throw null;
		}

		internal void _003CInternalGenerateChart_003Eb__1(int idx, int t, object d, Vector2 pos)
		{
			throw null;
		}

		internal void _003CInternalGenerateChart_003Eb__2()
		{
			throw null;
		}
	}

	private List<CandleChartData.CandleValue> mClipped;

	private List<CandleChartData.CandleValue> mTransformed;

	private List<CandleChartData.CandleValue> mCurrentSeries;

	private int mTmpCurrentIndex;

	private List<int> mUpToIndex;

	private List<int> mDownToIndex;

	private Dictionary<string, CategoryObject> mCategoryObjects;

	private StringBuilder mRealtimeStringBuilder;

	private HashSet<string> mOccupiedCateogies;

	private List<int> mTmpToRemove;

	private bool SupressRealtimeGeneration;

	protected override float TotalDepthLink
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

	public override bool IsCanvas
	{
		get
		{
			throw null;
		}
	}

	protected override FitType FitAspectCanvas
	{
		get
		{
			throw null;
		}
	}

	private CanvasCandle CreateDataObject(CandleChartData.CategoryData data, GameObject rectMask)
	{
		throw null;
	}

	protected override double GetCategoryDepth(string category)
	{
		throw null;
	}

	public override void GenerateRealtime()
	{
		throw null;
	}

	protected override void ClearChart()
	{
		throw null;
	}

	private void GenerateItemLabels(bool realTime, CategoryObject categoryObj, CandleChartData.CategoryData data, Rect viewRect, int refrenceIndex, bool edit)
	{
		throw null;
	}

	private bool UpPredicate(CandleChartData.CandleValue x)
	{
		throw null;
	}

	private bool DownPredicate(CandleChartData.CandleValue x)
	{
		throw null;
	}

	private void FillCurrentSeries(bool isUp, int refrenceIndex)
	{
		throw null;
	}

	private int MapIndex(int index, bool isUp)
	{
		throw null;
	}

	public override void InternalGenerateChart()
	{
		throw null;
	}

	private void Category_Hover(string category, int index, int type, object data, Vector2 position)
	{
		throw null;
	}

	private void Category_Click(string category, int index, int type, object data, Vector2 position)
	{
		throw null;
	}

	private void Category_Leave(string cat)
	{
		throw null;
	}

	protected override void OnItemHoverted(object userData)
	{
		throw null;
	}

	protected override void OnItemSelected(object userData)
	{
		throw null;
	}

	protected override void OnItemLeave(object userData, string type)
	{
		throw null;
	}

	internal override void SetAsMixedSeries()
	{
		throw null;
	}

	public CanvasCandleChart()
	{
		throw null;
	}

	private bool _003COnItemLeave_003Eb__35_0(string x)
	{
		throw null;
	}
}
