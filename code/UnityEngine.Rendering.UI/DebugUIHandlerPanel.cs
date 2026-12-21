// namespace: UnityEngine.Rendering.UI
// kind: class
// source: dump.cs lines 317587-317622

public class DebugUIHandlerPanel : MonoBehaviour // TypeDefIndex: 5233
{
	// Fields
	public Text nameLabel; // 0x18
	public ScrollRect scrollRect; // 0x20
	public RectTransform viewport; // 0x28
	private RectTransform m_ScrollTransform; // 0x30
	private RectTransform m_ContentTransform; // 0x38
	private RectTransform m_MaskTransform; // 0x40
	protected internal DebugUI.Panel m_Panel; // 0x48

	// Methods

	// RVA: 0x1DC524C Offset: 0x1DC524C VA: 0x1DC524C
	private void OnEnable() { }

	// RVA: 0x1DC1470 Offset: 0x1DC1470 VA: 0x1DC1470
	internal void SetPanel(DebugUI.Panel panel) { }

	// RVA: 0x1DC52F4 Offset: 0x1DC52F4 VA: 0x1DC52F4
	internal DebugUI.Panel GetPanel() { }

	// RVA: 0x1DC0C84 Offset: 0x1DC0C84 VA: 0x1DC0C84
	internal void ScrollTo(DebugUIHandlerWidget target) { }

	// RVA: 0x1DC52FC Offset: 0x1DC52FC VA: 0x1DC52FC
	private float GetYPosInScroll(RectTransform target) { }

	// RVA: 0x1DC1C9C Offset: 0x1DC1C9C VA: 0x1DC1C9C
	internal DebugUIHandlerWidget GetFirstItem() { }

	// RVA: 0x1DC54A8 Offset: 0x1DC54A8 VA: 0x1DC54A8
	public void .ctor() { }
}

// Namespace: UnityEngine.Rendering.UI
