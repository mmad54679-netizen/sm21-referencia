using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ChartAndGraph;

public class PieCanvasGenerator : Image, IPieGenerator, ICanvasRaycastFilter
{
	private bool mPopulated;

	private float mStartAngle;

	private float mAngleSpan;

	private float mRadius;

	private float mInnerRadius;

	private int mSegements;

	protected override void OnFillVBO(List<UIVertex> vbo)
	{
		throw null;
	}

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		throw null;
	}

	private void FillChartMesh(IChartMesh mesh)
	{
		throw null;
	}

	public void Generate(float startAngle, float angleSpan, float radius, float innerRadius, int segments, float outerdepth, float innerdepth)
	{
		throw null;
	}

	public override bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
	{
		throw null;
	}

	public PieCanvasGenerator()
	{
		throw null;
	}
}
