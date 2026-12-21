using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ChartAndGraph;

public class CanvasLinesHover : MaskableGraphic
{
	private sealed class _003CgetVerices_003Ed__3 : IEnumerable<UIVertex>, IEnumerable, IEnumerator<UIVertex>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private UIVertex _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public CanvasLinesHover _003C_003E4__this;

		private UIVertex _003Cv_003E5__2;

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

		public _003CgetVerices_003Ed__3(int _003C_003E1__state)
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

	private float mHalfThickness;

	private UIVertex[] mTmpVerts;

	public void Init(float thickness)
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

	public CanvasLinesHover()
	{
		throw null;
	}
}
