using UnityEngine;

namespace ChartAndGraph;

internal class WorldSpaceRadarChart : RadarChart
{
	private GameObject mEmptyPointPrefab;

	private PathGenerator axisPrefab;

	private GameObject axisPointPrefab;

	public PathGenerator AxisPrefab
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

	public GameObject AxisPointPrefab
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

	protected override GameObject CreateAxisObject(float thickness, Vector3[] path)
	{
		throw null;
	}

	protected GameObject CreatePrefab(GameObject container, GameObject prefab)
	{
		throw null;
	}

	protected RadarFillGenerator CreateFillObject(GameObject conatiner)
	{
		throw null;
	}

	protected override GameObject CreateCategoryObject(Vector3[] path, int category)
	{
		throw null;
	}

	public WorldSpaceRadarChart()
	{
		throw null;
	}
}
