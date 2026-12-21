// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 300007-300118

public class LayoutElement : UIBehaviour, ILayoutElement, ILayoutIgnorer // TypeDefIndex: 4774
{
	// Fields
	[SerializeField] // RVA: 0xDEB0AC Offset: 0xDEB0AC VA: 0xDEB0AC
	private bool m_IgnoreLayout; // 0x18
	[SerializeField] // RVA: 0xDEB0BC Offset: 0xDEB0BC VA: 0xDEB0BC
	private float m_MinWidth; // 0x1C
	[SerializeField] // RVA: 0xDEB0CC Offset: 0xDEB0CC VA: 0xDEB0CC
	private float m_MinHeight; // 0x20
	[SerializeField] // RVA: 0xDEB0DC Offset: 0xDEB0DC VA: 0xDEB0DC
	private float m_PreferredWidth; // 0x24
	[SerializeField] // RVA: 0xDEB0EC Offset: 0xDEB0EC VA: 0xDEB0EC
	private float m_PreferredHeight; // 0x28
	[SerializeField] // RVA: 0xDEB0FC Offset: 0xDEB0FC VA: 0xDEB0FC
	private float m_FlexibleWidth; // 0x2C
	[SerializeField] // RVA: 0xDEB10C Offset: 0xDEB10C VA: 0xDEB10C
	private float m_FlexibleHeight; // 0x30
	[SerializeField] // RVA: 0xDEB11C Offset: 0xDEB11C VA: 0xDEB11C
	private int m_LayoutPriority; // 0x34

	// Properties
	public virtual bool ignoreLayout { get; set; }
	public virtual float minWidth { get; set; }
	public virtual float minHeight { get; set; }
	public virtual float preferredWidth { get; set; }
	public virtual float preferredHeight { get; set; }
	public virtual float flexibleWidth { get; set; }
	public virtual float flexibleHeight { get; set; }
	public virtual int layoutPriority { get; set; }

	// Methods

	// RVA: 0x215F05C Offset: 0x215F05C VA: 0x215F05C Slot: 27
	public virtual bool get_ignoreLayout() { }

	// RVA: 0x215F064 Offset: 0x215F064 VA: 0x215F064 Slot: 28
	public virtual void set_ignoreLayout(bool value) { }

	// RVA: 0x215F19C Offset: 0x215F19C VA: 0x215F19C Slot: 29
	public virtual void CalculateLayoutInputHorizontal() { }

	// RVA: 0x215F1A0 Offset: 0x215F1A0 VA: 0x215F1A0 Slot: 30
	public virtual void CalculateLayoutInputVertical() { }

	// RVA: 0x215F1A4 Offset: 0x215F1A4 VA: 0x215F1A4 Slot: 31
	public virtual float get_minWidth() { }

	// RVA: 0x215F1AC Offset: 0x215F1AC VA: 0x215F1AC Slot: 32
	public virtual void set_minWidth(float value) { }

	// RVA: 0x215F228 Offset: 0x215F228 VA: 0x215F228 Slot: 33
	public virtual float get_minHeight() { }

	// RVA: 0x215F230 Offset: 0x215F230 VA: 0x215F230 Slot: 34
	public virtual void set_minHeight(float value) { }

	// RVA: 0x215F2AC Offset: 0x215F2AC VA: 0x215F2AC Slot: 35
	public virtual float get_preferredWidth() { }

	// RVA: 0x215F2B4 Offset: 0x215F2B4 VA: 0x215F2B4 Slot: 36
	public virtual void set_preferredWidth(float value) { }

	// RVA: 0x215F330 Offset: 0x215F330 VA: 0x215F330 Slot: 37
	public virtual float get_preferredHeight() { }

	// RVA: 0x215F338 Offset: 0x215F338 VA: 0x215F338 Slot: 38
	public virtual void set_preferredHeight(float value) { }

	// RVA: 0x215F3B4 Offset: 0x215F3B4 VA: 0x215F3B4 Slot: 39
	public virtual float get_flexibleWidth() { }

	// RVA: 0x215F3BC Offset: 0x215F3BC VA: 0x215F3BC Slot: 40
	public virtual void set_flexibleWidth(float value) { }

	// RVA: 0x215F438 Offset: 0x215F438 VA: 0x215F438 Slot: 41
	public virtual float get_flexibleHeight() { }

	// RVA: 0x215F440 Offset: 0x215F440 VA: 0x215F440 Slot: 42
	public virtual void set_flexibleHeight(float value) { }

	// RVA: 0x215F4BC Offset: 0x215F4BC VA: 0x215F4BC Slot: 43
	public virtual int get_layoutPriority() { }

	// RVA: 0x215F4C4 Offset: 0x215F4C4 VA: 0x215F4C4 Slot: 44
	public virtual void set_layoutPriority(int value) { }

	// RVA: 0x215F540 Offset: 0x215F540 VA: 0x215F540
	protected void .ctor() { }

	// RVA: 0x215F564 Offset: 0x215F564 VA: 0x215F564 Slot: 5
	protected override void OnEnable() { }

	// RVA: 0x215F58C Offset: 0x215F58C VA: 0x215F58C Slot: 12
	protected override void OnTransformParentChanged() { }

	// RVA: 0x215F590 Offset: 0x215F590 VA: 0x215F590 Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x215F5B8 Offset: 0x215F5B8 VA: 0x215F5B8 Slot: 13
	protected override void OnDidApplyAnimationProperties() { }

	// RVA: 0x215F5BC Offset: 0x215F5BC VA: 0x215F5BC Slot: 11
	protected override void OnBeforeTransformParentChanged() { }

	// RVA: 0x215F0E0 Offset: 0x215F0E0 VA: 0x215F0E0
	protected void SetDirty() { }
}

// Namespace: UnityEngine.UI
[DisallowMultipleComponent] // RVA: 0xDE9380 Offset: 0xDE9380 VA: 0xDE9380
[ExecuteAlways] // RVA: 0xDE9380 Offset: 0xDE9380 VA: 0xDE9380
[RequireComponent] // RVA: 0xDE9380 Offset: 0xDE9380 VA: 0xDE9380
