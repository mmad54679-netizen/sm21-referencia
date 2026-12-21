// namespace: (global)
// kind: class
// source: dump.cs lines 457978-458053

public class cRand // TypeDefIndex: 8844
{
	// Fields
	public int seed; // 0x10
	private const int a = 16807;
	private const int m = 2147483647;
	private const int q = 127773;
	private const int r = 2836;
	private int frig; // 0x14
	private v3d singleUseV3D; // 0x18
	private float singleUseAng; // 0x20
	private float[] randZoneTriangleAreas; // 0x28
	private float currentZoneTriangleArea; // 0x30
	private Vector2[] randZoneVerts; // 0x38
	private float randZoneTotalZoneArea; // 0x40
	private int randZoneTotalTris; // 0x44
	private int randZoneTriIndex; // 0x48

	// Methods

	// RVA: 0x108FF60 Offset: 0x108FF60 VA: 0x108FF60
	public void .ctor(int seed) { }

	// RVA: 0x1090020 Offset: 0x1090020 VA: 0x1090020
	public int Next() { }

	// RVA: 0x1090078 Offset: 0x1090078 VA: 0x1090078
	public int getSeed() { }

	// RVA: 0x1090080 Offset: 0x1090080 VA: 0x1090080
	public void setSeed(int seed) { }

	// RVA: 0x1090088 Offset: 0x1090088 VA: 0x1090088
	public int Int(int max) { }

	// RVA: 0x108F034 Offset: 0x108F034 VA: 0x108F034
	public float Float() { }

	// RVA: 0x10900E4 Offset: 0x10900E4 VA: 0x10900E4
	public int Toss(float chance = 0.5) { }

	// RVA: 0x1090110 Offset: 0x1090110 VA: 0x1090110
	public int list(List<int> list) { }

	// RVA: 0x10901F0 Offset: 0x10901F0 VA: 0x10901F0
	public cPlayer.Foot list(List<cPlayer.Foot> list) { }

	// RVA: 0x10902D0 Offset: 0x10902D0 VA: 0x10902D0
	public float list(List<float> list) { }

	// RVA: 0x10903B0 Offset: 0x10903B0 VA: 0x10903B0
	public string list(List<string> list) { }

	// RVA: 0x1090498 Offset: 0x1090498 VA: 0x1090498
	public float minMax(float min, float max) { }

	// RVA: 0x10904C8 Offset: 0x10904C8 VA: 0x10904C8
	public float minMax(cRange range) { }

	// RVA: 0x109050C Offset: 0x109050C VA: 0x109050C
	public float bellCurve(int n) { }

	// RVA: 0x1090578 Offset: 0x1090578 VA: 0x1090578
	public v3d randXY(float scale) { }

	// RVA: 0x1090654 Offset: 0x1090654 VA: 0x1090654
	public v3d randXYSingleUse(float scale) { }

	// RVA: 0x1090720 Offset: 0x1090720 VA: 0x1090720
	public Vector2 randPointInMesh(Vector2[] verts, int vertCount) { }

	// RVA: 0x1090960 Offset: 0x1090960 VA: 0x1090960
	public Vector2 randInTriangle(Vector2 vertA, Vector2 vertB, Vector2 vertC) { }
}

// Namespace: 
