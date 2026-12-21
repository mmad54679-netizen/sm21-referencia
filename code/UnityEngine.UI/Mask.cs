// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 300555-300607

public class Mask : UIBehaviour, ICanvasRaycastFilter, IMaterialModifier // TypeDefIndex: 4782
{
	// Fields
	private RectTransform m_RectTransform; // 0x18
	[SerializeField] // RVA: 0xDEB14C Offset: 0xDEB14C VA: 0xDEB14C
	private bool m_ShowMaskGraphic; // 0x20
	private Graphic m_Graphic; // 0x28
	private Material m_MaskMaterial; // 0x30
	private Material m_UnmaskMaterial; // 0x38

	// Properties
	public RectTransform rectTransform { get; }
	public bool showMaskGraphic { get; set; }
	public Graphic graphic { get; }

	// Methods

	// RVA: 0x2163198 Offset: 0x2163198 VA: 0x2163198
	public RectTransform get_rectTransform() { }

	// RVA: 0x21631F8 Offset: 0x21631F8 VA: 0x21631F8
	public bool get_showMaskGraphic() { }

	// RVA: 0x2163200 Offset: 0x2163200 VA: 0x2163200
	public void set_showMaskGraphic(bool value) { }

	// RVA: 0x21632D8 Offset: 0x21632D8 VA: 0x21632D8
	public Graphic get_graphic() { }

	// RVA: 0x2163338 Offset: 0x2163338 VA: 0x2163338
	protected void .ctor() { }

	// RVA: 0x2163348 Offset: 0x2163348 VA: 0x2163348 Slot: 19
	public virtual bool MaskEnabled() { }

	[ObsoleteAttribute] // RVA: 0xDED028 Offset: 0xDED028 VA: 0xDED028
	// RVA: 0x21633E8 Offset: 0x21633E8 VA: 0x21633E8 Slot: 20
	public virtual void OnSiblingGraphicEnabledDisabled() { }

	// RVA: 0x21633EC Offset: 0x21633EC VA: 0x21633EC Slot: 5
	protected override void OnEnable() { }

	// RVA: 0x21637BC Offset: 0x21637BC VA: 0x21637BC Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x2163980 Offset: 0x2163980 VA: 0x2163980 Slot: 21
	public virtual bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera) { }

	// RVA: 0x2163A48 Offset: 0x2163A48 VA: 0x2163A48 Slot: 22
	public virtual Material GetModifiedMaterial(Material baseMaterial) { }
}

// Namespace: UnityEngine.UI
