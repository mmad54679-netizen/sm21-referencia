using System.Collections.Generic;
using UnityEngine;

namespace ChartAndGraph;

internal abstract class ChartMeshBase : IChartMesh
{
	private List<BillboardText> mText;

	private List<BillboardText> mCurrentTexts;

	private Dictionary<string, BillboardText> mRecycled;

	private List<BillboardText> mCached;

	private float innerTile;

	private ChartOrientation _003COrientation_003Ek__BackingField;

	private float _003COffset_003Ek__BackingField;

	private float _003CLength_003Ek__BackingField;

	private bool _003CRecycleText_003Ek__BackingField;

	private Vector2[][] mUvs;

	private Vector2[] mTmpUv;

	public ChartOrientation Orientation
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

	public float Tile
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

	public float Offset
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

	public float Length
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

	public bool RecycleText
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

	public virtual List<BillboardText> CurrentTextObjects
	{
		get
		{
			throw null;
		}
	}

	public virtual List<BillboardText> TextObjects
	{
		get
		{
			throw null;
		}
	}

	public ChartMeshBase()
	{
		throw null;
	}

	protected Vector2[] GetUvs(Rect rect)
	{
		throw null;
	}

	public virtual void Clear()
	{
		throw null;
	}

	protected Vector2[] GetUvs(Rect rect, ChartOrientation orientaion)
	{
		throw null;
	}

	private void DestoryBillboard(BillboardText t)
	{
		throw null;
	}

	public void DestoryRecycled()
	{
		throw null;
	}

	public virtual BillboardText AddText(AnyChart chart, MonoBehaviour prefab, Transform parentTransform, int fontSize, float fontSharpness, string text, float x, float y, float z, float angle, object userData)
	{
		throw null;
	}

	public abstract void AddQuad(UIVertex vLeftTop, UIVertex vRightTop, UIVertex vLeftBottom, UIVertex vRightBottom);

	public abstract void AddXYRect(Rect rect, int subMeshGroup, float depth);

	public abstract void AddXZRect(Rect rect, int subMeshGroup, float yPosition);

	public abstract void AddYZRect(Rect rect, int subMeshGroup, float xPosition);
}
