// namespace: UnityEngine.TextCore
// kind: struct
// source: dump.cs lines 295980-296169

public struct FaceInfo // TypeDefIndex: 4686
{
	// Fields
	[NativeNameAttribute] // RVA: 0xDE6A08 Offset: 0xDE6A08 VA: 0xDE6A08
	[SerializeField] // RVA: 0xDE6A08 Offset: 0xDE6A08 VA: 0xDE6A08
	private string m_FamilyName; // 0x0
	[SerializeField] // RVA: 0xDE6A54 Offset: 0xDE6A54 VA: 0xDE6A54
	[NativeNameAttribute] // RVA: 0xDE6A54 Offset: 0xDE6A54 VA: 0xDE6A54
	private string m_StyleName; // 0x8
	[NativeNameAttribute] // RVA: 0xDE6AA0 Offset: 0xDE6AA0 VA: 0xDE6AA0
	[SerializeField] // RVA: 0xDE6AA0 Offset: 0xDE6AA0 VA: 0xDE6AA0
	private int m_PointSize; // 0x10
	[SerializeField] // RVA: 0xDE6AEC Offset: 0xDE6AEC VA: 0xDE6AEC
	[NativeNameAttribute] // RVA: 0xDE6AEC Offset: 0xDE6AEC VA: 0xDE6AEC
	private float m_Scale; // 0x14
	[SerializeField] // RVA: 0xDE6B38 Offset: 0xDE6B38 VA: 0xDE6B38
	[NativeNameAttribute] // RVA: 0xDE6B38 Offset: 0xDE6B38 VA: 0xDE6B38
	private float m_LineHeight; // 0x18
	[NativeNameAttribute] // RVA: 0xDE6B84 Offset: 0xDE6B84 VA: 0xDE6B84
	[SerializeField] // RVA: 0xDE6B84 Offset: 0xDE6B84 VA: 0xDE6B84
	private float m_AscentLine; // 0x1C
	[NativeNameAttribute] // RVA: 0xDE6BD0 Offset: 0xDE6BD0 VA: 0xDE6BD0
	[SerializeField] // RVA: 0xDE6BD0 Offset: 0xDE6BD0 VA: 0xDE6BD0
	private float m_CapLine; // 0x20
	[NativeNameAttribute] // RVA: 0xDE6C1C Offset: 0xDE6C1C VA: 0xDE6C1C
	[SerializeField] // RVA: 0xDE6C1C Offset: 0xDE6C1C VA: 0xDE6C1C
	private float m_MeanLine; // 0x24
	[SerializeField] // RVA: 0xDE6C68 Offset: 0xDE6C68 VA: 0xDE6C68
	[NativeNameAttribute] // RVA: 0xDE6C68 Offset: 0xDE6C68 VA: 0xDE6C68
	private float m_Baseline; // 0x28
	[NativeNameAttribute] // RVA: 0xDE6CB4 Offset: 0xDE6CB4 VA: 0xDE6CB4
	[SerializeField] // RVA: 0xDE6CB4 Offset: 0xDE6CB4 VA: 0xDE6CB4
	private float m_DescentLine; // 0x2C
	[SerializeField] // RVA: 0xDE6D00 Offset: 0xDE6D00 VA: 0xDE6D00
	[NativeNameAttribute] // RVA: 0xDE6D00 Offset: 0xDE6D00 VA: 0xDE6D00
	private float m_SuperscriptOffset; // 0x30
	[SerializeField] // RVA: 0xDE6D4C Offset: 0xDE6D4C VA: 0xDE6D4C
	[NativeNameAttribute] // RVA: 0xDE6D4C Offset: 0xDE6D4C VA: 0xDE6D4C
	private float m_SuperscriptSize; // 0x34
	[SerializeField] // RVA: 0xDE6D98 Offset: 0xDE6D98 VA: 0xDE6D98
	[NativeNameAttribute] // RVA: 0xDE6D98 Offset: 0xDE6D98 VA: 0xDE6D98
	private float m_SubscriptOffset; // 0x38
	[SerializeField] // RVA: 0xDE6DE4 Offset: 0xDE6DE4 VA: 0xDE6DE4
	[NativeNameAttribute] // RVA: 0xDE6DE4 Offset: 0xDE6DE4 VA: 0xDE6DE4
	private float m_SubscriptSize; // 0x3C
	[NativeNameAttribute] // RVA: 0xDE6E30 Offset: 0xDE6E30 VA: 0xDE6E30
	[SerializeField] // RVA: 0xDE6E30 Offset: 0xDE6E30 VA: 0xDE6E30
	private float m_UnderlineOffset; // 0x40
	[NativeNameAttribute] // RVA: 0xDE6E7C Offset: 0xDE6E7C VA: 0xDE6E7C
	[SerializeField] // RVA: 0xDE6E7C Offset: 0xDE6E7C VA: 0xDE6E7C
	private float m_UnderlineThickness; // 0x44
	[SerializeField] // RVA: 0xDE6EC8 Offset: 0xDE6EC8 VA: 0xDE6EC8
	[NativeNameAttribute] // RVA: 0xDE6EC8 Offset: 0xDE6EC8 VA: 0xDE6EC8
	private float m_StrikethroughOffset; // 0x48
	[NativeNameAttribute] // RVA: 0xDE6F14 Offset: 0xDE6F14 VA: 0xDE6F14
	[SerializeField] // RVA: 0xDE6F14 Offset: 0xDE6F14 VA: 0xDE6F14
	private float m_StrikethroughThickness; // 0x4C
	[NativeNameAttribute] // RVA: 0xDE6F60 Offset: 0xDE6F60 VA: 0xDE6F60
	[SerializeField] // RVA: 0xDE6F60 Offset: 0xDE6F60 VA: 0xDE6F60
	private float m_TabWidth; // 0x50

	// Properties
	public string familyName { set; }
	public string styleName { set; }
	public int pointSize { get; set; }
	public float scale { get; set; }
	public float lineHeight { get; set; }
	public float ascentLine { get; set; }
	public float capLine { get; set; }
	public float meanLine { set; }
	public float baseline { get; set; }
	public float descentLine { get; set; }
	public float superscriptOffset { get; set; }
	public float superscriptSize { get; set; }
	public float subscriptOffset { get; set; }
	public float subscriptSize { get; set; }
	public float underlineOffset { get; set; }
	public float underlineThickness { get; set; }
	public float strikethroughOffset { get; set; }
	public float strikethroughThickness { set; }
	public float tabWidth { get; set; }

	// Methods

	// RVA: 0xF6A7A8 Offset: 0xF6A7A8 VA: 0xF6A7A8
	public void set_familyName(string value) { }

	// RVA: 0xF6A7B0 Offset: 0xF6A7B0 VA: 0xF6A7B0
	public void set_styleName(string value) { }

	// RVA: 0xF6A7B8 Offset: 0xF6A7B8 VA: 0xF6A7B8
	public int get_pointSize() { }

	// RVA: 0xF6A7C0 Offset: 0xF6A7C0 VA: 0xF6A7C0
	public void set_pointSize(int value) { }

	// RVA: 0xF6A7C8 Offset: 0xF6A7C8 VA: 0xF6A7C8
	public float get_scale() { }

	// RVA: 0xF6A7D0 Offset: 0xF6A7D0 VA: 0xF6A7D0
	public void set_scale(float value) { }

	// RVA: 0xF6A7D8 Offset: 0xF6A7D8 VA: 0xF6A7D8
	public float get_lineHeight() { }

	// RVA: 0xF6A7E0 Offset: 0xF6A7E0 VA: 0xF6A7E0
	public void set_lineHeight(float value) { }

	// RVA: 0xF6A7E8 Offset: 0xF6A7E8 VA: 0xF6A7E8
	public float get_ascentLine() { }

	// RVA: 0xF6A7F0 Offset: 0xF6A7F0 VA: 0xF6A7F0
	public void set_ascentLine(float value) { }

	// RVA: 0xF6A7F8 Offset: 0xF6A7F8 VA: 0xF6A7F8
	public float get_capLine() { }

	// RVA: 0xF6A800 Offset: 0xF6A800 VA: 0xF6A800
	public void set_capLine(float value) { }

	// RVA: 0xF6A808 Offset: 0xF6A808 VA: 0xF6A808
	public void set_meanLine(float value) { }

	// RVA: 0xF6A810 Offset: 0xF6A810 VA: 0xF6A810
	public float get_baseline() { }

	// RVA: 0xF6A818 Offset: 0xF6A818 VA: 0xF6A818
	public void set_baseline(float value) { }

	// RVA: 0xF6A820 Offset: 0xF6A820 VA: 0xF6A820
	public float get_descentLine() { }

	// RVA: 0xF6A828 Offset: 0xF6A828 VA: 0xF6A828
	public void set_descentLine(float value) { }

	// RVA: 0xF6A830 Offset: 0xF6A830 VA: 0xF6A830
	public float get_superscriptOffset() { }

	// RVA: 0xF6A838 Offset: 0xF6A838 VA: 0xF6A838
	public void set_superscriptOffset(float value) { }

	// RVA: 0xF6A840 Offset: 0xF6A840 VA: 0xF6A840
	public float get_superscriptSize() { }

	// RVA: 0xF6A848 Offset: 0xF6A848 VA: 0xF6A848
	public void set_superscriptSize(float value) { }

	// RVA: 0xF6A850 Offset: 0xF6A850 VA: 0xF6A850
	public float get_subscriptOffset() { }

	// RVA: 0xF6A858 Offset: 0xF6A858 VA: 0xF6A858
	public void set_subscriptOffset(float value) { }

	// RVA: 0xF6A860 Offset: 0xF6A860 VA: 0xF6A860
	public float get_subscriptSize() { }

	// RVA: 0xF6A868 Offset: 0xF6A868 VA: 0xF6A868
	public void set_subscriptSize(float value) { }

	// RVA: 0xF6A870 Offset: 0xF6A870 VA: 0xF6A870
	public float get_underlineOffset() { }

	// RVA: 0xF6A878 Offset: 0xF6A878 VA: 0xF6A878
	public void set_underlineOffset(float value) { }

	// RVA: 0xF6A880 Offset: 0xF6A880 VA: 0xF6A880
	public float get_underlineThickness() { }

	// RVA: 0xF6A888 Offset: 0xF6A888 VA: 0xF6A888
	public void set_underlineThickness(float value) { }

	// RVA: 0xF6A890 Offset: 0xF6A890 VA: 0xF6A890
	public float get_strikethroughOffset() { }

	// RVA: 0xF6A898 Offset: 0xF6A898 VA: 0xF6A898
	public void set_strikethroughOffset(float value) { }

	// RVA: 0xF6A8A0 Offset: 0xF6A8A0 VA: 0xF6A8A0
	public void set_strikethroughThickness(float value) { }

	// RVA: 0xF6A8A8 Offset: 0xF6A8A8 VA: 0xF6A8A8
	public float get_tabWidth() { }

	// RVA: 0xF6A8B0 Offset: 0xF6A8B0 VA: 0xF6A8B0
	public void set_tabWidth(float value) { }
}

// Namespace: UnityEngine.TextCore
[UsedByNativeCodeAttribute] // RVA: 0xDE68BC Offset: 0xDE68BC VA: 0xDE68BC
[Serializable]
