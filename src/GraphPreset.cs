using System;
using UnityEngine;

public class GraphPreset : MonoBehaviour
{
	[Serializable]
	public struct LineGraphColour
	{
		public Color colour;
	}

	[Serializable]
	public struct RadarChartColour
	{
		public Color colour;
	}

	[Serializable]
	public struct PieChartColour
	{
		public Color colour;
	}

	[Serializable]
	public struct BarChartColour
	{
		public Color colour;
	}

	public Material l_lineMaterial;

	public double l_lineThickness;

	public Material l_pointMaterial;

	public double l_pointSize;

	public LineGraphColour[] lineGraphColours;

	public Material r_lineMaterial;

	public float r_lineThickness;

	public Material r_pointMaterial;

	public float r_pointSize;

	public Material r_fillMaterial;

	public RadarChartColour[] RadarChartColours;

	public Material pieChartMaterial;

	public PieChartColour[] PieChartColours;

	public Material barChartMaterial;

	public BarChartColour[] BarChartColours;

	public GraphPreset()
	{
		throw null;
	}
}
