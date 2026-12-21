using System.Collections.Generic;
using UnityEngine;

namespace ChartAndGraph;

internal class PathMultiplier
{
	public int JointSmoothing;

	public float JointSize;

	private List<Vector3> mInnerTmpCenters;

	protected List<Vector3> mTmpCenters;

	protected List<Vector3> mMultipliedPath;

	protected Quaternion LookRotation(Vector3 diff)
	{
		throw null;
	}

	private void AddJointSegments(Vector3 from, Vector3 curr, Vector3 to)
	{
		throw null;
	}

	private void AddCenters(Vector3 translation, float scale)
	{
		throw null;
	}

	public void ApplyToMesh(WorldSpaceChartMesh mesh)
	{
		throw null;
	}

	public void MultiplyPath(Vector3[] path)
	{
		throw null;
	}

	public void ModifyPath(Vector3[] path, bool closed)
	{
		throw null;
	}

	public PathMultiplier()
	{
		throw null;
	}
}
