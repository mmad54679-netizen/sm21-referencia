// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 574759-574801

internal class BarMesh // TypeDefIndex: 11616
{
	// Fields
	private static Mesh m2DStrechMesh; // 0x0
	private static Mesh m3DStretchMesh; // 0x8

	// Properties
	public static Mesh StrechMesh3D { get; }
	public static Mesh StrechMesh2D { get; }

	// Methods

	// RVA: 0x1D9F3D0 Offset: 0x1D9F3D0 VA: 0x1D9F3D0
	public static Mesh get_StrechMesh3D() { }

	// RVA: 0x1D9FD4C Offset: 0x1D9FD4C VA: 0x1D9FD4C
	public static Mesh get_StrechMesh2D() { }

	// RVA: 0x1DA0188 Offset: 0x1DA0188 VA: 0x1DA0188
	public static void Update2DMeshUv(Mesh m, float maxV) { }

	// RVA: 0x1D9FDF0 Offset: 0x1D9FDF0 VA: 0x1D9FDF0
	public static Mesh Generate2DMesh(float maxV) { }

	// RVA: 0x1DA02C8 Offset: 0x1DA02C8 VA: 0x1DA02C8
	private static void WriteRect(int[] tringles, int tringleIndex, int a, int b, int c, int d, bool flip) { }

	// RVA: 0x1DA0354 Offset: 0x1DA0354 VA: 0x1DA0354
	private static void WriteTringle(int[] tringles, int tringleIndex, int a, int b, int c) { }

	// RVA: 0x1DA03C0 Offset: 0x1DA03C0 VA: 0x1DA03C0
	public static void Update3DMeshUv(Mesh m, float maxV) { }

	// RVA: 0x1D9F47C Offset: 0x1D9F47C VA: 0x1D9F47C
	public static Mesh Generate3DMesh(float maxV) { }

	// RVA: 0x1DA06E0 Offset: 0x1DA06E0 VA: 0x1DA06E0
	public void .ctor() { }
}

// Namespace: ChartAndGraph
[RequireComponent] // RVA: 0xE38860 Offset: 0xE38860 VA: 0xE38860
[RequireComponent] // RVA: 0xE38860 Offset: 0xE38860 VA: 0xE38860
