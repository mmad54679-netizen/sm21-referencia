// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 84608-84719

public sealed class RijndaelManagedTransform : ICryptoTransform, IDisposable // TypeDefIndex: 1009
{
	// Fields
	private CipherMode m_cipherMode; // 0x10
	private PaddingMode m_paddingValue; // 0x14
	private RijndaelManagedTransformMode m_transformMode; // 0x18
	private int m_blockSizeBits; // 0x1C
	private int m_blockSizeBytes; // 0x20
	private int m_inputBlockSize; // 0x24
	private int m_outputBlockSize; // 0x28
	private int[] m_encryptKeyExpansion; // 0x30
	private int[] m_decryptKeyExpansion; // 0x38
	private int m_Nr; // 0x40
	private int m_Nb; // 0x44
	private int m_Nk; // 0x48
	private int[] m_encryptindex; // 0x50
	private int[] m_decryptindex; // 0x58
	private int[] m_IV; // 0x60
	private int[] m_lastBlockBuffer; // 0x68
	private byte[] m_depadBuffer; // 0x70
	private byte[] m_shiftRegister; // 0x78
	private static readonly byte[] s_Sbox; // 0x0
	private static readonly int[] s_Rcon; // 0x8
	private static readonly int[] s_T; // 0x10
	private static readonly int[] s_TF; // 0x18
	private static readonly int[] s_iT; // 0x20
	private static readonly int[] s_iTF; // 0x28

	// Properties
	public int BlockSizeValue { get; }
	public int InputBlockSize { get; }
	public int OutputBlockSize { get; }
	public bool CanTransformMultipleBlocks { get; }
	public bool CanReuseTransform { get; }

	// Methods

	// RVA: 0x2495194 Offset: 0x2495194 VA: 0x2495194
	internal void .ctor(byte[] rgbKey, CipherMode mode, byte[] rgbIV, int blockSize, int feedbackSize, PaddingMode PaddingValue, RijndaelManagedTransformMode transformMode) { }

	// RVA: 0x2495D64 Offset: 0x2495D64 VA: 0x2495D64 Slot: 10
	public void Dispose() { }

	// RVA: 0x2495E34 Offset: 0x2495E34 VA: 0x2495E34
	public void Clear() { }

	// RVA: 0x2495D6C Offset: 0x2495D6C VA: 0x2495D6C
	private void Dispose(bool disposing) { }

	// RVA: 0x2495E3C Offset: 0x2495E3C VA: 0x2495E3C
	public int get_BlockSizeValue() { }

	// RVA: 0x2495E44 Offset: 0x2495E44 VA: 0x2495E44 Slot: 4
	public int get_InputBlockSize() { }

	// RVA: 0x2495E4C Offset: 0x2495E4C VA: 0x2495E4C Slot: 5
	public int get_OutputBlockSize() { }

	// RVA: 0x2495E54 Offset: 0x2495E54 VA: 0x2495E54 Slot: 6
	public bool get_CanTransformMultipleBlocks() { }

	// RVA: 0x2495E5C Offset: 0x2495E5C VA: 0x2495E5C Slot: 7
	public bool get_CanReuseTransform() { }

	// RVA: 0x2495E64 Offset: 0x2495E64 VA: 0x2495E64 Slot: 8
	public int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset) { }

	// RVA: 0x24976BC Offset: 0x24976BC VA: 0x24976BC Slot: 9
	public byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount) { }

	// RVA: 0x2497988 Offset: 0x2497988 VA: 0x2497988
	public void Reset() { }

	// RVA: 0x2496120 Offset: 0x2496120 VA: 0x2496120
	private int EncryptData(byte[] inputBuffer, int inputOffset, int inputCount, ref byte[] outputBuffer, int outputOffset, PaddingMode paddingMode, bool fLast) { }

	// RVA: 0x2496C60 Offset: 0x2496C60 VA: 0x2496C60
	private int DecryptData(byte[] inputBuffer, int inputOffset, int inputCount, ref byte[] outputBuffer, int outputOffset, PaddingMode paddingMode, bool fLast) { }

	// RVA: 0x2497A00 Offset: 0x2497A00 VA: 0x2497A00
	private void Enc(int* encryptindex, int* encryptKeyExpansion, int* T, int* TF, int* work, int* temp) { }

	// RVA: 0x2497BBC Offset: 0x2497BBC VA: 0x2497BBC
	private void Dec(int* decryptindex, int* decryptKeyExpansion, int* iT, int* iTF, int* work, int* temp) { }

	// RVA: 0x24957B0 Offset: 0x24957B0 VA: 0x24957B0
	private void GenerateKeyExpansion(byte[] rgbKey) { }

	// RVA: 0x2497E9C Offset: 0x2497E9C VA: 0x2497E9C
	private static int rot1(int val) { }

	// RVA: 0x2497E94 Offset: 0x2497E94 VA: 0x2497E94
	private static int rot2(int val) { }

	// RVA: 0x2497D8C Offset: 0x2497D8C VA: 0x2497D8C
	private static int rot3(int val) { }

	// RVA: 0x2497D94 Offset: 0x2497D94 VA: 0x2497D94
	private static int SubWord(int a) { }

	// RVA: 0x2497E70 Offset: 0x2497E70 VA: 0x2497E70
	private static int MulX(int x) { }

	// RVA: 0x2497EA4 Offset: 0x2497EA4 VA: 0x2497EA4
	private static void .cctor() { }

	// RVA: 0x2498020 Offset: 0x2498020 VA: 0x2498020
	internal void .ctor() { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD914FC Offset: 0xD914FC VA: 0xD914FC
