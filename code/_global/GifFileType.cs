// namespace: (global)
// kind: class
// source: dump.cs lines 340675-340726

internal class GifFileType // TypeDefIndex: 5714
{
	// Fields
	public int SWidth; // 0x10
	public int SHeight; // 0x14
	public int SBackGroundColor; // 0x18
	public byte[] SColorMap; // 0x20
	public List<GifImageDesc> SavedImages; // 0x28
	private bool m_zeroDataBlock; // 0x30
	private byte[] m_buf; // 0x38
	private int m_curbit; // 0x40
	private int m_lastbit; // 0x44
	private int m_last_byte; // 0x48
	private bool m_done; // 0x4C
	private bool m_fresh; // 0x4D
	private int m_codeSize; // 0x50
	private int m_setCodeSize; // 0x54
	private int m_maxCode; // 0x58
	private int m_maxCodeSize; // 0x5C
	private int m_firstcode; // 0x60
	private int m_oldcode; // 0x64
	private int m_clearCode; // 0x68
	private int m_endCode; // 0x6C
	private int[,] m_table; // 0x70
	private int[] m_stack; // 0x78
	private int m_sp; // 0x80

	// Methods

	// RVA: 0x2BA40E8 Offset: 0x2BA40E8 VA: 0x2BA40E8
	public bool Load(Stream stream) { }

	// RVA: 0x2BA4540 Offset: 0x2BA4540 VA: 0x2BA4540
	private int ReadUInt16(Stream stream) { }

	// RVA: 0x2BA46F4 Offset: 0x2BA46F4 VA: 0x2BA46F4
	private void getDataBlock(Stream ifP, byte[] buf, int offset, out bool eofP, out int lengthP) { }

	// RVA: 0x2BA47B0 Offset: 0x2BA47B0 VA: 0x2BA47B0
	private int getCode(Stream ifP, int codeSize, bool first) { }

	// RVA: 0x2BA497C Offset: 0x2BA497C VA: 0x2BA497C
	private int lzwReadByte(Stream ifP, bool first, int input_codeSize) { }

	// RVA: 0x2BA4594 Offset: 0x2BA4594 VA: 0x2BA4594
	private void readImageData(Stream ifP, byte[] xels, int width, int height, bool interlace) { }

	// RVA: 0x2BA4E7C Offset: 0x2BA4E7C VA: 0x2BA4E7C
	public void .ctor() { }
}

// Namespace: 
