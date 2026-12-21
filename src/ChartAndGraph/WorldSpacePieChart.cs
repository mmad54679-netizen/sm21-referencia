using System;
using UnityEngine;

namespace ChartAndGraph;

[Serializable]
public class WorldSpacePieChart : PieChart
{
	private Camera textCamera;

	private float textIdleDistance;

	private float innerDepth;

	private float outerDepth;

	private GameObject prefab;

	public Camera TextCamera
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

	public float TextIdleDistance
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

	protected override Camera TextCameraLink
	{
		get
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

	protected override float TextIdleDistanceLink
	{
		get
		{
			throw null;
		}
	}

	public GameObject Prefab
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

	public float OuterDepth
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

	public float InnerDepth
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

	public WorldSpacePieChart()
	{
		throw null;
	}

	protected override IPieGenerator PreparePieObject(out GameObject pieObject)
	{
		throw null;
	}

	protected override void ValidateProperties()
	{
		throw null;
	}
}
