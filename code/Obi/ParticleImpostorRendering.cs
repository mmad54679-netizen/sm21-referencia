// namespace: Obi
// kind: class
// source: dump.cs lines 411593-411636

public class ParticleImpostorRendering // TypeDefIndex: 7610
{
	// Fields
	private static ProfilerMarker m_ParticlesToMeshPerfMarker; // 0x0
	private List<Mesh> meshes; // 0x10
	private List<Vector3> vertices; // 0x18
	private List<Vector3> normals; // 0x20
	private List<Color> colors; // 0x28
	private List<int> triangles; // 0x30
	private List<Vector4> anisotropy1; // 0x38
	private List<Vector4> anisotropy2; // 0x40
	private List<Vector4> anisotropy3; // 0x48
	private int particlesPerDrawcall; // 0x50
	private int drawcallCount; // 0x54
	private Vector3 particleOffset0; // 0x58
	private Vector3 particleOffset1; // 0x64
	private Vector3 particleOffset2; // 0x70
	private Vector3 particleOffset3; // 0x7C

	// Properties
	public IEnumerable<Mesh> Meshes { get; }

	// Methods

	// RVA: 0x232AF48 Offset: 0x232AF48 VA: 0x232AF48
	public IEnumerable<Mesh> get_Meshes() { }

	// RVA: 0x232AFA0 Offset: 0x232AFA0 VA: 0x232AFA0
	private void Apply(Mesh mesh) { }

	// RVA: 0x232B054 Offset: 0x232B054 VA: 0x232B054
	public void ClearMeshes() { }

	// RVA: 0x232B184 Offset: 0x232B184 VA: 0x232B184
	public void UpdateMeshes(IObiParticleCollection collection) { }

	// RVA: 0x232BDA4 Offset: 0x232BDA4 VA: 0x232BDA4
	public void .ctor() { }

	// RVA: 0x232BFFC Offset: 0x232BFFC VA: 0x232BFFC
	private static void .cctor() { }
}

// Namespace: Obi
