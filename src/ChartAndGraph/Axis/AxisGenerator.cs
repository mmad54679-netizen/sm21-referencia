using System.Collections.Generic;
using UnityEngine;

namespace ChartAndGraph.Axis;

internal class AxisGenerator : MonoBehaviour, IAxisGenerator
{
	private MeshRenderer mRenderer;

	private MeshFilter mFilter;

	private Mesh mCleanMesh;

	private List<BillboardText> mTexts;

	private AxisBase mAxis;

	private Material mDispose;

	private Material mMaterial;

	private float mTiling;

	private WorldSpaceChartMesh mMesh;

	private Mesh mCreated;

	private double mScroll;

	private AnyChart mParent;

	private ChartOrientation mOrientation;

	private bool mIsSubDivision;

	private void Start()
	{
		throw null;
	}

	private void OnDestroy()
	{
		throw null;
	}

	public void FixLabels(AnyChart parent)
	{
		throw null;
	}

	private float GetTiling(AnyChart parent, ChartOrientation orientation, ChartDivisionInfo inf)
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

	public Object This()
	{
		throw null;
	}

	public GameObject GetGameObject()
	{
		throw null;
	}

	public AxisGenerator()
	{
		throw null;
	}
}
