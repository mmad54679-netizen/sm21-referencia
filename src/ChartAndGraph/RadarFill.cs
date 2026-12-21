using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ChartAndGraph;

public class RadarFill : MaskableGraphic
{
	private sealed class _003CgetVerices_003Ed__11 : IEnumerable<UIVertex>, IEnumerable, IEnumerator<UIVertex>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private UIVertex _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public RadarFill _003C_003E4__this;

		private UIVertex _003Corigin_003E5__2;

		private int _003Ci_003E5__3;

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

		public _003CgetVerices_003Ed__11(int _003C_003E1__state)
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

	private Material mCachedMaterial;

	private Vector3[] mPath;

	private Rect mPathRect;

	public override Material material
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

	public RadarFill()
	{
		throw null;
	}

	internal void SetPath(Vector3[] path, float radius)
	{
		throw null;
	}

	protected override void UpdateMaterial()
	{
		throw null;
	}

	protected override void OnDisable()
	{
		throw null;
	}

	private Vector2 InterpolateInViewRect(Vector3 position)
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
}
