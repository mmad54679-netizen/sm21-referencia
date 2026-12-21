// namespace: (global)
// kind: class
// source: dump.cs lines 340727-340760

internal class Loader // TypeDefIndex: 5715
{
	// Fields
	private GifFileType m_pGifFile; // 0x10
	private bool m_Loaded; // 0x18
	private int m_NextIndex; // 0x1C
	private Color32[] m_Colors; // 0x20
	private Color32[] m_ColorsBak; // 0x28

	// Methods

	// RVA: 0x2BA2C20 Offset: 0x2BA2C20 VA: 0x2BA2C20
	public bool Load(Stream gifStream) { }

	// RVA: 0x2BA2CC8 Offset: 0x2BA2CC8 VA: 0x2BA2CC8
	public int GetFrameCount() { }

	// RVA: 0x2BA2D30 Offset: 0x2BA2D30 VA: 0x2BA2D30
	public int GetFrameWidth() { }

	// RVA: 0x2BA2D5C Offset: 0x2BA2D5C VA: 0x2BA2D5C
	public int GetFrameHeight() { }

	// RVA: 0x2BA2D88 Offset: 0x2BA2D88 VA: 0x2BA2D88
	public bool GetNextFrame(Color32[] colors, int textureWidth, int textureHeight, int offsetX, int offsetY, int frameWidth, int frameHeight, out float delay, out bool isTransparent) { }

	// RVA: 0x2BA4F50 Offset: 0x2BA4F50 VA: 0x2BA4F50
	private bool CopyGIF(Color32[] pDst, int offset, byte[] pSrc, int offestSrc, int width, int transparent, byte[] pColorTable) { }

	// RVA: 0x2BA2BBC Offset: 0x2BA2BBC VA: 0x2BA2BBC
	public void .ctor() { }
}

// Namespace: Gif2Textures
