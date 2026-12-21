// namespace: TMPro
// kind: class
// source: dump.cs lines 396326-396380

public class TMP_TextElement // TypeDefIndex: 7158
{
	// Fields
	[SerializeField] // RVA: 0xE23E98 Offset: 0xE23E98 VA: 0xE23E98
	protected TextElementType m_ElementType; // 0x10
	[SerializeField] // RVA: 0xE23EA8 Offset: 0xE23EA8 VA: 0xE23EA8
	private uint m_Unicode; // 0x14
	private Glyph m_Glyph; // 0x18
	[SerializeField] // RVA: 0xE23EB8 Offset: 0xE23EB8 VA: 0xE23EB8
	private uint m_GlyphIndex; // 0x20
	[SerializeField] // RVA: 0xE23EC8 Offset: 0xE23EC8 VA: 0xE23EC8
	private float m_Scale; // 0x24

	// Properties
	public TextElementType elementType { get; }
	public uint unicode { get; set; }
	public Glyph glyph { get; set; }
	public uint glyphIndex { get; set; }
	public float scale { get; set; }

	// Methods

	// RVA: 0x1A2A4DC Offset: 0x1A2A4DC VA: 0x1A2A4DC
	public TextElementType get_elementType() { }

	// RVA: 0x1A2A4E4 Offset: 0x1A2A4E4 VA: 0x1A2A4E4
	public uint get_unicode() { }

	// RVA: 0x1A2A4EC Offset: 0x1A2A4EC VA: 0x1A2A4EC
	public void set_unicode(uint value) { }

	// RVA: 0x1A2A4F4 Offset: 0x1A2A4F4 VA: 0x1A2A4F4
	public Glyph get_glyph() { }

	// RVA: 0x1A2A4FC Offset: 0x1A2A4FC VA: 0x1A2A4FC
	public void set_glyph(Glyph value) { }

	// RVA: 0x1A2A504 Offset: 0x1A2A504 VA: 0x1A2A504
	public uint get_glyphIndex() { }

	// RVA: 0x1A2A50C Offset: 0x1A2A50C VA: 0x1A2A50C
	public void set_glyphIndex(uint value) { }

	// RVA: 0x1A2A514 Offset: 0x1A2A514 VA: 0x1A2A514
	public float get_scale() { }

	// RVA: 0x1A2A51C Offset: 0x1A2A51C VA: 0x1A2A51C
	public void set_scale(float value) { }

	// RVA: 0x1A2A524 Offset: 0x1A2A524 VA: 0x1A2A524
	public void .ctor() { }
}

// Namespace: TMPro
[Serializable]
