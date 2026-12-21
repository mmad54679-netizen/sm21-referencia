using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChartAndGraph;

internal class CanvasCandle : MonoBehaviour, ICandleCreator
{
	private sealed class _003C_003Ec__DisplayClass15_0
	{
		public CanvasCandle _003C_003E4__this;

		public CanvasCandleGraphic graphic;

		public _003C_003Ec__DisplayClass15_0()
		{
			throw null;
		}

		internal void _003CHookEventsForGraphic_003Eb__0(int index, int type, object data, Vector2 position)
		{
			throw null;
		}

		internal void _003CHookEventsForGraphic_003Eb__1(int index, int type, object data, Vector2 position)
		{
			throw null;
		}

		internal void _003CHookEventsForGraphic_003Eb__2()
		{
			throw null;
		}
	}

	private List<CandleChartData.CandleValue> mEmptyCandle;

	private HashSet<CanvasCandleGraphic> mOccupied;

	private CanvasCandleGraphic mCandle;

	private CanvasCandleGraphic mLine;

	private CanvasCandleGraphic mOutline;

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

	private CanvasCandleGraphic CreateCandleGraphic()
	{
		throw null;
	}

	private void HookEventsForGraphic(CanvasCandleGraphic graphic)
	{
		throw null;
	}

	public void Clear()
	{
		throw null;
	}

	public void SetRefrenceIndex(int index)
	{
		throw null;
	}

	public void Generate(CandleChart parent, Rect viewRect, IList<CandleChartData.CandleValue> value, CandleChartData.CandleSettings settings)
	{
		throw null;
	}

	private void Candle_Leave(CanvasCandleGraphic graphic)
	{
		throw null;
	}

	private void Candle_Click(CanvasCandleGraphic graphic, int index, int type, object data, Vector2 position)
	{
		throw null;
	}

	private void Candle_Hover(CanvasCandleGraphic graphic, int index, int type, object data, Vector2 position)
	{
		throw null;
	}

	public CanvasCandle()
	{
		throw null;
	}
}
