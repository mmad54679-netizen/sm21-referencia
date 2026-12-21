using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ChartAndGraph.Axis;

internal class CanvasAxisGenerator : Image, IAxisGenerator
{
	private MeshRenderer mRenderer;

	private MeshFilter mFilter;

	private Mesh mCleanMesh;

	private List<BillboardText> mTexts;

	private AxisBase mAxis;

	private AnyChart mParent;

	private ChartOrientation mOrientation;

	private bool mIsSubDivisions;

	private Material mDispose;

	private Material mMaterial;

	private CanvasChartMesh mMesh;

	private float mTiling;

	private double mScrollOffset;

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		throw null;
	}

	private void AddToCanvasChartMesh(CanvasChartMesh mesh)
	{
		throw null;
	}

	protected override void OnPopulateMesh(Mesh m)
	{
		throw null;
	}

	public void FixLabels(AnyChart parent)
	{
		throw null;
	}

	protected override void UpdateMaterial()
	{
		throw null;
	}

	protected override void OnDestroy()
	{
		throw null;
	}

	private float GetTiling(MaterialTiling tiling)
	{
		throw null;
	}

	public void SetAxis(double scrollOffset, AnyChart parent, AxisBase axis, ChartOrientation axisOrientation, bool isSubDivisions)
	{
		throw null;
	}

	protected virtual void Update()
	{
		throw null;
	}

	public GameObject GetGameObject()
	{
		throw null;
	}

	public Object This()
	{
		throw null;
	}

	public CanvasAxisGenerator()
	{
		throw null;
	}
}
