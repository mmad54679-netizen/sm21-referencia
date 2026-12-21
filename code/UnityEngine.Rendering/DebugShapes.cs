// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 311762-311816

public class DebugShapes // TypeDefIndex: 5081
{
	// Fields
	private static DebugShapes s_Instance; // 0x0
	private Mesh m_sphereMesh; // 0x10
	private Mesh m_boxMesh; // 0x18
	private Mesh m_coneMesh; // 0x20
	private Mesh m_pyramidMesh; // 0x28

	// Properties
	public static DebugShapes instance { get; }

	// Methods

	// RVA: 0x1BEE9A0 Offset: 0x1BEE9A0 VA: 0x1BEE9A0
	public static DebugShapes get_instance() { }

	// RVA: 0x1BEEA6C Offset: 0x1BEEA6C VA: 0x1BEEA6C
	private void BuildSphere(ref Mesh outputMesh, float radius, uint longSubdiv, uint latSubdiv) { }

	// RVA: 0x1BEF15C Offset: 0x1BEF15C VA: 0x1BEF15C
	private void BuildBox(ref Mesh outputMesh, float length, float width, float height) { }

	// RVA: 0x1BEFA58 Offset: 0x1BEFA58 VA: 0x1BEFA58
	private void BuildCone(ref Mesh outputMesh, float height, float topRadius, float bottomRadius, int nbSides) { }

	// RVA: 0x1BF0718 Offset: 0x1BF0718 VA: 0x1BF0718
	private void BuildPyramid(ref Mesh outputMesh, float width, float height, float depth) { }

	// RVA: 0x1BF0CDC Offset: 0x1BF0CDC VA: 0x1BF0CDC
	private void BuildShapes() { }

	// RVA: 0x1BF0DE8 Offset: 0x1BF0DE8 VA: 0x1BF0DE8
	private void RebuildResources() { }

	// RVA: 0x1BF0F0C Offset: 0x1BF0F0C VA: 0x1BF0F0C
	public Mesh RequestSphereMesh() { }

	// RVA: 0x1BF0F30 Offset: 0x1BF0F30 VA: 0x1BF0F30
	public Mesh RequestBoxMesh() { }

	// RVA: 0x1BF0F54 Offset: 0x1BF0F54 VA: 0x1BF0F54
	public Mesh RequestConeMesh() { }

	// RVA: 0x1BF0F78 Offset: 0x1BF0F78 VA: 0x1BF0F78
	public Mesh RequestPyramidMesh() { }

	// RVA: 0x1BEEA64 Offset: 0x1BEEA64 VA: 0x1BEEA64
	public void .ctor() { }

	// RVA: 0x1BF0F9C Offset: 0x1BF0F9C VA: 0x1BF0F9C
	private static void .cctor() { }
}

// Namespace: UnityEngine.Rendering
