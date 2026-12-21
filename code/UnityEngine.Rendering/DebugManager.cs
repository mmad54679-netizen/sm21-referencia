// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 311472-311641

public sealed class DebugManager // TypeDefIndex: 5075
{
	// Fields
	private const string kEnableDebugBtn1 = "Enable Debug Button 1";
	private const string kEnableDebugBtn2 = "Enable Debug Button 2";
	private const string kDebugPreviousBtn = "Debug Previous";
	private const string kDebugNextBtn = "Debug Next";
	private const string kValidateBtn = "Debug Validate";
	private const string kPersistentBtn = "Debug Persistent";
	private const string kDPadVertical = "Debug Vertical";
	private const string kDPadHorizontal = "Debug Horizontal";
	private const string kMultiplierBtn = "Debug Multiplier";
	private const string kResetBtn = "Debug Reset";
	private DebugActionDesc[] m_DebugActions; // 0x10
	private DebugActionState[] m_DebugActionStates; // 0x18
	private static readonly Lazy<DebugManager> s_Instance; // 0x0
	private ReadOnlyCollection<DebugUI.Panel> m_ReadOnlyPanels; // 0x20
	private readonly List<DebugUI.Panel> m_Panels; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xDF52CC Offset: 0xDF52CC VA: 0xDF52CC
	private Action<bool> onDisplayRuntimeUIChanged; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xDF52DC Offset: 0xDF52DC VA: 0xDF52DC
	private Action onSetDirty; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xDF52EC Offset: 0xDF52EC VA: 0xDF52EC
	private Action resetData; // 0x40
	public bool refreshEditorRequested; // 0x48
	private GameObject m_Root; // 0x50
	private DebugUIHandlerCanvas m_RootUICanvas; // 0x58
	private GameObject m_PersistentRoot; // 0x60
	private DebugUIHandlerPersistentCanvas m_RootUIPersistentCanvas; // 0x68
	private bool m_EditorOpen; // 0x70

	// Properties
	public static DebugManager instance { get; }
	public ReadOnlyCollection<DebugUI.Panel> panels { get; }
	public bool displayEditorUI { get; }
	public bool displayRuntimeUI { get; set; }
	public bool displayPersistentRuntimeUI { get; set; }

	// Methods

	// RVA: 0x1BEC95C Offset: 0x1BEC95C VA: 0x1BEC95C
	private void RegisterActions() { }

	// RVA: 0x1BECF58 Offset: 0x1BECF58 VA: 0x1BECF58
	private void AddAction(DebugAction action, DebugActionDesc desc) { }

	// RVA: 0x1BED050 Offset: 0x1BED050 VA: 0x1BED050
	private void SampleAction(int actionIndex) { }

	// RVA: 0x1BED290 Offset: 0x1BED290 VA: 0x1BED290
	private void UpdateAction(int actionIndex) { }

	// RVA: 0x1BED300 Offset: 0x1BED300 VA: 0x1BED300
	internal void UpdateActions() { }

	// RVA: 0x1BED35C Offset: 0x1BED35C VA: 0x1BED35C
	internal float GetAction(DebugAction action) { }

	// RVA: 0x1BED3A0 Offset: 0x1BED3A0 VA: 0x1BED3A0
	private void RegisterInputs() { }

	// RVA: 0x1BE0CEC Offset: 0x1BE0CEC VA: 0x1BE0CEC
	public static DebugManager get_instance() { }

	// RVA: 0x1BED3A4 Offset: 0x1BED3A4 VA: 0x1BED3A4
	private void UpdateReadOnlyCollection() { }

	// RVA: 0x1BED41C Offset: 0x1BED41C VA: 0x1BED41C
	public ReadOnlyCollection<DebugUI.Panel> get_panels() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5B8C Offset: 0xDF5B8C VA: 0xDF5B8C
	// RVA: 0x1BED44C Offset: 0x1BED44C VA: 0x1BED44C
	public void add_onDisplayRuntimeUIChanged(Action<bool> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5B9C Offset: 0xDF5B9C VA: 0xDF5B9C
	// RVA: 0x1BED4F0 Offset: 0x1BED4F0 VA: 0x1BED4F0
	public void remove_onDisplayRuntimeUIChanged(Action<bool> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5BAC Offset: 0xDF5BAC VA: 0xDF5BAC
	// RVA: 0x1BED594 Offset: 0x1BED594 VA: 0x1BED594
	public void add_onSetDirty(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5BBC Offset: 0xDF5BBC VA: 0xDF5BBC
	// RVA: 0x1BED638 Offset: 0x1BED638 VA: 0x1BED638
	public void remove_onSetDirty(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5BCC Offset: 0xDF5BCC VA: 0xDF5BCC
	// RVA: 0x1BED6DC Offset: 0x1BED6DC VA: 0x1BED6DC
	private void add_resetData(Action value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5BDC Offset: 0xDF5BDC VA: 0xDF5BDC
	// RVA: 0x1BED780 Offset: 0x1BED780 VA: 0x1BED780
	private void remove_resetData(Action value) { }

	// RVA: 0x1BED824 Offset: 0x1BED824 VA: 0x1BED824
	public bool get_displayEditorUI() { }

	// RVA: 0x1BED82C Offset: 0x1BED82C VA: 0x1BED82C
	public void ToggleEditorUI(bool open) { }

	// RVA: 0x1BED838 Offset: 0x1BED838 VA: 0x1BED838
	public bool get_displayRuntimeUI() { }

	// RVA: 0x1BED8D0 Offset: 0x1BED8D0 VA: 0x1BED8D0
	public void set_displayRuntimeUI(bool value) { }

	// RVA: 0x1BEDA78 Offset: 0x1BEDA78 VA: 0x1BEDA78
	public bool get_displayPersistentRuntimeUI() { }

	// RVA: 0x1BEDB10 Offset: 0x1BEDB10 VA: 0x1BEDB10
	public void set_displayPersistentRuntimeUI(bool value) { }

	// RVA: 0x1BEDD08 Offset: 0x1BEDD08 VA: 0x1BEDD08
	private void .ctor() { }

	// RVA: 0x1BEDED8 Offset: 0x1BEDED8 VA: 0x1BEDED8
	public void RefreshEditor() { }

	// RVA: 0x1BEDEE4 Offset: 0x1BEDEE4 VA: 0x1BEDEE4
	public void Reset() { }

	// RVA: 0x1BEDF14 Offset: 0x1BEDF14 VA: 0x1BEDF14
	public void ReDrawOnScreenDebug() { }

	// RVA: 0x1BEDF50 Offset: 0x1BEDF50 VA: 0x1BEDF50
	public void RegisterData(IDebugData data) { }

	// RVA: 0x1BEE014 Offset: 0x1BEE014 VA: 0x1BEE014
	public void UnregisterData(IDebugData data) { }

	// RVA: 0x1BEE0D8 Offset: 0x1BEE0D8 VA: 0x1BEE0D8
	public int GetState() { }

	// RVA: 0x1BEE1EC Offset: 0x1BEE1EC VA: 0x1BEE1EC
	internal void RegisterRootCanvas(DebugUIHandlerCanvas root) { }

	// RVA: 0x1BEE224 Offset: 0x1BEE224 VA: 0x1BEE224
	internal void ChangeSelection(DebugUIHandlerWidget widget, bool fromNext) { }

	// RVA: 0x1BEDB48 Offset: 0x1BEDB48 VA: 0x1BEDB48
	private void CheckPersistentCanvas() { }

	// RVA: 0x1BEE244 Offset: 0x1BEE244 VA: 0x1BEE244
	internal void TogglePersistent(DebugUI.Widget widget) { }

	// RVA: 0x1BEE334 Offset: 0x1BEE334 VA: 0x1BEE334
	private void OnPanelDirty(DebugUI.Panel panel) { }

	// RVA: 0x1BE0D68 Offset: 0x1BE0D68 VA: 0x1BE0D68
	public DebugUI.Panel GetPanel(string displayName, bool createIfNull = False, int groupIndex = 0, bool overrideIfExist = False) { }

	// RVA: 0x1BE1014 Offset: 0x1BE1014 VA: 0x1BE1014
	public void RemovePanel(string displayName) { }

	// RVA: 0x1BEE350 Offset: 0x1BEE350 VA: 0x1BEE350
	public void RemovePanel(DebugUI.Panel panel) { }

	// RVA: 0x1BEE3D4 Offset: 0x1BEE3D4 VA: 0x1BEE3D4
	public DebugUI.Widget GetItem(string queryPath) { }

	// RVA: 0x1BEE4E8 Offset: 0x1BEE4E8 VA: 0x1BEE4E8
	private DebugUI.Widget GetItem(string queryPath, DebugUI.IContainer container) { }

	// RVA: 0x1BEE7FC Offset: 0x1BEE7FC VA: 0x1BEE7FC
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDF50AC Offset: 0xDF50AC VA: 0xDF50AC
[Serializable]
