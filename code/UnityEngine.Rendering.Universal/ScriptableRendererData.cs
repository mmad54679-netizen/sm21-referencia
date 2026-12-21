// namespace: UnityEngine.Rendering.Universal
// kind: class
// source: dump.cs lines 343687-343735

public abstract class ScriptableRendererData : ScriptableObject // TypeDefIndex: 5813
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE0062C Offset: 0xE0062C VA: 0xE0062C
	private bool <isInvalidated>k__BackingField; // 0x18
	[SerializeField] // RVA: 0xE0063C Offset: 0xE0063C VA: 0xE0063C
	internal List<ScriptableRendererFeature> m_RendererFeatures; // 0x20
	[SerializeField] // RVA: 0xE0064C Offset: 0xE0064C VA: 0xE0064C
	internal List<long> m_RendererFeatureMap; // 0x28

	// Properties
	internal bool isInvalidated { get; set; }
	public List<ScriptableRendererFeature> rendererFeatures { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE01CD0 Offset: 0xE01CD0 VA: 0xE01CD0
	// RVA: 0x229A7C0 Offset: 0x229A7C0 VA: 0x229A7C0
	internal bool get_isInvalidated() { }

	[CompilerGeneratedAttribute] // RVA: 0xE01CE0 Offset: 0xE01CE0 VA: 0xE01CE0
	// RVA: 0x229A7C8 Offset: 0x229A7C8 VA: 0x229A7C8
	internal void set_isInvalidated(bool value) { }

	// RVA: -1 Offset: -1 Slot: 4
	protected abstract ScriptableRenderer Create();

	// RVA: 0x229A7D4 Offset: 0x229A7D4 VA: 0x229A7D4
	public List<ScriptableRendererFeature> get_rendererFeatures() { }

	// RVA: 0x229A7DC Offset: 0x229A7DC VA: 0x229A7DC
	public void SetDirty() { }

	// RVA: 0x229A7E8 Offset: 0x229A7E8 VA: 0x229A7E8
	internal ScriptableRenderer InternalCreateRenderer() { }

	// RVA: 0x229A7F8 Offset: 0x229A7F8 VA: 0x229A7F8 Slot: 5
	protected virtual void OnValidate() { }

	// RVA: 0x229A804 Offset: 0x229A804 VA: 0x229A804 Slot: 6
	protected virtual void OnEnable() { }

	// RVA: 0x229A810 Offset: 0x229A810 VA: 0x229A810
	protected void .ctor() { }
}

// Namespace: UnityEngine.Rendering.Universal
[ExcludeFromPresetAttribute] // RVA: 0xDFEA18 Offset: 0xDFEA18 VA: 0xDFEA18
[MovedFromAttribute] // RVA: 0xDFEA18 Offset: 0xDFEA18 VA: 0xDFEA18
