using System.Collections.Generic;
using UnityEngine;

public class cRand
{
	public int seed;

	private const int a = 16807;

	private const int m = int.MaxValue;

	private const int q = 127773;

	private const int r = 2836;

	private int frig;

	private v3d singleUseV3D;

	private float singleUseAng;

	private float[] randZoneTriangleAreas;

	private float currentZoneTriangleArea;

	private Vector2[] randZoneVerts;

	private float randZoneTotalZoneArea;

	private int randZoneTotalTris;

	private int randZoneTriIndex;

	public cRand(int seed)
	{
		throw null;
	}

	public int Next()
	{
		throw null;
	}

	public int getSeed()
	{
		throw null;
	}

	public void setSeed(int seed)
	{
		throw null;
	}

	public int Int(int max)
	{
		throw null;
	}

	public float Float()
	{
		throw null;
	}

	public int Toss(float chance = 0.5f)
	{
		throw null;
	}

	public int list(List<int> list)
	{
		throw null;
	}

	public cPlayer.Foot list(List<cPlayer.Foot> list)
	{
		throw null;
	}

	public float list(List<float> list)
	{
		throw null;
	}

	public string list(List<string> list)
	{
		throw null;
	}

	public float minMax(float min, float max)
	{
		throw null;
	}

	public float minMax(cRange range)
	{
		throw null;
	}

	public float bellCurve(int n)
	{
		throw null;
	}

	public v3d randXY(float scale)
	{
		throw null;
	}

	public v3d randXYSingleUse(float scale)
	{
		throw null;
	}

	public Vector2 randPointInMesh(Vector2[] verts, int vertCount)
	{
		throw null;
	}

	public Vector2 randInTriangle(Vector2 vertA, Vector2 vertB, Vector2 vertC)
	{
		throw null;
	}
}
