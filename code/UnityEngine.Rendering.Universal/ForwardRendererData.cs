// namespace: UnityEngine.Rendering.Universal
// kind: class
// source: dump.cs lines 342379-342438

public class ForwardRendererData : ScriptableRendererData // TypeDefIndex: 5767
{
	// Fields
	[ReloadAttribute] // RVA: 0xDFF580 Offset: 0xDFF580 VA: 0xDFF580
	public PostProcessData postProcessData; // 0x30
	public ForwardRendererData.ShaderResources shaders; // 0x38
	[SerializeField] // RVA: 0xDFF5BC Offset: 0xDFF5BC VA: 0xDFF5BC
	private LayerMask m_OpaqueLayerMask; // 0x40
	[SerializeField] // RVA: 0xDFF5CC Offset: 0xDFF5CC VA: 0xDFF5CC
	private LayerMask m_TransparentLayerMask; // 0x44
	[SerializeField] // RVA: 0xDFF5DC Offset: 0xDFF5DC VA: 0xDFF5DC
	private StencilStateData m_DefaultStencilState; // 0x48
	[SerializeField] // RVA: 0xDFF5EC Offset: 0xDFF5EC VA: 0xDFF5EC
	private bool m_ShadowTransparentReceive; // 0x50

	// Properties
	public LayerMask opaqueLayerMask { get; set; }
	public LayerMask transparentLayerMask { get; set; }
	public StencilStateData defaultStencilState { get; set; }
	public bool shadowTransparentReceive { get; set; }

	// Methods

	// RVA: 0x1BB94DC Offset: 0x1BB94DC VA: 0x1BB94DC Slot: 4
	protected override ScriptableRenderer Create() { }

	// RVA: 0x1BB953C Offset: 0x1BB953C VA: 0x1BB953C
	public LayerMask get_opaqueLayerMask() { }

	// RVA: 0x1BB9544 Offset: 0x1BB9544 VA: 0x1BB9544
	public void set_opaqueLayerMask(LayerMask value) { }

	// RVA: 0x1BB9570 Offset: 0x1BB9570 VA: 0x1BB9570
	public LayerMask get_transparentLayerMask() { }

	// RVA: 0x1BB9578 Offset: 0x1BB9578 VA: 0x1BB9578
	public void set_transparentLayerMask(LayerMask value) { }

	// RVA: 0x1BB95A4 Offset: 0x1BB95A4 VA: 0x1BB95A4
	public StencilStateData get_defaultStencilState() { }

	// RVA: 0x1BB95AC Offset: 0x1BB95AC VA: 0x1BB95AC
	public void set_defaultStencilState(StencilStateData value) { }

	// RVA: 0x1BB95D8 Offset: 0x1BB95D8 VA: 0x1BB95D8
	public bool get_shadowTransparentReceive() { }

	// RVA: 0x1BB95E0 Offset: 0x1BB95E0 VA: 0x1BB95E0
	public void set_shadowTransparentReceive(bool value) { }

	// RVA: 0x1BB9610 Offset: 0x1BB9610 VA: 0x1BB9610 Slot: 6
	protected override void OnEnable() { }

	// RVA: 0x1BB9618 Offset: 0x1BB9618 VA: 0x1BB9618
	public void .ctor() { }
}

// Namespace: 
[ReloadGroupAttribute] // RVA: 0xDFF274 Offset: 0xDFF274 VA: 0xDFF274
[Serializable]
