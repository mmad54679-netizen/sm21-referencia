using System.Collections.Generic;
using UnityEngine;

namespace ChartAndGraph;

public abstract class SmoothPathGenerator : PathGenerator
{
	public int JointSmoothing;

	public float JointSize;

	protected List<int> mSkipJoints;

	private List<Vector3> mInnerTmpCenters;

	protected List<Vector3> mTmpCenters;

	private MeshFilter mFilter;

	private Mesh mCleanMesh;

	protected virtual int JointSmoothingLink
	{
		get
		{
			throw null;
		}
	}

	protected virtual float JointSizeLink
	{
		get
		{
			throw null;
		}
	}

	public override void Clear()
	{
		throw null;
	}

	public void OnDestroy()
	{
		throw null;
	}

	protected bool EnsureMeshFilter()
	{
		throw null;
	}

	public void SetMesh(Mesh mesh)
	{
		throw null;
	}

	protected Quaternion LookRotation(Vector3 diff)
	{
		throw null;
	}

	private void AddJointSegments(Vector3 from, Vector3 curr, Vector3 to)
	{
		throw null;
	}

	protected void ModifyPath(Vector3[] path, bool closed, List<Vector3> res)
	{
		throw null;
	}

	protected void ModifyPath(Vector3[] path, bool closed)
	{
		throw null;
	}

	protected SmoothPathGenerator()
	{
		throw null;
	}
}
