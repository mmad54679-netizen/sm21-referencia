// namespace: (global)
// kind: class
// source: dump.cs lines 578493-578539

public class GraphData.CategoryData : BaseScrollableCategoryData // TypeDefIndex: 11676
{
	// Fields
	private static List<DoubleVector3> mEmpty; // 0x0
	public bool Enabled; // 0x70
	public bool IsBezierCurve; // 0x71
	public int SegmentsPerCurve; // 0x74
	public List<DoubleVector3> mTmpCurveData; // 0x78
	public List<DoubleVector3> Data; // 0x80
	public bool Regenerate; // 0x88
	public bool AllowNonFunctions; // 0x89
	public ChartItemEffect LineHoverPrefab; // 0x90
	public ChartItemEffect PointHoverPrefab; // 0x98
	public Material LineMaterial; // 0xA0
	public MaterialTiling LineTiling; // 0xA8
	public double LineThickness; // 0xB0
	public Material FillMaterial; // 0xB8
	public bool StetchFill; // 0xC0
	public Material PointMaterial; // 0xC8
	public double PointSize; // 0xD0
	public PathGenerator LinePrefab; // 0xD8
	public FillPathGenerator FillPrefab; // 0xE0
	public GameObject DotPrefab; // 0xE8
	public double Depth; // 0xF0

	// Methods

	// RVA: 0x1AF2A98 Offset: 0x1AF2A98 VA: 0x1AF2A98
	public List<DoubleVector3> getPoints() { }

	// RVA: 0x1AFC6E0 Offset: 0x1AFC6E0 VA: 0x1AFC6E0
	public void AddInnerCurve(DoubleVector3 p1, DoubleVector3 c1, DoubleVector3 c2, DoubleVector3 p2) { }

	// RVA: 0x1AF88C4 Offset: 0x1AF88C4 VA: 0x1AF88C4
	public object Store() { }

	// RVA: 0x1AF89AC Offset: 0x1AF89AC VA: 0x1AF89AC
	public void Restore(object store) { }

	// RVA: 0x1AF863C Offset: 0x1AF863C VA: 0x1AF863C
	public void .ctor() { }

	// RVA: 0x1AFC8E8 Offset: 0x1AFC8E8 VA: 0x1AFC8E8
	private static void .cctor() { }
}

// Namespace: 
