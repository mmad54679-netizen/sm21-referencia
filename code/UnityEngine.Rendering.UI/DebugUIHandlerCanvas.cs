// namespace: UnityEngine.Rendering.UI
// kind: class
// source: dump.cs lines 317025-317088

public class DebugUIHandlerCanvas : MonoBehaviour // TypeDefIndex: 5217
{
	// Fields
	private int m_DebugTreeState; // 0x18
	private Dictionary<Type, Transform> m_PrefabsMap; // 0x20
	public Transform panelPrefab; // 0x28
	public List<DebugUIPrefabBundle> prefabs; // 0x30
	private List<DebugUIHandlerPanel> m_UIPanels; // 0x38
	private int m_SelectedPanel; // 0x40
	private DebugUIHandlerWidget m_SelectedWidget; // 0x48
	private string m_CurrentQueryPath; // 0x50

	// Methods

	// RVA: 0x1DC0498 Offset: 0x1DC0498 VA: 0x1DC0498
	private void OnEnable() { }

	// RVA: 0x1DC05A0 Offset: 0x1DC05A0 VA: 0x1DC05A0
	private void Update() { }

	// RVA: 0x1DC06E8 Offset: 0x1DC06E8 VA: 0x1DC06E8
	internal void ResetAllHierarchy() { }

	// RVA: 0x1DC0E3C Offset: 0x1DC0E3C VA: 0x1DC0E3C
	private void Rebuild() { }

	// RVA: 0x1DC1508 Offset: 0x1DC1508 VA: 0x1DC1508
	private void Traverse(DebugUI.IContainer container, Transform parentTransform, DebugUIHandlerWidget parentUIHandler) { }

	// RVA: 0x1DC1B74 Offset: 0x1DC1B74 VA: 0x1DC1B74
	private DebugUIHandlerWidget GetWidgetFromPath(string queryPath) { }

	// RVA: 0x1DC18C0 Offset: 0x1DC18C0 VA: 0x1DC18C0
	private void ActivatePanel(int index, bool tryAndKeepSelection = False) { }

	// RVA: 0x1DC1CF8 Offset: 0x1DC1CF8 VA: 0x1DC1CF8
	internal void ChangeSelection(DebugUIHandlerWidget widget, bool fromNext) { }

	// RVA: 0x1DC1F68 Offset: 0x1DC1F68 VA: 0x1DC1F68
	private void SelectPreviousItem() { }

	// RVA: 0x1DC1E80 Offset: 0x1DC1E80 VA: 0x1DC1E80
	private void SelectNextItem() { }

	// RVA: 0x1DC2050 Offset: 0x1DC2050 VA: 0x1DC2050
	private void ChangeSelectionValue(float multiplier) { }

	// RVA: 0x1DC2148 Offset: 0x1DC2148 VA: 0x1DC2148
	private void ActivateSelection() { }

	// RVA: 0x1DC096C Offset: 0x1DC096C VA: 0x1DC096C
	private void HandleInput() { }

	// RVA: 0x1DC21E0 Offset: 0x1DC21E0 VA: 0x1DC21E0
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5F08 Offset: 0xDF5F08 VA: 0xDF5F08
	// RVA: 0x1DC21E8 Offset: 0x1DC21E8 VA: 0x1DC21E8
	private bool <ActivatePanel>b__14_1(DebugUIHandlerWidget w) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDF512C Offset: 0xDF512C VA: 0xDF512C
[Serializable]
