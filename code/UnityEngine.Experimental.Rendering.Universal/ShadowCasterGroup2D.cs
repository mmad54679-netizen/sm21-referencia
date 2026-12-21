// namespace: UnityEngine.Experimental.Rendering.Universal
// kind: class
// source: dump.cs lines 346625-346650

public abstract class ShadowCasterGroup2D : MonoBehaviour // TypeDefIndex: 5886
{
	// Fields
	[SerializeField] // RVA: 0xE011FC Offset: 0xE011FC VA: 0xE011FC
	internal int m_ShadowGroup; // 0x18
	private List<ShadowCaster2D> m_ShadowCasters; // 0x20

	// Methods

	// RVA: 0x1BB2E00 Offset: 0x1BB2E00 VA: 0x1BB2E00
	public List<ShadowCaster2D> GetShadowCasters() { }

	// RVA: 0x1BB2E08 Offset: 0x1BB2E08 VA: 0x1BB2E08
	public int GetShadowGroup() { }

	// RVA: 0x1BB2E10 Offset: 0x1BB2E10 VA: 0x1BB2E10
	public void RegisterShadowCaster2D(ShadowCaster2D shadowCaster2D) { }

	// RVA: 0x1BB2EA8 Offset: 0x1BB2EA8 VA: 0x1BB2EA8
	public void UnregisterShadowCaster2D(ShadowCaster2D shadowCaster2D) { }

	// RVA: 0x1BB2DF8 Offset: 0x1BB2DF8 VA: 0x1BB2DF8
	protected void .ctor() { }
}

// Namespace: UnityEngine.Experimental.Rendering.Universal
