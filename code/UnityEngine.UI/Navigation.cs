// namespace: UnityEngine.UI
// kind: struct
// source: dump.cs lines 300780-300842

public struct Navigation : IEquatable<Navigation> // TypeDefIndex: 4789
{
	// Fields
	[SerializeField] // RVA: 0xDEB224 Offset: 0xDEB224 VA: 0xDEB224
	private Navigation.Mode m_Mode; // 0x0
	[SerializeField] // RVA: 0xDEB234 Offset: 0xDEB234 VA: 0xDEB234
	private Selectable m_SelectOnUp; // 0x8
	[SerializeField] // RVA: 0xDEB244 Offset: 0xDEB244 VA: 0xDEB244
	private Selectable m_SelectOnDown; // 0x10
	[SerializeField] // RVA: 0xDEB254 Offset: 0xDEB254 VA: 0xDEB254
	private Selectable m_SelectOnLeft; // 0x18
	[SerializeField] // RVA: 0xDEB264 Offset: 0xDEB264 VA: 0xDEB264
	private Selectable m_SelectOnRight; // 0x20

	// Properties
	public Navigation.Mode mode { get; set; }
	public Selectable selectOnUp { get; set; }
	public Selectable selectOnDown { get; set; }
	public Selectable selectOnLeft { get; set; }
	public Selectable selectOnRight { get; set; }
	public static Navigation defaultNavigation { get; }

	// Methods

	// RVA: 0xF4F6F0 Offset: 0xF4F6F0 VA: 0xF4F6F0
	public Navigation.Mode get_mode() { }

	// RVA: 0xF4F6F8 Offset: 0xF4F6F8 VA: 0xF4F6F8
	public void set_mode(Navigation.Mode value) { }

	// RVA: 0xF4F700 Offset: 0xF4F700 VA: 0xF4F700
	public Selectable get_selectOnUp() { }

	// RVA: 0xF4F708 Offset: 0xF4F708 VA: 0xF4F708
	public void set_selectOnUp(Selectable value) { }

	// RVA: 0xF4F710 Offset: 0xF4F710 VA: 0xF4F710
	public Selectable get_selectOnDown() { }

	// RVA: 0xF4F718 Offset: 0xF4F718 VA: 0xF4F718
	public void set_selectOnDown(Selectable value) { }

	// RVA: 0xF4F720 Offset: 0xF4F720 VA: 0xF4F720
	public Selectable get_selectOnLeft() { }

	// RVA: 0xF4F728 Offset: 0xF4F728 VA: 0xF4F728
	public void set_selectOnLeft(Selectable value) { }

	// RVA: 0xF4F730 Offset: 0xF4F730 VA: 0xF4F730
	public Selectable get_selectOnRight() { }

	// RVA: 0xF4F738 Offset: 0xF4F738 VA: 0xF4F738
	public void set_selectOnRight(Selectable value) { }

	// RVA: 0x2165DEC Offset: 0x2165DEC VA: 0x2165DEC
	public static Navigation get_defaultNavigation() { }

	// RVA: 0xF4F740 Offset: 0xF4F740 VA: 0xF4F740 Slot: 4
	public bool Equals(Navigation other) { }
}

// Namespace: 
[FlagsAttribute] // RVA: 0xDE9E08 Offset: 0xDE9E08 VA: 0xDE9E08
