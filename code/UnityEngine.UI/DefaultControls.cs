// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 297147-297224

public static class DefaultControls // TypeDefIndex: 4715
{
	// Fields
	private static DefaultControls.IFactoryControls m_CurrentFactory; // 0x0
	private const float kWidth = 160;
	private const float kThickHeight = 30;
	private const float kThinHeight = 20;
	private static Vector2 s_ThickElementSize; // 0x8
	private static Vector2 s_ThinElementSize; // 0x10
	private static Vector2 s_ImageElementSize; // 0x18
	private static Color s_DefaultSelectableColor; // 0x20
	private static Color s_PanelColor; // 0x30
	private static Color s_TextColor; // 0x40

	// Properties
	public static DefaultControls.IFactoryControls factory { get; }

	// Methods

	// RVA: 0x1A6C9F8 Offset: 0x1A6C9F8 VA: 0x1A6C9F8
	public static DefaultControls.IFactoryControls get_factory() { }

	// RVA: 0x1A6CA60 Offset: 0x1A6CA60 VA: 0x1A6CA60
	private static GameObject CreateUIElementRoot(string name, Vector2 size, Type[] components) { }

	// RVA: 0x1A6CBCC Offset: 0x1A6CBCC VA: 0x1A6CBCC
	private static GameObject CreateUIObject(string name, GameObject parent, Type[] components) { }

	// RVA: 0x1A6CE20 Offset: 0x1A6CE20 VA: 0x1A6CE20
	private static void SetDefaultTextValues(Text lbl) { }

	// RVA: 0x1A6CEB4 Offset: 0x1A6CEB4 VA: 0x1A6CEB4
	private static void SetDefaultColorTransitionValues(Selectable slider) { }

	// RVA: 0x1A6CD14 Offset: 0x1A6CD14 VA: 0x1A6CD14
	private static void SetParentAndAlign(GameObject child, GameObject parent) { }

	// RVA: 0x1A6CF34 Offset: 0x1A6CF34 VA: 0x1A6CF34
	private static void SetLayerRecursively(GameObject go, int layer) { }

	// RVA: 0x1A6D030 Offset: 0x1A6D030 VA: 0x1A6D030
	public static GameObject CreatePanel(DefaultControls.Resources resources) { }

	// RVA: 0x1A6D258 Offset: 0x1A6D258 VA: 0x1A6D258
	public static GameObject CreateButton(DefaultControls.Resources resources) { }

	// RVA: 0x1A6D590 Offset: 0x1A6D590 VA: 0x1A6D590
	public static GameObject CreateText(DefaultControls.Resources resources) { }

	// RVA: 0x1A6D700 Offset: 0x1A6D700 VA: 0x1A6D700
	public static GameObject CreateImage(DefaultControls.Resources resources) { }

	// RVA: 0x1A6D824 Offset: 0x1A6D824 VA: 0x1A6D824
	public static GameObject CreateRawImage(DefaultControls.Resources resources) { }

	// RVA: 0x1A6D948 Offset: 0x1A6D948 VA: 0x1A6D948
	public static GameObject CreateSlider(DefaultControls.Resources resources) { }

	// RVA: 0x1A6E0A4 Offset: 0x1A6E0A4 VA: 0x1A6E0A4
	public static GameObject CreateScrollbar(DefaultControls.Resources resources) { }

	// RVA: 0x1A6E4DC Offset: 0x1A6E4DC VA: 0x1A6E4DC
	public static GameObject CreateToggle(DefaultControls.Resources resources) { }

	// RVA: 0x1A6EAC8 Offset: 0x1A6EAC8 VA: 0x1A6EAC8
	public static GameObject CreateInputField(DefaultControls.Resources resources) { }

	// RVA: 0x1A6F010 Offset: 0x1A6F010 VA: 0x1A6F010
	public static GameObject CreateDropdown(DefaultControls.Resources resources) { }

	// RVA: 0x1A703B8 Offset: 0x1A703B8 VA: 0x1A703B8
	public static GameObject CreateScrollView(DefaultControls.Resources resources) { }

	// RVA: 0x1A70AA8 Offset: 0x1A70AA8 VA: 0x1A70AA8
	private static void .cctor() { }
}

// Namespace: 
