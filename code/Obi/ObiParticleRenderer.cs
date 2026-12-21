// namespace: Obi
// kind: class
// source: dump.cs lines 411547-411592

public class ObiParticleRenderer : MonoBehaviour // TypeDefIndex: 7609
{
	// Fields
	private static ProfilerMarker m_DrawParticlesPerfMarker; // 0x0
	public bool render; // 0x18
	public Shader shader; // 0x20
	public Color particleColor; // 0x28
	public float radiusScale; // 0x38
	private Material material; // 0x40
	private ParticleImpostorRendering impostors; // 0x48

	// Properties
	public IEnumerable<Mesh> ParticleMeshes { get; }
	public Material ParticleMaterial { get; }

	// Methods

	// RVA: 0x1C7A8B4 Offset: 0x1C7A8B4 VA: 0x1C7A8B4
	public IEnumerable<Mesh> get_ParticleMeshes() { }

	// RVA: 0x1C7A8D0 Offset: 0x1C7A8D0 VA: 0x1C7A8D0
	public Material get_ParticleMaterial() { }

	// RVA: 0x1C7A8D8 Offset: 0x1C7A8D8 VA: 0x1C7A8D8
	public void OnEnable() { }

	// RVA: 0x1C7A99C Offset: 0x1C7A99C VA: 0x1C7A99C
	public void OnDisable() { }

	// RVA: 0x1C7AA80 Offset: 0x1C7AA80 VA: 0x1C7AA80
	private void CreateMaterialIfNeeded() { }

	// RVA: 0x1C7AC34 Offset: 0x1C7AC34 VA: 0x1C7AC34
	private void DrawParticles(ObiActor actor) { }

	// RVA: 0x1C7ADC0 Offset: 0x1C7ADC0 VA: 0x1C7ADC0
	private void DrawParticles() { }

	// RVA: 0x1C7B168 Offset: 0x1C7B168 VA: 0x1C7B168
	public void .ctor() { }

	// RVA: 0x1C7B1AC Offset: 0x1C7B1AC VA: 0x1C7B1AC
	private static void .cctor() { }
}

// Namespace: Obi
