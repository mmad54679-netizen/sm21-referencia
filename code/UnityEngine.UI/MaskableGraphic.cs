// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 300638-300736

public abstract class MaskableGraphic : Graphic, IClippable, IMaskable, IMaterialModifier // TypeDefIndex: 4784
{
	// Fields
	protected bool m_ShouldRecalculateStencil; // 0x89
	protected Material m_MaskMaterial; // 0x90
	private RectMask2D m_ParentMask; // 0x98
	[SerializeField] // RVA: 0xDEB15C Offset: 0xDEB15C VA: 0xDEB15C
	private bool m_Maskable; // 0xA0
	private bool m_IsMaskingGraphic; // 0xA1
	[EditorBrowsableAttribute] // RVA: 0xDEB16C Offset: 0xDEB16C VA: 0xDEB16C
	[ObsoleteAttribute] // RVA: 0xDEB16C Offset: 0xDEB16C VA: 0xDEB16C
	protected bool m_IncludeForMasking; // 0xA2
	[SerializeField] // RVA: 0xDEB1C0 Offset: 0xDEB1C0 VA: 0xDEB1C0
	private MaskableGraphic.CullStateChangedEvent m_OnCullStateChanged; // 0xA8
	[EditorBrowsableAttribute] // RVA: 0xDEB1D0 Offset: 0xDEB1D0 VA: 0xDEB1D0
	[ObsoleteAttribute] // RVA: 0xDEB1D0 Offset: 0xDEB1D0 VA: 0xDEB1D0
	protected bool m_ShouldRecalculate; // 0xB0
	protected int m_StencilValue; // 0xB4
	private readonly Vector3[] m_Corners; // 0xB8

	// Properties
	public MaskableGraphic.CullStateChangedEvent onCullStateChanged { get; set; }
	public bool maskable { get; set; }
	public bool isMaskingGraphic { get; set; }
	private Rect rootCanvasRect { get; }

	// Methods

	// RVA: 0x2164BB0 Offset: 0x2164BB0 VA: 0x2164BB0
	public MaskableGraphic.CullStateChangedEvent get_onCullStateChanged() { }

	// RVA: 0x2164BB8 Offset: 0x2164BB8 VA: 0x2164BB8
	public void set_onCullStateChanged(MaskableGraphic.CullStateChangedEvent value) { }

	// RVA: 0x2164BC0 Offset: 0x2164BC0 VA: 0x2164BC0
	public bool get_maskable() { }

	// RVA: 0x2164BC8 Offset: 0x2164BC8 VA: 0x2164BC8
	public void set_maskable(bool value) { }

	// RVA: 0x2164C00 Offset: 0x2164C00 VA: 0x2164C00
	public bool get_isMaskingGraphic() { }

	// RVA: 0x216354C Offset: 0x216354C VA: 0x216354C
	public void set_isMaskingGraphic(bool value) { }

	// RVA: 0x2164C08 Offset: 0x2164C08 VA: 0x2164C08 Slot: 58
	public virtual Material GetModifiedMaterial(Material baseMaterial) { }

	// RVA: 0x2164D20 Offset: 0x2164D20 VA: 0x2164D20 Slot: 59
	public virtual void Cull(Rect clipRect, bool validRect) { }

	// RVA: 0x21650D0 Offset: 0x21650D0 VA: 0x21650D0
	private void UpdateCull(bool cull) { }

	// RVA: 0x21651B4 Offset: 0x21651B4 VA: 0x21651B4 Slot: 60
	public virtual void SetClipRect(Rect clipRect, bool validRect) { }

	// RVA: 0x2165230 Offset: 0x2165230 VA: 0x2165230 Slot: 61
	public virtual void SetClipSoftness(Vector2 clipSoftness) { }

	// RVA: 0x216526C Offset: 0x216526C VA: 0x216526C Slot: 5
	protected override void OnEnable() { }

	// RVA: 0x2165438 Offset: 0x2165438 VA: 0x2165438 Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x21654F4 Offset: 0x21654F4 VA: 0x21654F4 Slot: 12
	protected override void OnTransformParentChanged() { }

	[EditorBrowsableAttribute] // RVA: 0xDED060 Offset: 0xDED060 VA: 0xDED060
	[ObsoleteAttribute] // RVA: 0xDED060 Offset: 0xDED060 VA: 0xDED060
	// RVA: 0x2165554 Offset: 0x2165554 VA: 0x2165554 Slot: 62
	public virtual void ParentMaskStateChanged() { }

	// RVA: 0x2165558 Offset: 0x2165558 VA: 0x2165558 Slot: 15
	protected override void OnCanvasHierarchyChanged() { }

	// RVA: 0x2164D80 Offset: 0x2164D80 VA: 0x2164D80
	private Rect get_rootCanvasRect() { }

	// RVA: 0x21652CC Offset: 0x21652CC VA: 0x21652CC
	private void UpdateClipParent() { }

	// RVA: 0x2165848 Offset: 0x2165848 VA: 0x2165848 Slot: 63
	public virtual void RecalculateClipping() { }

	// RVA: 0x216584C Offset: 0x216584C VA: 0x216584C Slot: 64
	public virtual void RecalculateMasking() { }

	// RVA: 0x21658D8 Offset: 0x21658D8 VA: 0x21658D8
	protected void .ctor() { }

	// RVA: 0x21659DC Offset: 0x21659DC VA: 0x21659DC Slot: 50
	private GameObject UnityEngine.UI.IClippable.get_gameObject() { }
}

// Namespace: 
[Serializable]
