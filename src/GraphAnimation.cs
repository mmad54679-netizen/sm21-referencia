using System.Collections.Generic;
using ChartAndGraph;
using UnityEngine;

public class GraphAnimation : MonoBehaviour
{
	private class InnerAnimation
	{
		public double maxX;

		public double minX;

		public double maxY;

		public double minY;

		public float totalTime;

		public float next;

		public string category;

		public List<DoubleVector2> points;

		public int index;

		public void Update(GraphChartBase graphChart)
		{
			throw null;
		}

		public InnerAnimation()
		{
			throw null;
		}
	}

	private GraphChartBase graphChart;

	public float AnimationTime;

	public bool ModifyRange;

	private Dictionary<string, InnerAnimation> mAnimations;

	private void Start()
	{
		throw null;
	}

	private bool IsValidDouble(double val)
	{
		throw null;
	}

	public void Animate(string category, List<DoubleVector2> points, float totalTime)
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	public GraphAnimation()
	{
		throw null;
	}
}
