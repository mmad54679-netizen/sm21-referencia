// namespace: Obi
// kind: class
// source: dump.cs lines 411511-411546

public class ObiInstancedParticleRenderer : MonoBehaviour // TypeDefIndex: 7608
{
	// Fields
	private static ProfilerMarker m_DrawParticlesPerfMarker; // 0x0
	public bool render; // 0x18
	public Mesh mesh; // 0x20
	public Material material; // 0x28
	public Vector3 instanceScale; // 0x30
	private List<Matrix4x4> matrices; // 0x40
	private List<Vector4> colors; // 0x48
	private MaterialPropertyBlock mpb; // 0x50
	private int meshesPerBatch; // 0x58
	private int batchCount; // 0x5C

	// Methods

	// RVA: 0x199B5E8 Offset: 0x199B5E8 VA: 0x199B5E8
	public void OnEnable() { }

	// RVA: 0x199B68C Offset: 0x199B68C VA: 0x199B68C
	public void OnDisable() { }

	// RVA: 0x199B730 Offset: 0x199B730 VA: 0x199B730
	private void DrawParticles(ObiActor actor) { }

	// RVA: 0x199BDB4 Offset: 0x199BDB4 VA: 0x199BDB4
	public void .ctor() { }

	// RVA: 0x199BE84 Offset: 0x199BE84 VA: 0x199BE84
	private static void .cctor() { }
}

// Namespace: Obi
[AddComponentMenu] // RVA: 0xE26010 Offset: 0xE26010 VA: 0xE26010
[ExecuteInEditMode] // RVA: 0xE26010 Offset: 0xE26010 VA: 0xE26010
[RequireComponent] // RVA: 0xE26010 Offset: 0xE26010 VA: 0xE26010
