// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 83197-83232

public sealed class KeySizes // TypeDefIndex: 969
{
	// Fields
	private int m_minSize; // 0x10
	private int m_maxSize; // 0x14
	private int m_skipSize; // 0x18

	// Properties
	public int MinSize { get; }
	public int MaxSize { get; }
	public int SkipSize { get; }

	// Methods

	// RVA: 0x22D4B88 Offset: 0x22D4B88 VA: 0x22D4B88
	public int get_MinSize() { }

	// RVA: 0x22D4B90 Offset: 0x22D4B90 VA: 0x22D4B90
	public int get_MaxSize() { }

	// RVA: 0x22D4B98 Offset: 0x22D4B98 VA: 0x22D4B98
	public int get_SkipSize() { }

	// RVA: 0x22CD9A0 Offset: 0x22CD9A0 VA: 0x22CD9A0
	public void .ctor(int minSize, int maxSize, int skipSize) { }

	// RVA: 0x22D4BA0 Offset: 0x22D4BA0 VA: 0x22D4BA0
	internal bool IsLegal(int keySize) { }

	// RVA: 0x22D4BEC Offset: 0x22D4BEC VA: 0x22D4BEC
	internal static bool IsLegalKeySize(KeySizes[] legalKeys, int size) { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD911F8 Offset: 0xD911F8 VA: 0xD911F8
[Serializable]
