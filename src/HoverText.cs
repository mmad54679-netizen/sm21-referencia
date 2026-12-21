using System;
using System.Collections;
using System.Collections.Generic;
using ChartAndGraph;
using UnityEngine;
using UnityEngine.UI;

public class HoverText : MonoBehaviour
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Predicate<CharItemEffectController> _003C_003E9__10_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal bool _003CUpdate_003Eb__10_0(CharItemEffectController x)
		{
			throw null;
		}
	}

	private sealed class _003CSelectText_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Text text;

		object IEnumerator<object>.Current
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

		public _003CSelectText_003Ed__11(int _003C_003E1__state)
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
	}

	public Text TextPrefab;

	public int FontSize;

	public Vector3 TextOffset;

	private int fractionDigits;

	private AnyChart mChart;

	private List<Text> mItems;

	private List<CharItemEffectController> mRemoved;

	private void Start()
	{
		throw null;
	}

	private void NonHover()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	private IEnumerator SelectText(Text text)
	{
		throw null;
	}

	private void RemoveText(Text text)
	{
		throw null;
	}

	private void PopText(string data, Vector3 position, bool worldPositionStays)
	{
		throw null;
	}

	private void BarHover(BarChart.BarEventArgs args)
	{
		throw null;
	}

	private void GraphHover(GraphChartBase.GraphEventArgs args)
	{
		throw null;
	}

	public HoverText()
	{
		throw null;
	}
}
