using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ChartAndGraph;

public abstract class ScrollableAxisChart : AxisChart
{
	private GameObject mMask;

	private Vector2? mLastPosition;

	private GraphicRaycaster mCaster;

	protected Dictionary<string, Dictionary<int, BillboardText>> mTexts;

	protected HashSet<BillboardText> mActiveTexts;

	protected bool autoScrollHorizontally;

	protected bool scrollable;

	protected double horizontalScrolling;

	protected bool autoScrollVertically;

	protected double verticalScrolling;

	public UnityEvent MousePan;

	private bool horizontalPanning;

	private bool verticalPanning;

	public ScrollableChartData ScrollableData
	{
		get
		{
			throw null;
		}
	}

	public bool AutoScrollHorizontally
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

	public bool Scrollable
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

	public double HorizontalScrolling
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

	public bool AutoScrollVertically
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

	public double VerticalScrolling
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

	private Vector3 PointShift
	{
		get
		{
			throw null;
		}
	}

	public bool HorizontalPanning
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

	public bool VerticalPanning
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

	protected override void Update()
	{
		throw null;
	}

	public override void GenerateRealtime()
	{
		throw null;
	}

	protected override double GetScrollOffset(int axis)
	{
		throw null;
	}

	protected void AddBillboardText(string cat, int index, BillboardText text)
	{
		throw null;
	}

	protected void ClearBillboard()
	{
		throw null;
	}

	protected void ClearBillboardCategories()
	{
		throw null;
	}

	public bool PointToClient(Vector3 worldPoint, out double x, out DateTime y)
	{
		throw null;
	}

	public bool PointToClient(Vector3 worldPoint, out DateTime x, out DateTime y)
	{
		throw null;
	}

	public bool PointToClient(Vector3 worldPoint, out DateTime x, out double y)
	{
		throw null;
	}

	public bool PointToWorldSpace(out Vector3 result, DateTime x, double y, string category = null)
	{
		throw null;
	}

	public bool PointToWorldSpace(out Vector3 result, double x, DateTime y, string category = null)
	{
		throw null;
	}

	public bool PointToWorldSpace(out Vector3 result, DateTime x, DateTime y, string category = null)
	{
		throw null;
	}

	protected abstract double GetCategoryDepth(string category);

	internal abstract void SetAsMixedSeries();

	internal virtual MixedSeriesData.CategoryFilter GetDefaultFilter()
	{
		throw null;
	}

	private DoubleVector3 PointToNormalized(double x, double y)
	{
		throw null;
	}

	private DoubleVector3 NormalizedToPoint(double x, double y)
	{
		throw null;
	}

	public bool PointToWorldSpace(out Vector3 result, double x, double y, string category = null)
	{
		throw null;
	}

	public bool MouseToClient(out double x, out double y)
	{
		throw null;
	}

	public bool PointToClient(Vector3 worldPoint, out double x, out double y)
	{
		throw null;
	}

	public bool TrimRect(DoubleRect rect, out DoubleRect trimmed)
	{
		throw null;
	}

	public bool IsRectVisible(DoubleRect rect)
	{
		throw null;
	}

	public bool RectToCanvas(RectTransform assignTo, DoubleRect rect, string catgeory = null)
	{
		throw null;
	}

	protected abstract float GetScrollingRange(int axis);

	protected GameObject CreateRectMask(Rect viewRect)
	{
		throw null;
	}

	protected override void ClearChart()
	{
		throw null;
	}

	protected string StringFromAxisFormat(DoubleVector3 val, AxisBase axis, bool isX)
	{
		throw null;
	}

	protected string StringFromAxisFormat(DoubleVector3 val, AxisBase axis, int fractionDigits, bool isX)
	{
		throw null;
	}

	protected void GetScrollParams(out double minX, out double minY, out double maxX, out double maxY, out double xScroll, out double yScroll, out double xSize, out double ySize, out double xOut)
	{
		throw null;
	}

	private void MouseDraged(Vector2 delta)
	{
		throw null;
	}

	private void HandleMouseDrag()
	{
		throw null;
	}

	protected void TriggerActiveTextsOut()
	{
		throw null;
	}

	protected void AddActiveText(BillboardText b)
	{
		throw null;
	}

	protected void SelectActiveText(BillboardText b)
	{
		throw null;
	}

	protected ScrollableAxisChart()
	{
		throw null;
	}
}
