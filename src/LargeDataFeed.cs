using System.Collections.Generic;
using ChartAndGraph;
using UnityEngine;

public class LargeDataFeed : MonoBehaviour, IComparer<DoubleVector2>
{
	public string Category;

	public int DownSampleToPoints;

	private List<DoubleVector2> mData;

	private double pageSize;

	private double currentPagePosition;

	private double currentZoom;

	private GraphChartBase graph;

	private double mCurrentPageSizeFactor;

	private double PageSizeFactor
	{
		get
		{
			throw null;
		}
	}

	private void Start()
	{
		throw null;
	}

	private void SetInitialData()
	{
		throw null;
	}

	private bool VerifySorted(List<DoubleVector2> data)
	{
		throw null;
	}

	public void AppendPointRealtime(double x, double y, double slideTime = 0.0)
	{
		throw null;
	}

	public void SetData(List<DoubleVector2> data)
	{
		throw null;
	}

	private int FindClosestIndex(double position)
	{
		throw null;
	}

	private void findPointsForPage(double position, out int start, out int end)
	{
		throw null;
	}

	public void Update()
	{
		throw null;
	}

	private void LoadWithoutDownSampling(int start, int end)
	{
		throw null;
	}

	private void LoadWithDownSampling(int start, int end)
	{
		throw null;
	}

	private void LoadPage(double pagePosition)
	{
		throw null;
	}

	public int Compare(DoubleVector2 x, DoubleVector2 y)
	{
		throw null;
	}

	public LargeDataFeed()
	{
		throw null;
	}
}
