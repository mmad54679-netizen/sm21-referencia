using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ChartAndGraph;

public class CanvasLines : EventHandlingGraphic
{
	internal struct Line
	{
		private bool _003CDegenerated_003Ek__BackingField;

		private Vector3 _003CP1_003Ek__BackingField;

		private Vector3 _003CP2_003Ek__BackingField;

		private Vector3 _003CP3_003Ek__BackingField;

		private Vector3 _003CP4_003Ek__BackingField;

		private Vector3 _003CFrom_003Ek__BackingField;

		private Vector3 _003CTo_003Ek__BackingField;

		private Vector3 _003CDir_003Ek__BackingField;

		private float _003CMag_003Ek__BackingField;

		private Vector3 _003CNormal_003Ek__BackingField;

		public bool Degenerated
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

		public Vector3 P1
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

		public Vector3 P2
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

		public Vector3 P3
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

		public Vector3 P4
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

		public Vector3 From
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

		public Vector3 To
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

		public Vector3 Dir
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

		public float Mag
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

		public Vector3 Normal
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

		public Line(Vector3 from, Vector3 to, float halfThickness, bool hasNext, bool hasPrev)
		{
			throw null;
		}
	}

	internal class LineSegement
	{
		[Serializable]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9;

			public static Func<Vector3, Vector4> _003C_003E9__1_0;

			static _003C_003Ec()
			{
				throw null;
			}

			public _003C_003Ec()
			{
				throw null;
			}

			internal Vector4 _003C_002Ector_003Eb__1_0(Vector3 x)
			{
				throw null;
			}
		}

		private List<Vector4> mLines;

		public int PointCount
		{
			get
			{
				throw null;
			}
		}

		public int LineCount
		{
			get
			{
				throw null;
			}
		}

		public LineSegement(IList<Vector3> lines)
		{
			throw null;
		}

		public LineSegement(IList<Vector4> lines)
		{
			throw null;
		}

		public void ModifiyLines(List<Vector4> v)
		{
			throw null;
		}

		public Vector4 getPoint(int index)
		{
			throw null;
		}

		public void GetLine(int index, out Vector3 from, out Vector3 to)
		{
			throw null;
		}

		public Line GetLine(int index, float halfThickness, bool hasPrev, bool hasNext)
		{
			throw null;
		}

		public double GetLineMag(int index)
		{
			throw null;
		}
	}

	private sealed class _003CgetDotVeritces_003Ed__46 : IEnumerable<UIVertex>, IEnumerable, IEnumerator<UIVertex>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private UIVertex _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public CanvasLines _003C_003E4__this;

		private float _003Cz_003E5__2;

		private int _003Ci_003E5__3;

		private LineSegement _003Cseg_003E5__4;

		private int _003Ctotal_003E5__5;

		private int _003Cj_003E5__6;

		private UIVertex _003Cv2_003E5__7;

		private UIVertex _003Cv3_003E5__8;

		private UIVertex _003Cv4_003E5__9;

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

		public _003CgetDotVeritces_003Ed__46(int _003C_003E1__state)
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

	private sealed class _003CgetFillVeritces_003Ed__48 : IEnumerable<UIVertex>, IEnumerable, IEnumerator<UIVertex>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private UIVertex _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public CanvasLines _003C_003E4__this;

		private float _003Cz_003E5__2;

		private int _003Ci_003E5__3;

		private LineSegement _003Cseg_003E5__4;

		private int _003CtotalLines_003E5__5;

		private int _003Cj_003E5__6;

		private UIVertex _003Cv2_003E5__7;

		private UIVertex _003Cv3_003E5__8;

		private UIVertex _003Cv4_003E5__9;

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

		public _003CgetFillVeritces_003Ed__48(int _003C_003E1__state)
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

	private sealed class _003CgetLineVertices_003Ed__49 : IEnumerable<UIVertex>, IEnumerable, IEnumerator<UIVertex>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private UIVertex _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public CanvasLines _003C_003E4__this;

		private float _003ChalfThickness_003E5__2;

		private float _003Cz_003E5__3;

		private int _003Ci_003E5__4;

		private LineSegement _003Cseg_003E5__5;

		private int _003CtotalLines_003E5__6;

		private Line? _003Cpeek_003E5__7;

		private Line? _003Cprev_003E5__8;

		private float _003CtileUv_003E5__9;

		private float _003CtotalUv_003E5__10;

		private int _003Cj_003E5__11;

		private Line _003Cline_003E5__12;

		private UIVertex _003Cv1_003E5__13;

		private UIVertex _003Cv2_003E5__14;

		private UIVertex _003Cv3_003E5__15;

		private UIVertex _003Cv4_003E5__16;

		private float _003CmyZ_003E5__17;

		private Vector3 _003Ca1_003E5__18;

		private Vector3 _003Ca2_003E5__19;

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

		public _003CgetLineVertices_003Ed__49(int _003C_003E1__state)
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

	public float Thickness;

	private float innerTile;

	private int mMinModifyIndex;

	private bool mFillRender;

	private bool mPointRender;

	private float mPointSize;

	private Rect mFillRect;

	private bool mStretchY;

	private Material mCachedMaterial;

	private List<LineSegement> mLines;

	private float mMinX;

	private float mMinY;

	private float mMaxX;

	private float mMaxY;

	private UIVertex[] mTmpVerts;

	private bool _003CEnableOptimization_003Ek__BackingField;

	private Mesh mVHMesh;

	private List<Vector3> mPositions;

	private List<Vector2> mUvs;

	private List<int> mTringles;

	public float Tiling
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

	public bool EnableOptimization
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

	public void MakePointRender(float pointSize)
	{
		throw null;
	}

	public void MakeFillRender(Rect fillRect, bool stretchY)
	{
		throw null;
	}

	public CanvasLines()
	{
		throw null;
	}

	private void FindBoundingValues()
	{
		throw null;
	}

	internal void ModifyLines(int minModifyIndex, List<Vector4> lines)
	{
		throw null;
	}

	internal void SetLines(List<LineSegement> lines)
	{
		throw null;
	}

	protected override void UpdateMaterial()
	{
		throw null;
	}

	private void GetSide(Vector3 point, Vector3 dir, Vector3 normal, float dist, float size, float z, out Vector3 p1, out Vector3 p2)
	{
		throw null;
	}

	protected override void OnDestroy()
	{
		throw null;
	}

	protected override void OnDisable()
	{
		throw null;
	}

	protected override void SetUpHoverObject(ChartItemEffect hover, int index, int type, object data)
	{
		throw null;
	}

	protected override void Pick(Vector3 mouse, out int pickedIndex, out int pickedType, out object selectionData)
	{
		throw null;
	}

	protected override void Update()
	{
		throw null;
	}

	private IEnumerable<UIVertex> getDotVeritces()
	{
		throw null;
	}

	private Vector2 TransformUv(Vector2 uv)
	{
		throw null;
	}

	private IEnumerable<UIVertex> getFillVeritces()
	{
		throw null;
	}

	private IEnumerable<UIVertex> getLineVertices()
	{
		throw null;
	}

	private IEnumerable<UIVertex> getVerices()
	{
		throw null;
	}

	private void WriteTo<T>(List<T> list, int index, T val)
	{
		throw null;
	}

	protected override void UpdateGeometry()
	{
		throw null;
	}

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		throw null;
	}

	private void PickLine(Vector3 mouse, out int segment, out int line, out object selectionData)
	{
		throw null;
	}

	private void PickDot(Vector3 mouse, out int segment, out int point, out object selectionData)
	{
		throw null;
	}

	private void TrimItem(float x1, float y1, float x2, float y2, bool xAxis, bool oposite, ref Vector2 from, ref Vector2 to)
	{
		throw null;
	}

	private void TrimLine(Rect r, ref Vector2 from, ref Vector2 to)
	{
		throw null;
	}
}
