using System;
using System.Collections.Generic;
using ChartAndGraph.DataSource;
using UnityEngine;
using UnityEngine.Events;

namespace ChartAndGraph;

[Serializable]
public abstract class PieChart : AnyChart
{
	public class PieEventArgs
	{
		private double _003CValue_003Ek__BackingField;

		private string _003CCategory_003Ek__BackingField;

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

		public PieEventArgs(string category, double value)
		{
			throw null;
		}
	}

	[Serializable]
	public class PieEvent : UnityEvent<PieEventArgs>
	{
		public PieEvent()
		{
			throw null;
		}
	}

	public class PieObject
	{
		public string category;

		public float StartAngle;

		public float AngleSpan;

		public float Value;

		public GameObject TopObject;

		public IPieGenerator Generator;

		public BillboardText ItemLabel;

		public BillboardText CategoryLabel;

		public CanvasLines ItemLine;

		public CanvasLines CategoryLine;

		public PieObject()
		{
			throw null;
		}
	}

	private bool mQuick;

	public PieEvent PieClicked;

	public PieEvent PieHovered;

	public UnityEvent NonHovered;

	private int meshSegements;

	private float startAngle;

	private float angleSpan;

	private float spacingAngle;

	protected float radius;

	private float torusRadius;

	private float extrusion;

	private PieData Data;

	private bool clockWise;

	private Dictionary<string, PieObject> mPies;

	public bool ClockWise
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

	protected override IChartData DataLink
	{
		get
		{
			throw null;
		}
	}

	public PieData DataSource
	{
		get
		{
			throw null;
		}
	}

	protected abstract float LineSpacingLink { get; }

	protected abstract float LineThicknessLink { get; }

	protected abstract Material LineMaterialLink { get; }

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

	public int MeshSegements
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

	public float AngleSpan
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

	public float SpacingAngle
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

	public override bool SupportRealtimeGeneration
	{
		get
		{
			throw null;
		}
	}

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

	public float TorusRadius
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

	public float StartAngle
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

	public float Extrusion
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

	protected abstract float InnerDepthLink { get; }

	protected abstract float OuterDepthLink { get; }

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

	public PieChart()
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

	protected void QuickInvalidate()
	{
		throw null;
	}

	protected override void Invalidate()
	{
		throw null;
	}

	private void MDataSource_DataValueChanged(object sender, ChartDataSourceBase.DataValueChangedEventArgs e)
	{
		throw null;
	}

	private void MDataSource_DataStructureChanged(object sender, EventArgs e)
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

	protected override void ClearChart()
	{
		throw null;
	}

	private Vector3 AlignTextPosition(AlignedItemLabels labels, PieObject obj, out CanvasLines.LineSegement line, float modifiedRaidus)
	{
		throw null;
	}

	private CanvasLines AddLineRenderer(GameObject topObject, CanvasLines.LineSegement line)
	{
		throw null;
	}

	private void GeneratePie(bool update)
	{
		throw null;
	}

	protected abstract IPieGenerator PreparePieObject(out GameObject pieObject);

	protected override void OnLabelSettingChanged()
	{
		throw null;
	}

	protected override void OnLabelSettingsSet()
	{
		throw null;
	}

	public override void InternalGenerateChart()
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

	protected virtual void OnPropertyChanged()
	{
		throw null;
	}

	protected override void OnPropertyUpdated()
	{
		throw null;
	}

	protected override void ValidateProperties()
	{
		throw null;
	}

	private PieEventArgs userDataToEventArgs(object userData)
	{
		throw null;
	}

	protected override void OnNonHoverted()
	{
		throw null;
	}

	protected override void OnItemHoverted(object userData)
	{
		throw null;
	}

	protected override void OnItemSelected(object userData)
	{
		throw null;
	}

	protected override void Update()
	{
		throw null;
	}
}
