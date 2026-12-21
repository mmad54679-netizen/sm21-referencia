using System.Collections.Generic;
using UnityEngine;

namespace ChartAndGraph;

internal class WorldSpaceChartMesh : ChartMeshBase
{
	private List<Vector3> mVertices;

	private List<Vector2> mUv;

	private List<int>[] mTringles;

	private bool mIsCanvas;

	public WorldSpaceChartMesh(bool isCanvas)
	{
		throw null;
	}

	public WorldSpaceChartMesh(int groups)
	{
		throw null;
	}

	protected void ValidateMesh()
	{
		throw null;
	}

	public int AddVertex(UIVertex v)
	{
		throw null;
	}

	public override BillboardText AddText(AnyChart chart, MonoBehaviour prefab, Transform parentTransform, int fontSize, float fontScale, string text, float x, float y, float z, float angle, object userData)
	{
		throw null;
	}

	public int AddVertex(Vector3 pos, Vector2 uv)
	{
		throw null;
	}

	public void AddTringle(int x, int y, int z)
	{
		throw null;
	}

	protected void AddTringle(List<int> tringleList, int x, int y, int z)
	{
		throw null;
	}

	public override void Clear()
	{
		throw null;
	}

	protected List<int> GetTringlesForGroup(int subMeshGroup)
	{
		throw null;
	}

	public override void AddYZRect(Rect rect, int subMeshGroup, float xPosition)
	{
		throw null;
	}

	public override void AddXZRect(Rect rect, int subMeshGroup, float yPosition)
	{
		throw null;
	}

	public override void AddXYRect(Rect rect, int subMeshGroup, float depth)
	{
		throw null;
	}

	public override void AddQuad(UIVertex vLeftTop, UIVertex vRightTop, UIVertex vLeftBottom, UIVertex vRightBottom)
	{
		throw null;
	}

	private Color[] GetColors()
	{
		throw null;
	}

	public void ApplyToMesh(Mesh m)
	{
		throw null;
	}

	public Mesh Generate(Mesh m)
	{
		throw null;
	}

	public Mesh Generate()
	{
		throw null;
	}
}
