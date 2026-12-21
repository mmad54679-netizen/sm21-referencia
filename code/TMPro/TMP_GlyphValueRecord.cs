// namespace: TMPro
// kind: struct
// source: dump.cs lines 391721-391779

public struct TMP_GlyphValueRecord // TypeDefIndex: 7087
{
	// Fields
	[SerializeField] // RVA: 0xE232EC Offset: 0xE232EC VA: 0xE232EC
	private float m_XPlacement; // 0x0
	[SerializeField] // RVA: 0xE232FC Offset: 0xE232FC VA: 0xE232FC
	private float m_YPlacement; // 0x4
	[SerializeField] // RVA: 0xE2330C Offset: 0xE2330C VA: 0xE2330C
	private float m_XAdvance; // 0x8
	[SerializeField] // RVA: 0xE2331C Offset: 0xE2331C VA: 0xE2331C
	private float m_YAdvance; // 0xC

	// Properties
	public float xPlacement { get; set; }
	public float yPlacement { get; set; }
	public float xAdvance { get; set; }
	public float yAdvance { get; set; }

	// Methods

	// RVA: 0xF30BC4 Offset: 0xF30BC4 VA: 0xF30BC4
	public float get_xPlacement() { }

	// RVA: 0xF30BCC Offset: 0xF30BCC VA: 0xF30BCC
	public void set_xPlacement(float value) { }

	// RVA: 0xF30BD4 Offset: 0xF30BD4 VA: 0xF30BD4
	public float get_yPlacement() { }

	// RVA: 0xF30BDC Offset: 0xF30BDC VA: 0xF30BDC
	public void set_yPlacement(float value) { }

	// RVA: 0xF30BE4 Offset: 0xF30BE4 VA: 0xF30BE4
	public float get_xAdvance() { }

	// RVA: 0xF30BEC Offset: 0xF30BEC VA: 0xF30BEC
	public void set_xAdvance(float value) { }

	// RVA: 0xF30BF4 Offset: 0xF30BF4 VA: 0xF30BF4
	public float get_yAdvance() { }

	// RVA: 0xF30BFC Offset: 0xF30BFC VA: 0xF30BFC
	public void set_yAdvance(float value) { }

	// RVA: 0xF30C04 Offset: 0xF30C04 VA: 0xF30C04
	public void .ctor(float xPlacement, float yPlacement, float xAdvance, float yAdvance) { }

	// RVA: 0xF30C10 Offset: 0xF30C10 VA: 0xF30C10
	internal void .ctor(GlyphValueRecord_Legacy valueRecord) { }

	// RVA: 0xF30C1C Offset: 0xF30C1C VA: 0xF30C1C
	internal void .ctor(GlyphValueRecord valueRecord) { }

	// RVA: 0x14FFD88 Offset: 0x14FFD88 VA: 0x14FFD88
	public static TMP_GlyphValueRecord op_Addition(TMP_GlyphValueRecord a, TMP_GlyphValueRecord b) { }
}

// Namespace: TMPro
[Serializable]
