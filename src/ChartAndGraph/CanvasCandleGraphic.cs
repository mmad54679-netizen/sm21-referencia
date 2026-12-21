using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ChartAndGraph;

internal class CanvasCandleGraphic : EventHandlingGraphic
{
	private sealed class _003CgetOutline_003Ed__19 : IEnumerable<UIVertex>, IEnumerable, IEnumerator<UIVertex>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private UIVertex _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public CanvasCandleGraphic _003C_003E4__this;

		private UIVertex _003Cv_003E5__2;

		private float _003CoutlineThickness_003E5__3;

		private int _003Ci_003E5__4;

		private CandleChartData.CandleValue _003Ccandle_003E5__5;

		private float _003Cmax_003E5__6;

		private float _003Cmin_003E5__7;

		private float _003Cmid_003E5__8;

		private float _003Cthickness_003E5__9;

		UIVertex IEnumerator<UIVertex>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003CgetOutline_003Ed__19(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw null;
		}

		IEnumerator<UIVertex> IEnumerable<UIVertex>.GetEnumerator()
		{
			throw null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			throw null;
		}
	}

	private sealed class _003CgetCandle_003Ed__20 : IEnumerable<UIVertex>, IEnumerable, IEnumerator<UIVertex>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private UIVertex _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public CanvasCandleGraphic _003C_003E4__this;

		private UIVertex _003Cv_003E5__2;

		private int _003Ci_003E5__3;

		private float _003Cmax_003E5__4;

		private float _003Cmin_003E5__5;

		private float _003Cmid_003E5__6;

		private float _003Cthickness_003E5__7;

		UIVertex IEnumerator<UIVertex>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003CgetCandle_003Ed__20(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw null;
		}

		IEnumerator<UIVertex> IEnumerable<UIVertex>.GetEnumerator()
		{
			throw null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			throw null;
		}
	}

	private sealed class _003CgetLine_003Ed__21 : IEnumerable<UIVertex>, IEnumerable, IEnumerator<UIVertex>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private UIVertex _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public CanvasCandleGraphic _003C_003E4__this;

		private UIVertex _003Cv_003E5__2;

		private int _003Ci_003E5__3;

		private CandleChartData.CandleValue _003Ccandle_003E5__4;

		private float _003Cmax_003E5__5;

		private float _003Cmin_003E5__6;

		private float _003Cmid_003E5__7;

		UIVertex IEnumerator<UIVertex>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003CgetLine_003Ed__21(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw null;
		}

		IEnumerator<UIVertex> IEnumerable<UIVertex>.GetEnumerator()
		{
			throw null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			throw null;
		}
	}

	private CandleChartData.CandleSettings mCandleSettings;

	private List<CandleChartData.CandleValue> mCandles;

	private int mPart;

	private UIVertex[] mTmpVerts;

	private Vector2 mMin;

	private Vector2 mMax;

	protected override Vector2 Min
	{
		get
		{
			throw null;
		}
	}

	protected override Vector2 Max
	{
		get
		{
			throw null;
		}
	}

	protected override float MouseInThreshold
	{
		get
		{
			throw null;
		}
	}

	protected Rect RectFromIndex(int index, int type, Rect Default)
	{
		throw null;
	}

	protected override void SetUpHoverObject(ChartItemEffect hover, int index, int type, object selectionData)
	{
		throw null;
	}

	protected void PickLine(Vector3 mouse, out int pickedIndex, out int pickedType, out object selectionData)
	{
		throw null;
	}

	protected void PickBody(Vector3 mouse, out int pickedIndex, out int pickedType, out object selectionData)
	{
		throw null;
	}

	protected override void Pick(Vector3 mouse, out int pickedIndex, out int pickedType, out object selectionData)
	{
		throw null;
	}

	public void ClearCandles()
	{
		throw null;
	}

	public void SetCandle(int part, IList<CandleChartData.CandleValue> candles, CandleChartData.CandleSettings settings)
	{
		throw null;
	}

	private IEnumerable<UIVertex> getOutline()
	{
		throw null;
	}

	private IEnumerable<UIVertex> getCandle()
	{
		throw null;
	}

	private IEnumerable<UIVertex> getLine()
	{
		throw null;
	}

	private IEnumerable<UIVertex> getVerices()
	{
		throw null;
	}

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		throw null;
	}

	public CanvasCandleGraphic()
	{
		throw null;
	}
}
