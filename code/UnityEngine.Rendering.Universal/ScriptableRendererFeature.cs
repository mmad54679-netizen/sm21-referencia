// namespace: UnityEngine.Rendering.Universal
// kind: class
// source: dump.cs lines 343736-343770

public abstract class ScriptableRendererFeature : ScriptableObject // TypeDefIndex: 5814
{
	// Fields
	[SerializeField] // RVA: 0xE0065C Offset: 0xE0065C VA: 0xE0065C
	[HideInInspector] // RVA: 0xE0065C Offset: 0xE0065C VA: 0xE0065C
	private bool m_Active; // 0x18

	// Properties
	public bool isActive { get; }

	// Methods

	// RVA: 0x229A8B0 Offset: 0x229A8B0 VA: 0x229A8B0
	public bool get_isActive() { }

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void Create();

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData);

	// RVA: 0x229A8B8 Offset: 0x229A8B8 VA: 0x229A8B8
	private void OnEnable() { }

	// RVA: 0x229A8C4 Offset: 0x229A8C4 VA: 0x229A8C4
	private void OnValidate() { }

	// RVA: 0x229A8D0 Offset: 0x229A8D0 VA: 0x229A8D0
	public void SetActive(bool active) { }

	// RVA: 0x229A8DC Offset: 0x229A8DC VA: 0x229A8DC
	protected void .ctor() { }
}

// Namespace: UnityEngine.Rendering.Universal
