using System.Collections.Generic;
using UnityEngine;

namespace ChartAndGraph;

internal class CustomPathGenerator : SmoothPathGenerator, IPieGenerator, IBarGenerator
{
	private List<Vector3> mOfPAth;

	private List<float> mTmpScales;

	private List<Quaternion> mTmpAngles;

	private List<int> mTmpTringle;

	private List<Vector2> mTmpUv;

	private List<Vector3> mVertices;

	private bool mClosedSmooth;

	private int writeItem(Quaternion angle, Vector3 center, float scale, float u)
	{
		throw null;
	}

	private void AddTringles(List<int> tringles, int from, int to)
	{
		throw null;
	}

	protected void OfPath(Vector3[] path)
	{
		throw null;
	}

	private Quaternion getAngle(int index, Quaternion def)
	{
		throw null;
	}

	private float getScale(int index)
	{
		throw null;
	}

	public override void Generator(Vector3[] path, float thickness, bool closed)
	{
		throw null;
	}

	private float quickBlend(float blend)
	{
		throw null;
	}

	public void Generate(float startAngle, float angleSpan, float radius, float innerRadius, int segments, float outerdepth, float innerdepth)
	{
		throw null;
	}

	void IBarGenerator.Generate(float normalizedSize, float scale)
	{
		throw null;
	}

	void IBarGenerator.Clear()
	{
		throw null;
	}

	public CustomPathGenerator()
	{
		throw null;
	}
}
