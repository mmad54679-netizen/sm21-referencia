// namespace: TMPro
// kind: class
// source: dump.cs lines 396779-396841

public static class TMPro_EventManager // TypeDefIndex: 7169
{
	// Fields
	public static readonly FastAction<object, Compute_DT_EventArgs> COMPUTE_DT_EVENT; // 0x0
	public static readonly FastAction<bool, Material> MATERIAL_PROPERTY_EVENT; // 0x8
	public static readonly FastAction<bool, TMP_FontAsset> FONT_PROPERTY_EVENT; // 0x10
	public static readonly FastAction<bool, Object> SPRITE_ASSET_PROPERTY_EVENT; // 0x18
	public static readonly FastAction<bool, TextMeshPro> TEXTMESHPRO_PROPERTY_EVENT; // 0x20
	public static readonly FastAction<GameObject, Material, Material> DRAG_AND_DROP_MATERIAL_EVENT; // 0x28
	public static readonly FastAction<bool> TEXT_STYLE_PROPERTY_EVENT; // 0x30
	public static readonly FastAction<TMP_ColorGradient> COLOR_GRADIENT_PROPERTY_EVENT; // 0x38
	public static readonly FastAction TMP_SETTINGS_PROPERTY_EVENT; // 0x40
	public static readonly FastAction RESOURCE_LOAD_EVENT; // 0x48
	public static readonly FastAction<bool, TextMeshProUGUI> TEXTMESHPRO_UGUI_PROPERTY_EVENT; // 0x50
	public static readonly FastAction OnPreRenderObject_Event; // 0x58
	public static readonly FastAction<Object> TEXT_CHANGED_EVENT; // 0x60

	// Methods

	// RVA: 0x1A304BC Offset: 0x1A304BC VA: 0x1A304BC
	public static void ON_PRE_RENDER_OBJECT_CHANGED() { }

	// RVA: 0x1A30530 Offset: 0x1A30530 VA: 0x1A30530
	public static void ON_MATERIAL_PROPERTY_CHANGED(bool isChanged, Material mat) { }

	// RVA: 0x1A305C4 Offset: 0x1A305C4 VA: 0x1A305C4
	public static void ON_FONT_PROPERTY_CHANGED(bool isChanged, TMP_FontAsset font) { }

	// RVA: 0x1A30658 Offset: 0x1A30658 VA: 0x1A30658
	public static void ON_SPRITE_ASSET_PROPERTY_CHANGED(bool isChanged, Object obj) { }

	// RVA: 0x1A306EC Offset: 0x1A306EC VA: 0x1A306EC
	public static void ON_TEXTMESHPRO_PROPERTY_CHANGED(bool isChanged, TextMeshPro obj) { }

	// RVA: 0x1A30780 Offset: 0x1A30780 VA: 0x1A30780
	public static void ON_DRAG_AND_DROP_MATERIAL_CHANGED(GameObject sender, Material currentMaterial, Material newMaterial) { }

	// RVA: 0x1A3081C Offset: 0x1A3081C VA: 0x1A3081C
	public static void ON_TEXT_STYLE_PROPERTY_CHANGED(bool isChanged) { }

	// RVA: 0x1A308A0 Offset: 0x1A308A0 VA: 0x1A308A0
	public static void ON_COLOR_GRAIDENT_PROPERTY_CHANGED(TMP_ColorGradient gradient) { }

	// RVA: 0x1A30924 Offset: 0x1A30924 VA: 0x1A30924
	public static void ON_TEXT_CHANGED(Object obj) { }

	// RVA: 0x1A309A8 Offset: 0x1A309A8 VA: 0x1A309A8
	public static void ON_TMP_SETTINGS_CHANGED() { }

	// RVA: 0x1A30A1C Offset: 0x1A30A1C VA: 0x1A30A1C
	public static void ON_RESOURCES_LOADED() { }

	// RVA: 0x1A30A90 Offset: 0x1A30A90 VA: 0x1A30A90
	public static void ON_TEXTMESHPRO_UGUI_PROPERTY_CHANGED(bool isChanged, TextMeshProUGUI obj) { }

	// RVA: 0x1A30B24 Offset: 0x1A30B24 VA: 0x1A30B24
	public static void ON_COMPUTE_DT_EVENT(object Sender, Compute_DT_EventArgs e) { }

	// RVA: 0x1A30BB8 Offset: 0x1A30BB8 VA: 0x1A30BB8
	private static void .cctor() { }
}

// Namespace: TMPro
