// namespace: Obi
// kind: class
// source: dump.cs lines 407298-407326

public class ObiParticleGroup : ScriptableObject // TypeDefIndex: 7519
{
	// Fields
	public List<int> particleIndices; // 0x18
	public ObiActorBlueprint m_Blueprint; // 0x20

	// Properties
	public ObiActorBlueprint blueprint { get; }
	public int Count { get; }

	// Methods

	// RVA: 0x1C79C7C Offset: 0x1C79C7C VA: 0x1C79C7C
	public ObiActorBlueprint get_blueprint() { }

	// RVA: 0x1C79C84 Offset: 0x1C79C84 VA: 0x1C79C84
	public void SetSourceBlueprint(ObiActorBlueprint blueprint) { }

	// RVA: 0x1C784F4 Offset: 0x1C784F4 VA: 0x1C784F4
	public int get_Count() { }

	// RVA: 0x1C79C8C Offset: 0x1C79C8C VA: 0x1C79C8C
	public bool ContainsParticle(int index) { }

	// RVA: 0x1C79CF4 Offset: 0x1C79CF4 VA: 0x1C79CF4
	public void .ctor() { }
}

// Namespace: Obi
