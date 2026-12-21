using UnityEngine;

namespace ChartAndGraph;

public class CanvasBarChart : BarChart, ICanvas
{
	private bool fitToContainer;

	private ChartMagin fitMargin;

	private CanvasRenderer barPrefab;

	private float axisSeperation;

	private float barSeperation;

	private float groupSeperation;

	private float barSize;

	private FitType barFitType;

	private FitAlign barFitAlign;

	public bool FitToContainer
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

	public ChartMagin FitMargin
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

	protected override ChartMagin MarginLink
	{
		get
		{
			throw null;
		}
	}

	public CanvasRenderer BarPrefab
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

	public override bool IsCanvas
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

	public float AxisSeperation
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

	public float BarSeperation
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

	public float GroupSeperation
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

	public float BarSize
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

	protected override ChartOrientedSize AxisSeperationLink
	{
		get
		{
			throw null;
		}
	}

	protected override ChartOrientedSize BarSeperationLink
	{
		get
		{
			throw null;
		}
	}

	protected override ChartOrientedSize GroupSeperationLink
	{
		get
		{
			throw null;
		}
	}

	protected override ChartOrientedSize BarSizeLink
	{
		get
		{
			throw null;
		}
	}

	public FitType BarFitType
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

	public FitAlign BarFitAlign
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

	protected override FitType FitAspectCanvas
	{
		get
		{
			throw null;
		}
	}

	protected override FitAlign FitAlignCanvas
	{
		get
		{
			throw null;
		}
	}

	protected override GameObject BarPrefabLink
	{
		get
		{
			throw null;
		}
	}

	protected override void SetBarSize(GameObject bar, Vector3 size, float elevation)
	{
		throw null;
	}

	protected override void Update()
	{
		throw null;
	}

	public override void InternalGenerateChart()
	{
		throw null;
	}

	public CanvasBarChart()
	{
		throw null;
	}
}
