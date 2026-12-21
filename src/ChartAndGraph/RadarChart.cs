using System;
using System.Collections.Generic;
using ChartAndGraph.DataSource;
using UnityEngine;
using UnityEngine.Events;

namespace ChartAndGraph;

public abstract class RadarChart : AnyChart
{
	public class RadarEventArgs
	{
		private int _003CIndex_003Ek__BackingField;

		private string _003CCategory_003Ek__BackingField;

		private string _003CGroup_003Ek__BackingField;

		private double _003CValue_003Ek__BackingField;

		private Vector3 _003CPosition_003Ek__BackingField;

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

		public RadarEventArgs(string category, string group, double value, Vector3 position, int index)
		{
			throw null;
		}
	}

	public class RadarEvent : UnityEvent<RadarEventArgs>
	{
		public RadarEvent()
		{
			throw null;
		}
	}

	protected Dictionary<string, List<BillboardText>> mTexts;

	protected HashSet<BillboardText> mActiveTexts;

	private HashSet<string> mOccupiedCateogies;

	private Vector3[] mDirections;

	private float radius;

	private float angle;

	private Material axisPointMaterial;

	private Material axisLineMaterial;

	private float axisThickness;

	private float axisPointSize;

	private float axisAdd;

	private int totalAxisDevisions;

	public RadarEvent PointClicked;

	public RadarEvent PointHovered;

	public UnityEvent NonHovered;

	private List<GameObject> mAxisObjects;

	private RadarChartData Data;

	public float Radius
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

	public float Angle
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

	public Material AxisPointMaterial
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

	public Material AxisLineMaterial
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

	public float AxisThickness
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

	public float AxisPointSize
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

	public float AxisAdd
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

	public int TotalAxisDevisions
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

	public RadarChartData DataSource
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

	protected void AddBillboardText(string cat, BillboardText text)
	{
		throw null;
	}

	protected override void Start()
	{
		throw null;
	}

	private void HookEvents()
	{
		throw null;
	}

	private void ValueChanged(object sender, ChartDataSourceBase.DataValueChangedEventArgs e)
	{
		throw null;
	}

	private void StructureUpdated(object sender, EventArgs e)
	{
		throw null;
	}

	private void DataUpdated()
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

	protected override void ClearChart()
	{
		throw null;
	}

	protected override void LateUpdate()
	{
		throw null;
	}

	public bool ItemToWorldPosition(string group, double amount, out Vector3 worldposition)
	{
		throw null;
	}

	public bool SnapWorldPointToPosition(Vector3 worldSpace, out string group, out double amount)
	{
		throw null;
	}

	public override void InternalGenerateChart()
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

	protected override void OnItemHoverted(object userData)
	{
		throw null;
	}

	protected abstract GameObject CreateCategoryObject(Vector3[] path, int category);

	protected abstract GameObject CreateAxisObject(float thickness, Vector3[] path);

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

	protected RadarChart()
	{
		throw null;
	}

	private bool _003COnItemLeave_003Eb__77_0(string x)
	{
		throw null;
	}
}
