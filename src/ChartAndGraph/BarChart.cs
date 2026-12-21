using System;
using System.Collections.Generic;
using ChartAndGraph.Common;
using ChartAndGraph.DataSource;
using UnityEngine;
using UnityEngine.Events;

namespace ChartAndGraph;

public abstract class BarChart : AxisChart
{
	public class BarEventArgs
	{
		private Vector3 _003CTopPosition_003Ek__BackingField;

		private double _003CValue_003Ek__BackingField;

		private string _003CCategory_003Ek__BackingField;

		private string _003CGroup_003Ek__BackingField;

		public Vector3 TopPosition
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

		public double Value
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

		public BarEventArgs(Vector3 topPosition, double value, string category, string group)
		{
			throw null;
		}
	}

	public enum BarType
	{
		Normal,
		Negative,
		Stacked
	}

	[Serializable]
	public class BarEvent : UnityEvent<BarEventArgs>
	{
		public BarEvent()
		{
			throw null;
		}
	}

	internal class BarObject
	{
		public string Category;

		public string Group;

		public double Value;

		public float Size;

		public Vector3 InnerPosition;

		public Vector3 SizeDirection;

		public Vector3 InitialScale;

		public GameObject TopObject;

		public IBarGenerator Bar;

		public GameObject BarGameObject;

		public BillboardText ItemLabel;

		public BillboardText CategoryLabel;

		public BillboardText GroupLabel;

		public float Elevation;

		public BarObject()
		{
			throw null;
		}
	}

	private class GroupObject
	{
		public float start;

		public float depth;

		public float totalSize;

		public float totalDepth;

		public int rowIndex;

		public GroupObject()
		{
			throw null;
		}
	}

	private class LabelPositionInfo
	{
		public ItemLabelsBase Options;

		public BarObject Bar;

		public GroupObject Group;

		public LabelPositionInfo(ItemLabelsBase options, BarObject bar)
		{
			throw null;
		}

		public LabelPositionInfo(ItemLabelsBase options, GroupObject group)
		{
			throw null;
		}
	}

	private BarType viewType;

	private bool negativeBars;

	private bool stacked;

	public BarEvent BarClicked;

	public BarEvent BarHovered;

	public UnityEvent NonHovered;

	private BarData Data;

	protected internal ChartOrientation Orientation;

	private Dictionary<ChartItemIndex, BarObject> mBars;

	protected float heightRatio;

	private float totalWidth;

	private float totalDepth;

	protected override IChartData DataLink
	{
		get
		{
			throw null;
		}
	}

	public BarType ViewType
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

	protected bool NegativeBars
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

	protected bool Stacked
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

	public BarData DataSource
	{
		get
		{
			throw null;
		}
	}

	protected abstract GameObject BarPrefabLink { get; }

	protected abstract ChartOrientedSize AxisSeperationLink { get; }

	protected abstract ChartOrientedSize BarSeperationLink { get; }

	protected abstract ChartOrientedSize GroupSeperationLink { get; }

	protected abstract ChartOrientedSize BarSizeLink { get; }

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

	protected override float TotalDepthLink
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

	public override bool SupportRealtimeGeneration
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

	protected override void OnBeforeSerializeEvent()
	{
		throw null;
	}

	protected override void OnAfterDeserializeEvent()
	{
		throw null;
	}

	protected override void Start()
	{
		throw null;
	}

	protected override void ValidateProperties()
	{
		throw null;
	}

	protected override void Update()
	{
		throw null;
	}

	protected override void OnValidate()
	{
		throw null;
	}

	private void HookEvents()
	{
		throw null;
	}

	private void Data_ProperyUpdated()
	{
		throw null;
	}

	private void MDataSource_DataValueChanged1(object sender, ChartDataSourceBase.DataValueChangedEventArgs e)
	{
		throw null;
	}

	private void RefreshAllBars()
	{
		throw null;
	}

	private void FixBarLabels(BarObject bar)
	{
		throw null;
	}

	private void RefreshBar(ChartDataSourceBase.DataValueChangedEventArgs e)
	{
		throw null;
	}

	private void MDataSource_DataStructureChanged(object sender, EventArgs e)
	{
		throw null;
	}

	public bool PointToWorldSpace(string category, string group, double value, bool allowOverflow, out Vector3 point)
	{
		throw null;
	}

	public bool GetBarBottomPosition(string category, string group, out Vector3 bottom)
	{
		throw null;
	}

	public bool GetBarTrackPosition(string category, string group, out Vector3 trackPosition)
	{
		throw null;
	}

	private Vector3 AlignLabel(GroupLabels labels, Vector3 innerPosition, float size)
	{
		throw null;
	}

	private Vector3 AlignLabel(AlignedItemLabels labels, Vector3 innerPosition, float size)
	{
		throw null;
	}

	private void UpdateTextLables()
	{
		throw null;
	}

	private GameObject CreateBar(Vector3 innerPosition, double value, float size, float elevation, float normalizedSize, string category, string group, int index, int categoryIndex)
	{
		throw null;
	}

	private Vector3 GetTopPosition(BarObject barObj)
	{
		throw null;
	}

	private BarEventArgs BarObjToEventArgs(BarObject barObj)
	{
		throw null;
	}

	private BarEventArgs UserDataToEventArgs(object userData)
	{
		throw null;
	}

	protected override void OnItemHoverted(object userData)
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

	protected override void OnPropertyUpdated()
	{
		throw null;
	}

	protected virtual void SetBarSize(GameObject bar, Vector3 size, float elevation)
	{
		throw null;
	}

	private void AddBarToChart(double depth, double value, double prevValue, double orientedPosition, double orientedInterp, string category, string group, int index, int categoryIndex, double zero)
	{
		throw null;
	}

	protected override bool HasValues(AxisBase axis)
	{
		throw null;
	}

	protected override double MinValue(AxisBase axis)
	{
		throw null;
	}

	protected override double MaxValue(AxisBase axis)
	{
		throw null;
	}

	private Vector3 AlignGroupLabel(GroupObject obj)
	{
		throw null;
	}

	private void AddRowToChartMesh(double[,] data, int rowIndex, double orientedPosition, double depth)
	{
		throw null;
	}

	protected override void ClearChart()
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

	protected float MessureWidth()
	{
		throw null;
	}

	public override void InternalGenerateChart()
	{
		throw null;
	}

	protected BarChart()
	{
		throw null;
	}
}
