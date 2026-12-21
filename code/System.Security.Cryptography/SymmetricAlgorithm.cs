// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 85659-85774

public abstract class SymmetricAlgorithm : IDisposable // TypeDefIndex: 1034
{
	// Fields
	protected int BlockSizeValue; // 0x10
	protected int FeedbackSizeValue; // 0x14
	protected byte[] IVValue; // 0x18
	protected byte[] KeyValue; // 0x20
	protected KeySizes[] LegalBlockSizesValue; // 0x28
	protected KeySizes[] LegalKeySizesValue; // 0x30
	protected int KeySizeValue; // 0x38
	protected CipherMode ModeValue; // 0x3C
	protected PaddingMode PaddingValue; // 0x40

	// Properties
	public virtual int BlockSize { get; set; }
	public virtual int FeedbackSize { get; set; }
	public virtual byte[] IV { get; set; }
	public virtual byte[] Key { get; set; }
	public virtual KeySizes[] LegalBlockSizes { get; }
	public virtual KeySizes[] LegalKeySizes { get; }
	public virtual int KeySize { get; set; }
	public virtual CipherMode Mode { get; set; }
	public virtual PaddingMode Padding { get; set; }

	// Methods

	// RVA: 0x2494B74 Offset: 0x2494B74 VA: 0x2494B74
	protected void .ctor() { }

	// RVA: 0x249D730 Offset: 0x249D730 VA: 0x249D730 Slot: 4
	public void Dispose() { }

	// RVA: 0x249D7AC Offset: 0x249D7AC VA: 0x249D7AC
	public void Clear() { }

	// RVA: 0x249D850 Offset: 0x249D850 VA: 0x249D850 Slot: 5
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x249D8A8 Offset: 0x249D8A8 VA: 0x249D8A8 Slot: 6
	public virtual int get_BlockSize() { }

	// RVA: 0x249D8B0 Offset: 0x249D8B0 VA: 0x249D8B0 Slot: 7
	public virtual void set_BlockSize(int value) { }

	// RVA: 0x249D9DC Offset: 0x249D9DC VA: 0x249D9DC Slot: 8
	public virtual int get_FeedbackSize() { }

	// RVA: 0x249D9E4 Offset: 0x249D9E4 VA: 0x249D9E4 Slot: 9
	public virtual void set_FeedbackSize(int value) { }

	// RVA: 0x249DAA0 Offset: 0x249DAA0 VA: 0x249DAA0 Slot: 10
	public virtual byte[] get_IV() { }

	// RVA: 0x249DB3C Offset: 0x249DB3C VA: 0x249DB3C Slot: 11
	public virtual void set_IV(byte[] value) { }

	// RVA: 0x249DC74 Offset: 0x249DC74 VA: 0x249DC74 Slot: 12
	public virtual byte[] get_Key() { }

	// RVA: 0x249DD10 Offset: 0x249DD10 VA: 0x249DD10 Slot: 13
	public virtual void set_Key(byte[] value) { }

	// RVA: 0x249DEFC Offset: 0x249DEFC VA: 0x249DEFC Slot: 14
	public virtual KeySizes[] get_LegalBlockSizes() { }

	// RVA: 0x249DF7C Offset: 0x249DF7C VA: 0x249DF7C Slot: 15
	public virtual KeySizes[] get_LegalKeySizes() { }

	// RVA: 0x249DFFC Offset: 0x249DFFC VA: 0x249DFFC Slot: 16
	public virtual int get_KeySize() { }

	// RVA: 0x249E004 Offset: 0x249E004 VA: 0x249E004 Slot: 17
	public virtual void set_KeySize(int value) { }

	// RVA: 0x249E0B8 Offset: 0x249E0B8 VA: 0x249E0B8 Slot: 18
	public virtual CipherMode get_Mode() { }

	// RVA: 0x249E0C0 Offset: 0x249E0C0 VA: 0x249E0C0 Slot: 19
	public virtual void set_Mode(CipherMode value) { }

	// RVA: 0x249E16C Offset: 0x249E16C VA: 0x249E16C Slot: 20
	public virtual PaddingMode get_Padding() { }

	// RVA: 0x249E174 Offset: 0x249E174 VA: 0x249E174 Slot: 21
	public virtual void set_Padding(PaddingMode value) { }

	// RVA: 0x249DE48 Offset: 0x249DE48 VA: 0x249DE48
	public bool ValidKeySize(int bitLength) { }

	// RVA: 0x249E220 Offset: 0x249E220 VA: 0x249E220
	public static SymmetricAlgorithm Create() { }

	// RVA: 0x249E278 Offset: 0x249E278 VA: 0x249E278
	public static SymmetricAlgorithm Create(string algName) { }

	// RVA: 0x249E300 Offset: 0x249E300 VA: 0x249E300 Slot: 22
	public virtual ICryptoTransform CreateEncryptor() { }

	// RVA: -1 Offset: -1 Slot: 23
	public abstract ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[] rgbIV);

	// RVA: 0x249E354 Offset: 0x249E354 VA: 0x249E354 Slot: 24
	public virtual ICryptoTransform CreateDecryptor() { }

	// RVA: -1 Offset: -1 Slot: 25
	public abstract ICryptoTransform CreateDecryptor(byte[] rgbKey, byte[] rgbIV);

	// RVA: -1 Offset: -1 Slot: 26
	public abstract void GenerateKey();

	// RVA: -1 Offset: -1 Slot: 27
	public abstract void GenerateIV();
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD91678 Offset: 0xD91678 VA: 0xD91678
