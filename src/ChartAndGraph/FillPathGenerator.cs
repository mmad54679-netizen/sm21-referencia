using System.Collections.Generic;
using UnityEngine;

namespace ChartAndGraph;

public class FillPathGenerator : SmoothPathGenerator
{
	public bool WithTop;

	public bool MatchLine;

	private float mGraphBottom;

	private float mGraphTop;

	private bool StretchFill;

	private List<int> mTmpTringle;

	private List<Vector2> mTmpUv;

	private List<Vector3> mVertices;

	private bool mHasParent;

	private int mParentJointSmoothing;

	private float mParentJointSize;

	protected override float JointSizeLink
	{
		get
		{
			throw null;
		}
	}

	protected override int JointSmoothingLink
	{
		get
		{
			throw null;
		}
	}

	public void SetLineSmoothing(bool hasParent, int jointSmoothing, float jointSize)
	{
		throw null;
	}

	public void SetStrechFill(bool strech)
	{
		throw null;
	}

	public void SetGraphBounds(float bottom, float top)
	{
		throw null;
	}

	private int WriteVector(Vector3 position, float thickness, float u)
	{
		throw null;
	}

	private void AddTringles(List<int> tringles, int from, int to)
	{
		throw null;
	}

	public override void Generator(Vector3[] path, float thickness, bool closed)
	{
		throw null;
	}

	public FillPathGenerator()
	{
		throw null;
	}
}
