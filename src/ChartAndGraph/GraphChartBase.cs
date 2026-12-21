using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Events;

namespace ChartAndGraph;

public abstract class GraphChartBase : ScrollableAxisChart
{
	public class GraphEventArgs
	{
		private float _003CMagnitude_003Ek__BackingField;

		private int _003CIndex_003Ek__BackingField;

		private string _003CXString_003Ek__BackingField;

		private string _003CYString_003Ek__BackingField;

		private Vector3 _003CPosition_003Ek__BackingField;

		private DoubleVector2 _003CValue_003Ek__BackingField;

		private string _003CCategory_003Ek__BackingField;

		private string _003CGroup_003Ek__BackingField;

		public float Magnitude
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

		public string XString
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

		public string YString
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

		public DoubleVector2 Value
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

		public string Group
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

		public GraphEventArgs(int index, Vector3 position, DoubleVector2 value, float magnitude, string category, string xString, string yString)
		{
			throw null;
		}
	}

	[Serializable]
	public class GraphEvent : UnityEvent<GraphEventArgs>
	{
		public GraphEvent()
		{
			throw null;
		}
	}

	protected float heightRatio;

	protected float widthRatio;

	public GraphEvent PointClicked;

	public GraphEvent PointHovered;

	public UnityEvent NonHovered;

	private string itemFormat;

	protected bool mRealtimeUpdateIndex;

	protected Dictionary<string, int> mMinimumUpdateIndex;

	protected GraphData Data;

	private StringBuilder mTmpBuilder;

	public float HeightRatio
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

	public float WidthRatio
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

	public GraphData DataSource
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

	protected override IChartData DataLink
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

	protected override float TotalDepthLink
	{
		get
		{
			throw null;
		}
	}

	public abstract void ClearCache();

	private void HookEvents()
	{
		throw null;
	}

	private void GraphChartBase_InternalRealTimeDataChanged(int index, string category)
	{
		throw null;
	}

	protected void ClearRealtimeIndexdata()
	{
		throw null;
	}

	protected override void Invalidate()
	{
		throw null;
	}

	private void GraphChart_InternalDataChanged(object sender, EventArgs e)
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

	protected DoubleVector4 TransformPoint(Rect viewRect, Vector3 point, DoubleVector2 min, DoubleVector2 range)
	{
		throw null;
	}

	protected override void Update()
	{
		throw null;
	}

	private void UpdateMinMax(DoubleVector3 point, ref double minX, ref double minY, ref double maxX, ref double maxY)
	{
		throw null;
	}

	protected override float GetScrollingRange(int axis)
	{
		throw null;
	}

	private Rect CreateUvRect(Rect completeRect, Rect lineRect)
	{
		throw null;
	}

	protected int ClipPoints(IList<DoubleVector3> points, List<DoubleVector4> res, out Rect uv)
	{
		throw null;
	}

	protected void TransformPoints(IList<DoubleVector3> points, Rect viewRect, DoubleVector3 min, DoubleVector3 max)
	{
		throw null;
	}

	protected void TransformPoints(IList<DoubleVector4> points, List<Vector4> output, Rect viewRect, DoubleVector3 min, DoubleVector3 max)
	{
		throw null;
	}

	protected override void ValidateProperties()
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

	protected override void OnItemHoverted(object userData)
	{
		throw null;
	}

	public string FormatItem(string x, string y)
	{
		throw null;
	}

	protected void FormatItem(StringBuilder builder, string x, string y)
	{
		throw null;
	}

	protected override void OnItemSelected(object userData)
	{
		throw null;
	}

	protected GraphChartBase()
	{
		throw null;
	}
}
