// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 299845-299929

public abstract class HorizontalOrVerticalLayoutGroup : LayoutGroup // TypeDefIndex: 4768
{
	// Fields
	[SerializeField] // RVA: 0xDEB03C Offset: 0xDEB03C VA: 0xDEB03C
	protected float m_Spacing; // 0x58
	[SerializeField] // RVA: 0xDEB04C Offset: 0xDEB04C VA: 0xDEB04C
	protected bool m_ChildForceExpandWidth; // 0x5C
	[SerializeField] // RVA: 0xDEB05C Offset: 0xDEB05C VA: 0xDEB05C
	protected bool m_ChildForceExpandHeight; // 0x5D
	[SerializeField] // RVA: 0xDEB06C Offset: 0xDEB06C VA: 0xDEB06C
	protected bool m_ChildControlWidth; // 0x5E
	[SerializeField] // RVA: 0xDEB07C Offset: 0xDEB07C VA: 0xDEB07C
	protected bool m_ChildControlHeight; // 0x5F
	[SerializeField] // RVA: 0xDEB08C Offset: 0xDEB08C VA: 0xDEB08C
	protected bool m_ChildScaleWidth; // 0x60
	[SerializeField] // RVA: 0xDEB09C Offset: 0xDEB09C VA: 0xDEB09C
	protected bool m_ChildScaleHeight; // 0x61

	// Properties
	public float spacing { get; set; }
	public bool childForceExpandWidth { get; set; }
	public bool childForceExpandHeight { get; set; }
	public bool childControlWidth { get; set; }
	public bool childControlHeight { get; set; }
	public bool childScaleWidth { get; set; }
	public bool childScaleHeight { get; set; }

	// Methods

	// RVA: 0x2092A80 Offset: 0x2092A80 VA: 0x2092A80
	public float get_spacing() { }

	// RVA: 0x2092A88 Offset: 0x2092A88 VA: 0x2092A88
	public void set_spacing(float value) { }

	// RVA: 0x2092AEC Offset: 0x2092AEC VA: 0x2092AEC
	public bool get_childForceExpandWidth() { }

	// RVA: 0x2092AF4 Offset: 0x2092AF4 VA: 0x2092AF4
	public void set_childForceExpandWidth(bool value) { }

	// RVA: 0x2092B58 Offset: 0x2092B58 VA: 0x2092B58
	public bool get_childForceExpandHeight() { }

	// RVA: 0x2092B60 Offset: 0x2092B60 VA: 0x2092B60
	public void set_childForceExpandHeight(bool value) { }

	// RVA: 0x2092BC4 Offset: 0x2092BC4 VA: 0x2092BC4
	public bool get_childControlWidth() { }

	// RVA: 0x2092BCC Offset: 0x2092BCC VA: 0x2092BCC
	public void set_childControlWidth(bool value) { }

	// RVA: 0x2092C30 Offset: 0x2092C30 VA: 0x2092C30
	public bool get_childControlHeight() { }

	// RVA: 0x2092C38 Offset: 0x2092C38 VA: 0x2092C38
	public void set_childControlHeight(bool value) { }

	// RVA: 0x2092C9C Offset: 0x2092C9C VA: 0x2092C9C
	public bool get_childScaleWidth() { }

	// RVA: 0x2092CA4 Offset: 0x2092CA4 VA: 0x2092CA4
	public void set_childScaleWidth(bool value) { }

	// RVA: 0x2092D08 Offset: 0x2092D08 VA: 0x2092D08
	public bool get_childScaleHeight() { }

	// RVA: 0x2092D10 Offset: 0x2092D10 VA: 0x2092D10
	public void set_childScaleHeight(bool value) { }

	// RVA: 0x20921F8 Offset: 0x20921F8 VA: 0x20921F8
	protected void CalcAlongAxis(int axis, bool isVertical) { }

	// RVA: 0x20924A8 Offset: 0x20924A8 VA: 0x20924A8
	protected void SetChildrenAlongAxis(int axis, bool isVertical) { }

	// RVA: 0x2092D74 Offset: 0x2092D74 VA: 0x2092D74
	private void GetChildSizes(RectTransform child, int axis, bool controlSize, bool childForceExpand, out float min, out float preferred, out float flexible) { }

	// RVA: 0x20921B8 Offset: 0x20921B8 VA: 0x20921B8
	protected void .ctor() { }
}

// Namespace: UnityEngine.UI
