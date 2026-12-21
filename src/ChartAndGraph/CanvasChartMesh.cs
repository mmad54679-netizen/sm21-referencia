using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ChartAndGraph;

internal class CanvasChartMesh : ChartMeshBase
{
	private VertexHelper mVHWrapAround;

	private List<UIVertex> mListWrapAround;

	private UIVertex[] mTmpQuad;

	private bool mTextOnly;

	public CanvasChartMesh(bool forText)
	{
		throw null;
	}

	public CanvasChartMesh(VertexHelper wrapAround)
	{
		throw null;
	}

	public CanvasChartMesh(List<UIVertex> wrapAround)
	{
		throw null;
	}

	public void WrapAround(VertexHelper wrapAround)
	{
		throw null;
	}

	public void WrapAround(List<UIVertex> wrapAround)
	{
		throw null;
	}

	public override BillboardText AddText(AnyChart chart, MonoBehaviour prefab, Transform parentTransform, int fontSize, float fontScale, string text, float x, float y, float z, float angle, object userData)
	{
		throw null;
	}

	private UIVertex FloorVertex(UIVertex vertex)
	{
		throw null;
	}

	public override void AddQuad(UIVertex vLeftTop, UIVertex vRightTop, UIVertex vLeftBottom, UIVertex vRightBottom)
	{
		throw null;
	}

	public override void AddXYRect(Rect rect, int subMeshGroup, float depth)
	{
		throw null;
	}

	public override void AddXZRect(Rect rect, int subMeshGroup, float yPosition)
	{
		throw null;
	}

	public override void AddYZRect(Rect rect, int subMeshGroup, float xPosition)
	{
		throw null;
	}
}
