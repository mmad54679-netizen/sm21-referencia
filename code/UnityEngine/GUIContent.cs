// namespace: UnityEngine
// kind: class
// source: dump.cs lines 287721-287783

public class GUIContent // TypeDefIndex: 4489
{
	// Fields
	[SerializeField] // RVA: 0xDCADFC Offset: 0xDCADFC VA: 0xDCADFC
	private string m_Text; // 0x10
	[SerializeField] // RVA: 0xDCAE0C Offset: 0xDCAE0C VA: 0xDCAE0C
	private Texture m_Image; // 0x18
	[SerializeField] // RVA: 0xDCAE1C Offset: 0xDCAE1C VA: 0xDCAE1C
	private string m_Tooltip; // 0x20
	private static readonly GUIContent s_Text; // 0x0
	private static readonly GUIContent s_Image; // 0x8
	private static readonly GUIContent s_TextImage; // 0x10
	public static GUIContent none; // 0x18

	// Properties
	public string text { get; set; }
	public Texture image { set; }
	public string tooltip { get; set; }

	// Methods

	// RVA: 0x2671D04 Offset: 0x2671D04 VA: 0x2671D04
	public string get_text() { }

	// RVA: 0x26725D8 Offset: 0x26725D8 VA: 0x26725D8
	public void set_text(string value) { }

	// RVA: 0x2677B74 Offset: 0x2677B74 VA: 0x2677B74
	public void set_image(Texture value) { }

	// RVA: 0x2673B54 Offset: 0x2673B54 VA: 0x2673B54
	public string get_tooltip() { }

	// RVA: 0x2677B7C Offset: 0x2677B7C VA: 0x2677B7C
	public void set_tooltip(string value) { }

	// RVA: 0x2677B84 Offset: 0x2677B84 VA: 0x2677B84
	public void .ctor() { }

	// RVA: 0x2677BF0 Offset: 0x2677BF0 VA: 0x2677BF0
	public void .ctor(string text) { }

	// RVA: 0x2677CF0 Offset: 0x2677CF0 VA: 0x2677CF0
	public void .ctor(string text, string tooltip) { }

	// RVA: 0x2677C5C Offset: 0x2677C5C VA: 0x2677C5C
	public void .ctor(string text, Texture image, string tooltip) { }

	// RVA: 0x2677CFC Offset: 0x2677CFC VA: 0x2677CFC
	public void .ctor(GUIContent src) { }

	// RVA: 0x2670B2C Offset: 0x2670B2C VA: 0x2670B2C
	internal static GUIContent Temp(string t) { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDCB8EC Offset: 0xDCB8EC VA: 0xDCB8EC
	// RVA: 0x2677D98 Offset: 0x2677D98 VA: 0x2677D98
	internal static void ClearStaticCache() { }

	// RVA: 0x2677E78 Offset: 0x2677E78 VA: 0x2677E78
	private static void .cctor() { }
}

// Namespace: UnityEngine
