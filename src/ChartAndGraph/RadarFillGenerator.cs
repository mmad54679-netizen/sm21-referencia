using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ChartAndGraph;

internal class RadarFillGenerator : MonoBehaviour
{
	private sealed class _003CgetVerices_003Ed__9 : IEnumerable<UIVertex>, IEnumerable, IEnumerator<UIVertex>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private UIVertex _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public RadarFillGenerator _003C_003E4__this;

		private UIVertex _003Corigin_003E5__2;

		private int _003Ci_003E5__3;

		private UIVertex _003Ccurrent_003E5__4;

		private int _003Cj_003E5__5;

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

		public _003CgetVerices_003Ed__9(int _003C_003E1__state)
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

	public int Smoothing;

	private Mesh mCleanMesh;

	private MeshFilter mFilter;

	private Vector3[] mPath;

	private Rect mPathRect;

	private float mCurve;

	private bool EnsureMeshFilter()
	{
		throw null;
	}

	private Vector2 InterpolateInViewRect(Vector3 position)
	{
		throw null;
	}

	private Vector3 curve(Vector3 origin, Vector3 end, float t)
	{
		throw null;
	}

	private IEnumerable<UIVertex> getVerices()
	{
		throw null;
	}

	public void Generate(Vector3[] path, float radius, float curve)
	{
		throw null;
	}

	public void Clear()
	{
		throw null;
	}

	private void OnDestroy()
	{
		throw null;
	}

	public RadarFillGenerator()
	{
		throw null;
	}
}
