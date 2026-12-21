// namespace: (global)
// kind: class
// source: dump.cs lines 575394-575435

internal class CanvasLines.LineSegement // TypeDefIndex: 11623
{
	// Fields
	private List<Vector4> mLines; // 0x10

	// Properties
	public int PointCount { get; }
	public int LineCount { get; }

	// Methods

	// RVA: 0x1D597D4 Offset: 0x1D597D4 VA: 0x1D597D4
	public void .ctor(IList<Vector3> lines) { }

	// RVA: 0x1D59924 Offset: 0x1D59924 VA: 0x1D59924
	public void .ctor(IList<Vector4> lines) { }

	// RVA: 0x1D599C0 Offset: 0x1D599C0 VA: 0x1D599C0
	public void ModifiyLines(List<Vector4> v) { }

	// RVA: 0x1D59A40 Offset: 0x1D59A40 VA: 0x1D59A40
	public int get_PointCount() { }

	// RVA: 0x1D58E2C Offset: 0x1D58E2C VA: 0x1D58E2C
	public int get_LineCount() { }

	// RVA: 0x1D59A94 Offset: 0x1D59A94 VA: 0x1D59A94
	public Vector4 getPoint(int index) { }

	// RVA: 0x1D59B10 Offset: 0x1D59B10 VA: 0x1D59B10
	public void GetLine(int index, out Vector3 from, out Vector3 to) { }

	// RVA: 0x1D58FC8 Offset: 0x1D58FC8 VA: 0x1D58FC8
	public CanvasLines.Line GetLine(int index, float halfThickness, bool hasPrev, bool hasNext) { }

	// RVA: 0x1D58E8C Offset: 0x1D58E8C VA: 0x1D58E8C
	public double GetLineMag(int index) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3D638 Offset: 0xE3D638 VA: 0xE3D638
[Serializable]
