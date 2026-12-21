// namespace: UnityEngine.UI
// kind: struct
// source: dump.cs lines 296958-297056

public struct ColorBlock : IEquatable<ColorBlock> // TypeDefIndex: 4709
{
	// Fields
	[FormerlySerializedAsAttribute] // RVA: 0xDEA05C Offset: 0xDEA05C VA: 0xDEA05C
	[SerializeField] // RVA: 0xDEA05C Offset: 0xDEA05C VA: 0xDEA05C
	private Color m_NormalColor; // 0x0
	[FormerlySerializedAsAttribute] // RVA: 0xDEA0A8 Offset: 0xDEA0A8 VA: 0xDEA0A8
	[SerializeField] // RVA: 0xDEA0A8 Offset: 0xDEA0A8 VA: 0xDEA0A8
	private Color m_HighlightedColor; // 0x10
	[FormerlySerializedAsAttribute] // RVA: 0xDEA0F4 Offset: 0xDEA0F4 VA: 0xDEA0F4
	[SerializeField] // RVA: 0xDEA0F4 Offset: 0xDEA0F4 VA: 0xDEA0F4
	private Color m_PressedColor; // 0x20
	[FormerlySerializedAsAttribute] // RVA: 0xDEA140 Offset: 0xDEA140 VA: 0xDEA140
	[SerializeField] // RVA: 0xDEA140 Offset: 0xDEA140 VA: 0xDEA140
	private Color m_SelectedColor; // 0x30
	[FormerlySerializedAsAttribute] // RVA: 0xDEA18C Offset: 0xDEA18C VA: 0xDEA18C
	[SerializeField] // RVA: 0xDEA18C Offset: 0xDEA18C VA: 0xDEA18C
	private Color m_DisabledColor; // 0x40
	[RangeAttribute] // RVA: 0xDEA1D8 Offset: 0xDEA1D8 VA: 0xDEA1D8
	[SerializeField] // RVA: 0xDEA1D8 Offset: 0xDEA1D8 VA: 0xDEA1D8
	private float m_ColorMultiplier; // 0x50
	[FormerlySerializedAsAttribute] // RVA: 0xDEA218 Offset: 0xDEA218 VA: 0xDEA218
	[SerializeField] // RVA: 0xDEA218 Offset: 0xDEA218 VA: 0xDEA218
	private float m_FadeDuration; // 0x54

	// Properties
	public Color normalColor { get; set; }
	public Color highlightedColor { get; set; }
	public Color pressedColor { get; set; }
	public Color selectedColor { get; set; }
	public Color disabledColor { get; set; }
	public float colorMultiplier { get; set; }
	public float fadeDuration { get; set; }
	public static ColorBlock defaultColorBlock { get; }

	// Methods

	// RVA: 0xF3C7BC Offset: 0xF3C7BC VA: 0xF3C7BC
	public Color get_normalColor() { }

	// RVA: 0xF3C7C8 Offset: 0xF3C7C8 VA: 0xF3C7C8
	public void set_normalColor(Color value) { }

	// RVA: 0xF3C7D4 Offset: 0xF3C7D4 VA: 0xF3C7D4
	public Color get_highlightedColor() { }

	// RVA: 0xF3C7E0 Offset: 0xF3C7E0 VA: 0xF3C7E0
	public void set_highlightedColor(Color value) { }

	// RVA: 0xF3C7EC Offset: 0xF3C7EC VA: 0xF3C7EC
	public Color get_pressedColor() { }

	// RVA: 0xF3C7F8 Offset: 0xF3C7F8 VA: 0xF3C7F8
	public void set_pressedColor(Color value) { }

	// RVA: 0xF3C804 Offset: 0xF3C804 VA: 0xF3C804
	public Color get_selectedColor() { }

	// RVA: 0xF3C810 Offset: 0xF3C810 VA: 0xF3C810
	public void set_selectedColor(Color value) { }

	// RVA: 0xF3C81C Offset: 0xF3C81C VA: 0xF3C81C
	public Color get_disabledColor() { }

	// RVA: 0xF3C828 Offset: 0xF3C828 VA: 0xF3C828
	public void set_disabledColor(Color value) { }

	// RVA: 0xF3C834 Offset: 0xF3C834 VA: 0xF3C834
	public float get_colorMultiplier() { }

	// RVA: 0xF3C83C Offset: 0xF3C83C VA: 0xF3C83C
	public void set_colorMultiplier(float value) { }

	// RVA: 0xF3C844 Offset: 0xF3C844 VA: 0xF3C844
	public float get_fadeDuration() { }

	// RVA: 0xF3C84C Offset: 0xF3C84C VA: 0xF3C84C
	public void set_fadeDuration(float value) { }

	// RVA: 0x1A6BDD0 Offset: 0x1A6BDD0 VA: 0x1A6BDD0
	public static ColorBlock get_defaultColorBlock() { }

	// RVA: 0xF3C854 Offset: 0xF3C854 VA: 0xF3C854 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF3C85C Offset: 0xF3C85C VA: 0xF3C85C Slot: 4
	public bool Equals(ColorBlock other) { }

	// RVA: 0x1A6C0FC Offset: 0x1A6C0FC VA: 0x1A6C0FC
	public static bool op_Equality(ColorBlock point1, ColorBlock point2) { }

	// RVA: 0x1A6C13C Offset: 0x1A6C13C VA: 0x1A6C13C
	public static bool op_Inequality(ColorBlock point1, ColorBlock point2) { }

	// RVA: 0xF3C89C Offset: 0xF3C89C VA: 0xF3C89C Slot: 2
	public override int GetHashCode() { }
}

// Namespace: UnityEngine.UI
