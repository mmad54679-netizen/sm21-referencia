using System;
using ChartAndGraph;
using UnityEngine;

public class GraphVisualData : MonoBehaviour
{
	[Serializable]
	public struct LineGraphData
	{
		public Material lineMaterial;

		public Color lineColor;

		public double lineThickness;

		public MaterialTiling lineTiling;

		public Material innerFill;

		public bool strechFill;

		public Material pointMaterial;

		public double pointSize;
	}

	public LineGraphData[] lineGraphdata;

	public GraphVisualData()
	{
		throw null;
	}
}
