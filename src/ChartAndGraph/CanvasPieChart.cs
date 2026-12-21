using System;
using UnityEngine;

namespace ChartAndGraph;

[Serializable]
public class CanvasPieChart : PieChart, ICanvas
{
	private PieCanvasGenerator prefab;

	private float lineThickness;

	private float lineSpacing;

	private Material lineMaterial;

	public PieCanvasGenerator Prefab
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

	protected override float InnerDepthLink
	{
		get
		{
			throw null;
		}
	}

	protected override float OuterDepthLink
	{
		get
		{
			throw null;
		}
	}

	protected override Material LineMaterialLink
	{
		get
		{
			throw null;
		}
	}

	protected override float LineThicknessLink
	{
		get
		{
			throw null;
		}
	}

	protected override float LineSpacingLink
	{
		get
		{
			throw null;
		}
	}

	public float LineSpacing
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

	public float LineThickness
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

	public Material LineMaterial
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

	public CanvasPieChart()
	{
		throw null;
	}

	protected override void ValidateProperties()
	{
		throw null;
	}

	public override void InternalGenerateChart()
	{
		throw null;
	}

	protected override IPieGenerator PreparePieObject(out GameObject pieObject)
	{
		throw null;
	}
}
